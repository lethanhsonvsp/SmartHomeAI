using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using SmartHomeAI.Core.Alerts;
using SmartHomeAI.Core.Automation;
using SmartHomeAI.Core.Occupancy;

namespace SmartHomeAI.Hub.Tests;

public class SettingsTests : IDisposable
{
    readonly string _dir = Directory.CreateTempSubdirectory().FullName;
    readonly FakeTimeProvider _t = new();
    readonly FakeBus Bus = new();
    string FilePath => Path.Combine(_dir, "settings.json");

    (SettingsService S, AutomationEngine A, OccupancyEngine O, AlertManager Al, AlertWiring W) Make(IConfiguration? cfg = null)
    {
        cfg ??= new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["Settings:Path"] = FilePath }).Build();
        var a = new AutomationEngine(_t, cfg.GetSection("Automation").Get<AutomationOptions>());
        var o = new OccupancyEngine(_t, HubConfig.Occupancy(cfg));
        var al = new AlertManager(_t, (cfg.GetSection("Alerts").Get<AlertOptions>() ?? new()) with { IdPrefix = "x-" });
        var w = new AlertWiring(cfg.GetSection("Alerts:AutoOffAllowed").Get<string[]>() ?? []);
        return (new SettingsService(a, o, al, w, cfg, NullLogger<SettingsService>.Instance, Bus), a, o, al, w);
    }

    [Fact]
    public void Invalid_value_is_rejected_and_nothing_changes()
    {
        var (s, a, _, _, _) = Make();
        var err = s.Update(s.Current with { DarkLux = -1 });
        Assert.Contains("Ngưỡng tối", err);
        Assert.Equal(50, a.Options.DarkLux);
        Assert.False(File.Exists(FilePath));
        Assert.NotNull(s.Update(s.Current with { AutoOffAllowed = ["heater"] }));
    }

    [Fact]
    public void Update_applies_live_saves_and_reloads_on_restart()
    {
        var (s, a, o, al, w) = Make();
        Assert.Null(s.Update(s.Current with { DarkLux = 80, VerifyAwaySec = 45, AutoOffEnabled = true, AutoOffAllowed = ["light", "fan"], AutoOffMin = 5 }));
        Assert.Equal(80, a.Options.DarkLux);
        Assert.Equal(TimeSpan.FromSeconds(45), o.Options.VerifyAway);
        Assert.True(al.Options.AutoOffEnabled);
        Assert.Equal(TimeSpan.FromMinutes(5), al.Options.AutoOffAfter);
        Assert.Equal("x-", al.Options.IdPrefix); // fields not on the page are kept
        Assert.Equal(["light", "fan"], w.AutoOffAllowed);

        // Restart: Program loads the saved file on top of appsettings
        var cfg = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Settings:Path"] = FilePath, ["Automation:DarkLux"] = "50" })
            .AddJsonFile(FilePath, optional: true).Build();
        var again = Make(cfg).S.Current;
        Assert.Equal(80, again.DarkLux);
        Assert.Equal(45, again.VerifyAwaySec);
        Assert.True(again.AutoOffEnabled);
        Assert.Equal(5, again.AutoOffMin);
        Assert.Equal(["light", "fan"], again.AutoOffAllowed);
    }

    [Fact]
    public void Sensor_config_is_published_retained_and_kept_on_restart()
    {
        var (s, _, _, _, _) = Make();
        Assert.Null(s.Update(s.Current with { SensorEnvSec = 30, TempOffset = -1.5, LuxScale = 2, BuzzerHz = 3200, BuzzerVol = 20 }));
        var (topic, payload) = Bus.Sent[^1];
        Assert.Equal(SettingsService.SensorTopic, topic);
        Assert.Contains(SettingsService.SensorTopic, Bus.Retained);
        using var doc = System.Text.Json.JsonDocument.Parse(payload);
        Assert.Equal(30, doc.RootElement.GetProperty("env_sec").GetInt32());
        Assert.Equal(-1.5, doc.RootElement.GetProperty("temp_offset").GetDouble());
        Assert.Equal(2, doc.RootElement.GetProperty("lux_scale").GetDouble());
        Assert.Equal(3200, doc.RootElement.GetProperty("buzzer_hz").GetInt32());
        Assert.Equal(20, doc.RootElement.GetProperty("buzzer_vol").GetInt32());

        var cfg = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["Settings:Path"] = FilePath }).AddJsonFile(FilePath).Build();
        var again = Make(cfg).S.Current;
        Assert.Equal(30, again.SensorEnvSec);
        Assert.Equal(-1.5, again.TempOffset);
        Assert.Equal(3200, again.BuzzerHz);
        Assert.Equal(20, again.BuzzerVol);
        Assert.NotNull(s.Update(s.Current with { BuzzerVol = 0 }));
        Assert.NotNull(s.Update(s.Current with { BuzzerHz = 100 })); // ngoài 500..5000: từ chối
        Assert.NotNull(s.Update(s.Current with { SensorEnvSec = 1 })); // dưới 2 giây: từ chối
    }

    public void Dispose() => Directory.Delete(_dir, true);
}
