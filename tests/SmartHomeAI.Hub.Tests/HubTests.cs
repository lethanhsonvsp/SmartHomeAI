using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using SmartHomeAI.Core.Alerts;
using SmartHomeAI.Core.Automation;
using SmartHomeAI.Core.Occupancy;
using SmartHomeAI.Hub;

namespace SmartHomeAI.Hub.Tests;

static class TestOpts { public static readonly AutomationOptions NoWait = new() { StartupGrace = TimeSpan.Zero, SofaFor = TimeSpan.Zero }; }

class FakeBus : IMqttPublisher
{
    public List<(string Topic, string Payload)> Sent = [];
    public List<string> Retained = [];
    public void Publish(string topic, string payload) => Sent.Add((topic, payload));
    public void Publish(string topic, string payload, bool retain) { Sent.Add((topic, payload)); if (retain) Retained.Add(topic); }
}

class RecLog : IEventLog
{
    public List<string> Rows = [];
    public void Env(EnvMsg m) => Rows.Add("env");
    public void Door(DoorMsg m) => Rows.Add("door");
    public void Command(DeviceSetMsg m) => Rows.Add("cmd");
    public void AiEvent(DateTimeOffset ts, string kind, string json) => Rows.Add("ai:" + kind);
    public void Occupancy(DateTimeOffset ts, string state) => Rows.Add("occ:" + state);
    public void AlertRaised(string id, DateTimeOffset ts) => Rows.Add("alert+" + id);
    public void AlertCancelled(string id, DateTimeOffset ts, string reason) => Rows.Add("alert-" + id + ":" + reason);
    public void AlertFeedback(string id, bool correct) => Rows.Add("fb:" + id + ":" + correct);
}

public class ParserTests
{
    const string Ts = "\"ts\":\"2026-11-14T12:00:00Z\"";

    [Fact]
    public void AiState_ok()
    {
        var m = Assert.IsType<AiStateMsg>(MqttParser.Parse("home/ai/livingroom/state",
            "{" + Ts + ",\"seq\":1,\"camera_ok\":true,\"persons\":[{\"track_id\":3,\"zone\":\"sofa\",\"posture\":\"lying\",\"conf\":0.8}]}"));
        Assert.True(m.State.CameraOk);
        Assert.Equal("sofa", m.State.Persons[0].Zone);
    }

    [Fact]
    public void Transition_status_door_env_device_ok()
    {
        var t = Assert.IsType<AiTransitionMsg>(MqttParser.Parse("home/ai/livingroom/transition",
            "{" + Ts + ",\"track_id\":3,\"from_zone\":\"livingroom\",\"to_zone\":\"door\",\"direction\":\"out\",\"conf\":0.7}"));
        Assert.Equal(Direction.Out, t.Transition.Direction);
        Assert.False(Assert.IsType<StatusMsg>(MqttParser.Parse("home/ai/status", "{" + Ts + ",\"online\":false}")).Status.Online);
        Assert.Equal("usb", Assert.IsType<StatusMsg>(MqttParser.Parse("home/sensor/esp1/status", "{" + Ts + ",\"online\":true,\"link\":\"usb\"}")).Link);
        Assert.True(Assert.IsType<DoorMsg>(MqttParser.Parse("home/sensor/esp1/door", "{" + Ts + ",\"open\":true}")).Door.Open);
        Assert.Equal(18, Assert.IsType<EnvMsg>(MqttParser.Parse("home/sensor/esp1/env", "{" + Ts + ",\"temp_c\":31.4,\"humidity\":62,\"lux\":18}")).Lux);
        Assert.Null(Assert.IsType<EnvMsg>(MqttParser.Parse("home/sensor/esp1/env", "{" + Ts + ",\"temp_c\":31.4,\"humidity\":62}")).Lux); // BH1750 hỏng
        Assert.Equal("manual", Assert.IsType<DeviceSetMsg>(MqttParser.Parse("home/device/fan/set", "{" + Ts + ",\"on\":true,\"source\":\"manual\"}")).Source);
    }

    [Theory]
    [InlineData("home/ai/livingroom/state", "not json")]
    [InlineData("home/ai/livingroom/state", "{\"ts\":\"2026-11-14T12:00:00Z\",\"seq\":1,\"camera_ok\":true}")]
    [InlineData("home/ai/livingroom/state", "{\"ts\":\"2026-11-14T12:00:00Z\",\"seq\":1,\"camera_ok\":true,\"persons\":[{\"track_id\":1,\"zone\":\"kitchen\",\"posture\":\"lying\",\"conf\":1}]}")]
    [InlineData("home/sensor/esp1/env", "{\"ts\":\"2026-11-14T12:00:00Z\",\"temp_c\":\"hot\",\"humidity\":50,\"lux\":1}")]
    [InlineData("home/sensor/esp1/env", "{\"ts\":\"2026-11-14T12:00:00Z\",\"temp_c\":20,\"humidity\":150,\"lux\":1}")]
    [InlineData("home/sensor/esp1/door", "{\"ts\":\"yesterday\",\"open\":true}")]
    [InlineData("home/device/fan/set", "{\"ts\":\"2026-11-14T12:00:00Z\",\"on\":true,\"source\":\"god\"}")]
    public void Invalid_payload_throws(string topic, string payload) =>
        Assert.Throws<FormatException>(() => MqttParser.Parse(topic, payload));

    [Fact]
    public void Unknown_topic_is_null() => Assert.Null(MqttParser.Parse("home/other/x", "{}"));
}

public class RouterTests
{
    [Fact]
    public void Camera_lux_fills_env_without_lux_while_fresh()
    {
        var time = new FakeTimeProvider(DateTimeOffset.Parse("2026-11-14T12:00:00Z"));
        var state = new HubState(new OccupancyEngine(time), new AutomationEngine(time, TestOpts.NoWait), new AlertManager(time), clock: time);
        var r = new MessageRouter(state, new RecLog(), time, NullLogger<MessageRouter>.Instance, new FakeBus());
        const string ts = "\"ts\":\"2026-11-14T12:00:00Z\"";
        string Json() => System.Text.Json.JsonSerializer.Serialize(state.Snapshot());

        r.Handle("home/ai/livingroom/state", "{" + ts + ",\"seq\":1,\"camera_ok\":true,\"persons\":[],\"lux\":12}");
        r.Handle("home/sensor/esp1/env", "{" + ts + ",\"temp_c\":27,\"humidity\":60}");
        Assert.Contains("\"Lux\":12", Json());
        r.Handle("home/sensor/esp1/env", "{" + ts + ",\"temp_c\":27,\"humidity\":60,\"lux\":300}"); // BH1750 có số thì thắng
        Assert.Contains("\"Lux\":300", Json());
        time.Advance(TimeSpan.FromSeconds(31)); // camera im lâu: không dùng số cũ
        r.Handle("home/sensor/esp1/env", "{" + ts + ",\"temp_c\":27,\"humidity\":60}");
        Assert.Contains("\"Lux\":null", Json());
    }

    [Fact]
    public void Snapshot_persons_listed_then_empty_when_stale_or_ai_offline()
    {
        var time = new FakeTimeProvider(DateTimeOffset.Parse("2026-11-14T12:00:00Z"));
        var state = new HubState(new OccupancyEngine(time), new AutomationEngine(time, TestOpts.NoWait), new AlertManager(time));
        var r = new MessageRouter(state, new RecLog(), time, NullLogger<MessageRouter>.Instance, new FakeBus());
        const string ts = "\"ts\":\"2026-11-14T12:00:00Z\"";
        string Json() => System.Text.Json.JsonSerializer.Serialize(state.Snapshot());

        r.Handle("home/ai/status", "{" + ts + ",\"online\":true}");
        r.Handle("home/ai/livingroom/state", "{" + ts + ",\"seq\":1,\"camera_ok\":true,\"persons\":[{\"track_id\":7,\"zone\":\"sofa\",\"posture\":\"lying\",\"conf\":0.9}]}");
        Assert.Contains("\"personCount\":1", Json());
        Assert.Contains("\"trackId\":7", Json());
        Assert.Contains("\"posture\":\"lying\"", Json());

        r.Handle("home/ai/status", "{" + ts + ",\"online\":false}");
        Assert.Contains("\"persons\":[]", Json());
        Assert.Contains("\"personCount\":0", Json());

        r.Handle("home/ai/status", "{" + ts + ",\"online\":true}");
        Assert.Contains("\"personCount\":1", Json());
        time.Advance(TimeSpan.FromSeconds(20)); // stale
        Assert.Contains("\"persons\":[]", Json());
    }

    [Fact]
    public void Routes_to_engine_logs_and_survives_garbage()
    {
        var time = new FakeTimeProvider(DateTimeOffset.Parse("2026-11-14T12:00:00Z"));
        var log = new RecLog();
        var state = new HubState(new OccupancyEngine(time), new AutomationEngine(time, TestOpts.NoWait), new AlertManager(time));
        var r = new MessageRouter(state, log, time, NullLogger<MessageRouter>.Instance, new FakeBus());
        const string ts = "\"ts\":\"2026-11-14T12:00:00Z\"";

        r.Handle("home/ai/status", "{" + ts + ",\"online\":true}");
        r.Handle("home/ai/livingroom/state", "garbage");
        r.Handle("home/ai/livingroom/state", "{" + ts + ",\"seq\":1,\"camera_ok\":true,\"persons\":[{\"track_id\":1,\"zone\":\"sofa\",\"posture\":\"lying\",\"conf\":0.9}]}");
        r.Handle("home/sensor/esp1/env", "{" + ts + ",\"temp_c\":31,\"humidity\":60,\"lux\":10}");
        r.Handle("home/device/fan/state", "{" + ts + ",\"on\":true}");
        r.Handle("home/device/fan/set", "{" + ts + ",\"on\":true,\"source\":\"auto\"}");

        Assert.Contains("occ:Occupied", log.Rows);
        Assert.Contains("env", log.Rows);
        Assert.Contains("cmd", log.Rows);
        Assert.Contains("ai:status", log.Rows);
        var json = System.Text.Json.JsonSerializer.Serialize(state.Snapshot());
        Assert.Contains("\"occupancy\":\"Occupied\"", json);
        Assert.Contains("\"ai\":true", json);
        Assert.Contains("\"temp_c\"".Replace("_c", "C"), json, StringComparison.OrdinalIgnoreCase);

        time.Advance(TimeSpan.FromSeconds(20)); // stale -> Unknown, detected by Tick
        r.Tick();
        Assert.Equal("occ:Unknown", log.Rows[^1]);
    }
}

public class AutomationWiringTests
{
    const string Ts = "\"ts\":\"2026-11-14T12:00:00Z\"";
    readonly FakeTimeProvider time = new(DateTimeOffset.Parse("2026-11-14T12:00:00Z"));
    readonly FakeBus bus = new();
    readonly RecLog log = new();
    readonly HubState state;
    readonly MessageRouter r;

    public AutomationWiringTests()
    {
        state = new HubState(new OccupancyEngine(time), new AutomationEngine(time, TestOpts.NoWait), new AlertManager(time));
        r = new MessageRouter(state, log, time, NullLogger<MessageRouter>.Instance, bus);
        r.Handle("home/ai/status", "{" + Ts + ",\"online\":true}");
        r.Handle("home/device/light/state", "{" + Ts + ",\"on\":false}");
        r.Handle("home/sensor/esp1/env", "{" + Ts + ",\"temp_c\":25,\"humidity\":60,\"lux\":5}");
    }

    void Occupied() => r.Handle("home/ai/livingroom/state", "{" + Ts + ",\"seq\":1,\"camera_ok\":true,\"persons\":[{\"track_id\":1,\"zone\":\"livingroom\",\"posture\":\"standing\",\"conf\":0.9}]}");

    [Fact]
    public void Dark_and_occupied_turns_light_on()
    {
        Occupied();
        var (topic, payload) = Assert.Single(bus.Sent);
        Assert.Equal("home/device/light/set", topic);
        Assert.Contains("\"on\":true", payload);
        Assert.Contains("\"source\":\"auto\"", payload);
        Assert.Equal(1, log.Rows.Count(x => x == "cmd"));
        r.Handle(topic, payload); // bus echo: not logged again, not a manual command
        Assert.Equal(1, log.Rows.Count(x => x == "cmd"));
        time.Advance(TimeSpan.FromMinutes(5));
        Occupied(); // keep AI data fresh
        Assert.Equal(2, bus.Sent.Count); // own auto command did not block the next auto
    }

    [Fact]
    public void Manual_mode_publishes_nothing()
    {
        state.Auto = false;
        Occupied();
        r.Tick();
        Assert.Empty(bus.Sent);
        Assert.Contains("\"mode\":\"manual\"", System.Text.Json.JsonSerializer.Serialize(state.Snapshot()));
    }

    [Fact]
    public void Manual_command_blocks_auto_SC09()
    {
        r.Handle("home/device/light/set", "{" + Ts + ",\"on\":false,\"source\":\"manual\"}");
        Occupied();
        Assert.Empty(bus.Sent);
    }

    [Fact]
    public void PublishManual_validates_id_and_logs_on_echo_only()
    {
        Assert.False(r.PublishManual("tv", true));
        Assert.True(r.PublishManual("fan", true));
        var (topic, payload) = Assert.Single(bus.Sent);
        Assert.Contains("\"source\":\"manual\"", payload);
        Assert.DoesNotContain("cmd", log.Rows);
        r.Handle(topic, payload);
        Assert.Contains("cmd", log.Rows);
    }
}

public class GasTests
{
    const string Ts = "\"ts\":\"2026-11-14T12:00:00Z\"";
    readonly FakeTimeProvider time = new(DateTimeOffset.Parse("2026-11-14T12:00:00Z"));
    readonly FakeBus bus = new();
    readonly HubState state;
    readonly MessageRouter r;

    public GasTests()
    {
        state = new HubState(new OccupancyEngine(time), new AutomationEngine(time, TestOpts.NoWait), new AlertManager(time));
        r = new MessageRouter(state, new RecLog(), time, NullLogger<MessageRouter>.Instance, bus, new AlertWiring([]) { GasAlarm = 1000 });
    }

    void Gas(int raw) { time.Advance(TimeSpan.FromSeconds(2)); r.Handle("home/sensor/esp1/gas", "{" + Ts + ",\"raw\":" + raw + "}"); }
    string Last(string topic) => bus.Sent.Last(s => s.Topic == topic).Payload;

    [Fact]
    public void Leak_turns_buzzer_and_exhaust_on_then_off_with_hysteresis()
    {
        Gas(400);
        Assert.Empty(bus.Sent);
        Gas(1200);
        Assert.True(state.GasAlarm);
        Assert.Contains("\"on\":true", Last("home/sensor/esp1/buzzer/set"));
        Assert.Contains("\"source\":\"alert\"", Last("home/device/relay1/set"));
        Assert.Contains("\"gasAlarm\":true", System.Text.Json.JsonSerializer.Serialize(state.Snapshot()));
        var n = bus.Sent.Count;
        Gas(900); // still above 80% of the limit
        Assert.Equal(n, bus.Sent.Count);
        Gas(700);
        Assert.False(state.GasAlarm);
        Assert.Contains("\"on\":false", Last("home/sensor/esp1/buzzer/set"));
        time.Advance(TimeSpan.FromMinutes(1));
        r.Tick(); // relay off may wait for MinCommandInterval
        Assert.Contains("\"on\":false", Last("home/device/relay1/set"));
    }

    [Fact]
    public void Lock_opens_from_dashboard_and_log_says_unlocked()
    {
        Assert.False(r.PublishManual("nightlight", true)); // relay 3 giờ là quạt
        Assert.True(r.PublishManual("relay3", true));
        Assert.True(r.PublishManual("lock", true));
        var (topic, payload) = bus.Sent.Last();
        Assert.Equal("home/device/lock/set", topic);
        r.Handle(topic, payload);
        r.Handle("home/device/lock/state", "{" + Ts + ",\"on\":true}");
        r.Handle("home/device/lock/state", "{" + Ts + ",\"on\":false}"); // ESP32-S3 tự ngắt: không phải lệnh tay
        var log = state.Decisions.Latest(50).Select(e => e.Message).ToList();
        Assert.Contains("Bạn mở khóa cửa", log);
        Assert.Contains("Cửa đã mở khóa", log);
        Assert.Contains("Cửa đã khóa lại", log);
        Assert.DoesNotContain(log, m => m.Contains("tạm dừng"));
    }

    [Fact]
    public void Relay_manual_works_in_auto_mode_and_does_not_pause_automation()
    {
        Assert.True(r.PublishManual("relay4", true));
        var (topic, payload) = bus.Sent.Last();
        Assert.Equal("home/device/relay4/set", topic);
        r.Handle(topic, payload);
        r.Handle("home/device/relay4/state", "{" + Ts + ",\"on\":true}");
        Assert.DoesNotContain(state.Decisions.Latest(50), e => e.Message.Contains("tạm dừng"));
        Assert.Equal(1000, Assert.IsType<GasMsg>(MqttParser.Parse("home/sensor/esp1/gas", "{" + Ts + ",\"raw\":1000}")).Raw);
        Assert.Throws<FormatException>(() => MqttParser.Parse("home/sensor/esp1/gas", "{" + Ts + ",\"raw\":5000}"));
    }
}

public class AlertWiringTests
{
    const string Ts = "\"ts\":\"2026-11-14T12:00:00Z\"";
    readonly FakeTimeProvider time = new(DateTimeOffset.Parse("2026-11-14T12:00:00Z"));
    readonly FakeBus bus = new();
    readonly RecLog log = new();

    MessageRouter Make(AlertOptions? o = null, AlertWiring? w = null)
    {
        var r = new MessageRouter(new HubState(new OccupancyEngine(time), new AutomationEngine(time, TestOpts.NoWait), new AlertManager(time, o)),
            log, time, NullLogger<MessageRouter>.Instance, bus, w);
        r.Handle("home/ai/status", "{" + Ts + ",\"online\":true}");
        r.Handle("home/device/light/state", "{" + Ts + ",\"on\":true}");
        r.Handle("home/device/fan/state", "{" + Ts + ",\"on\":true}");
        return r;
    }

    // Person walks out the door, then nobody is seen: ExitPending, then AwayConfirmed after VerifyAway.
    void Away(MessageRouter r)
    {
        r.Handle("home/ai/livingroom/state", "{" + Ts + ",\"seq\":1,\"camera_ok\":true,\"persons\":[{\"track_id\":1,\"zone\":\"door\",\"posture\":\"moving\",\"conf\":0.9}]}");
        r.Handle("home/ai/livingroom/transition", "{" + Ts + ",\"track_id\":1,\"from_zone\":\"livingroom\",\"to_zone\":\"door\",\"direction\":\"out\",\"conf\":0.9}");
        r.Handle("home/ai/livingroom/state", "{" + Ts + ",\"seq\":2,\"camera_ok\":true,\"persons\":[]}");
    }

    // Advances in 1 s ticks, keeping AI data fresh with empty-room frames.
    void Run(MessageRouter r, int seconds)
    {
        for (var i = 0; i < seconds; i++)
        {
            time.Advance(TimeSpan.FromSeconds(1));
            r.Handle("home/ai/livingroom/state", "{" + Ts + ",\"seq\":3,\"camera_ok\":true,\"persons\":[]}");
            r.Tick();
        }
    }

    [Fact]
    public void Test_buzzer_on_off_and_alert_end_keeps_test_on()
    {
        var r = Make();
        string Buzz() => bus.Sent.Last(s => s.Topic == "home/sensor/esp1/buzzer/set").Payload;
        r.TestBuzzer(true);
        Assert.Contains("\"on\":true", Buzz());
        Away(r);
        Run(r, 200);
        r.Handle("home/ai/livingroom/state", "{" + Ts + ",\"seq\":9,\"camera_ok\":true,\"persons\":[{\"track_id\":2,\"zone\":\"livingroom\",\"posture\":\"standing\",\"conf\":0.9}]}");
        Assert.Contains("\"on\":true", Buzz()); // hết cảnh báo nhưng còn bật thử
        r.TestBuzzer(false);
        Assert.Contains("\"on\":false", Buzz());
    }

    [Fact]
    public void Away_raises_then_reminds_then_return_cancels_and_buzzer_off()
    {
        var r = Make();
        Away(r);
        Run(r, 200);
        var first = bus.Sent.Where(s => s.Topic == "home/alert/alert-1").ToList();
        Assert.Single(first);
        Assert.Contains("\"level\":\"first\"", first[0].Payload);
        Assert.Contains("\"devices_on\":[\"light\",\"fan\"]", first[0].Payload);
        Assert.Contains("\"on\":true", bus.Sent.Last(s => s.Topic == "home/sensor/esp1/buzzer/set").Payload);
        Assert.Contains("alert+alert-1", log.Rows);

        Run(r, 320);
        Assert.Contains("\"level\":\"reminder\"", bus.Sent.Last(s => s.Topic == "home/alert/alert-1").Payload);

        r.Handle("home/ai/livingroom/state", "{" + Ts + ",\"seq\":9,\"camera_ok\":true,\"persons\":[{\"track_id\":2,\"zone\":\"livingroom\",\"posture\":\"standing\",\"conf\":0.9}]}");
        Assert.Contains(bus.Sent, s => s.Topic == "home/alert/alert-1/cancel" && s.Payload.Contains("person_returned"));
        Assert.Contains("\"on\":false", bus.Sent.Last(s => s.Topic == "home/sensor/esp1/buzzer/set").Payload);
        Assert.Contains("alert-alert-1:person_returned", log.Rows);
    }

    [Fact]
    public void Data_lost_cancels_alert_with_data_lost_reason()
    {
        var r = Make();
        Away(r);
        Run(r, 200);
        time.Advance(TimeSpan.FromSeconds(20)); // AI frames stop -> Unknown
        r.Tick();
        time.Advance(TimeSpan.FromSeconds(60)); // brief loss only freezes the alert
        r.Tick();
        Assert.Contains(bus.Sent, s => s.Topic == "home/alert/alert-1/cancel" && s.Payload.Contains("data_lost"));
        Assert.Contains("alert-alert-1:data_lost", log.Rows);
    }

    [Fact]
    public void Feedback_known_id_ok_unknown_false()
    {
        var r = Make();
        Away(r);
        Run(r, 200);
        Assert.True(r.Feedback("alert-1", true));
        Assert.Contains("fb:alert-1:True", log.Rows);
        Assert.False(r.Feedback("alert-99", true));
    }

    [Fact]
    public void AutoOff_disabled_by_default_sends_nothing()
    {
        var r = Make(w: new AlertWiring(["light", "fan"]));
        Away(r);
        Run(r, 700);
        Assert.DoesNotContain(bus.Sent, s => s.Payload.Contains("\"source\":\"alert\""));
    }

    [Fact]
    public void AutoOff_enabled_turns_off_only_allowed_devices()
    {
        var r = Make(new AlertOptions { AutoOffEnabled = true }, new AlertWiring(["light"]));
        Away(r);
        Run(r, 700);
        var cmd = Assert.Single(bus.Sent, s => s.Payload.Contains("\"source\":\"alert\""));
        Assert.Equal("home/device/light/set", cmd.Topic);
        Assert.Contains("\"on\":false", cmd.Payload);
    }
}

public class ConfigTests
{
    [Fact]
    public void Occupancy_defaults_when_section_missing()
    {
        var o = HubConfig.Occupancy(new ConfigurationBuilder().Build());
        Assert.Equal(TimeSpan.FromSeconds(30), o.VerifyAway);
        Assert.Equal(TimeSpan.FromSeconds(10), o.StateStale);
    }

    [Fact]
    public void Occupancy_binds_section()
    {
        var cfg = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Occupancy:VerifyAway"] = "00:00:05",
            ["Occupancy:StateStale"] = "00:00:03",
        }).Build();
        var o = HubConfig.Occupancy(cfg);
        Assert.Equal(TimeSpan.FromSeconds(5), o.VerifyAway);
        Assert.Equal(TimeSpan.FromSeconds(3), o.StateStale);
        Assert.Equal(["livingroom", "sofa"], o.RoomZones);
    }
}

public class ApiKeyTests
{
    [Theory]
    [InlineData(null, null, true)]
    [InlineData("", "anything", true)]
    [InlineData("k", "k", true)]
    [InlineData("k", "wrong", false)]
    [InlineData("k", null, false)]
    [InlineData("k", "", false)]
    public void Allowed(string? configured, string? supplied, bool ok) => Assert.Equal(ok, ApiKey.Allowed(configured, supplied));
}

public class RouterConcurrencyTests
{
    [Fact]
    public async Task Parallel_handle_tick_and_manual_do_not_throw_or_break_relay_spacing()
    {
        var time = new FakeTimeProvider(DateTimeOffset.Parse("2026-11-14T12:00:00Z"));
        var bus = new FakeBus();
        var r = new MessageRouter(new HubState(new OccupancyEngine(time), new AutomationEngine(time, TestOpts.NoWait), new AlertManager(time)),
            new RecLog(), time, NullLogger<MessageRouter>.Instance, bus);
        var err = new System.Collections.Concurrent.ConcurrentQueue<Exception>();
        void Run(Action a) { try { for (var i = 0; i < 2000; i++) a(); } catch (Exception e) { err.Enqueue(e); } }
        var n = 0;
        await Task.WhenAll(
            Task.Run(() => Run(() => r.Tick())),
            Task.Run(() => Run(() => r.TryPublishManual("light", Interlocked.Increment(ref n) % 2 == 0, out _))),
            Task.Run(() => Run(() => r.TryPublishManual("fan", Interlocked.Increment(ref n) % 2 == 0, out _))),
            Task.Run(() => Run(() => r.Handle("home/device/light/state", "{\"ts\":\"2026-11-14T12:00:00Z\",\"on\":true}"))),
            Task.Run(() => { for (var i = 0; i < 2000; i++) time.Advance(TimeSpan.FromMilliseconds(500)); }));
        Assert.Empty(err);
    }
}

public class ProductionConfigTests
{
    static IConfiguration Cfg(params (string K, string V)[] kv) => new ConfigurationBuilder().AddInMemoryCollection(kv.Select(x => new KeyValuePair<string, string?>(x.K, x.V))).Build();

    [Fact] public void Missing_key_is_reported() => Assert.Equal("Api:Key", ApiKey.MissingForProduction(Cfg(("Mqtt:User", "hub"), ("Mqtt:Password", "p"))));
    [Fact] public void Missing_mqtt_user_is_reported() => Assert.Equal("Mqtt:User", ApiKey.MissingForProduction(Cfg(("Api:Key", "k"), ("Mqtt:Password", "p"))));
    [Fact] public void Complete_config_passes() => Assert.Null(ApiKey.MissingForProduction(Cfg(("Api:Key", "k"), ("Mqtt:User", "hub"), ("Mqtt:Password", "p"))));
}
