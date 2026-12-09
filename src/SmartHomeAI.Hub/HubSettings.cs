using System.Text.Json;
using System.Text.Json.Nodes;
using SmartHomeAI.Core.Alerts;
using SmartHomeAI.Core.Automation;
using SmartHomeAI.Core.Occupancy;

namespace SmartHomeAI.Hub;

/// <summary>Thông số gửi xuống bộ cảm biến (ESP32-S3) qua home/sensor/config, retained: nối lại hay khởi động lại vẫn nhận.</summary>
public record SensorConfig
{
    public int EnvSec { get; init; } = 10;
    public double TempOffset { get; init; }
    public double HumOffset { get; init; }
    public double LuxScale { get; init; } = 1;
    public const int DefaultGasAlarm = 1800;
    /// <summary>Ngưỡng rò ga, mức ADC thô của MQ-2 (0..4095). Hub và ESP32-S3 (dự phòng khi mất Hub) cùng dùng.</summary>
    public int GasAlarm { get; init; } = DefaultGasAlarm;
    /// <summary>Tần số PWM của còi thụ động (Hz); còi to nhất quanh tần số cộng hưởng ghi trên còi (thường 2–4 kHz).</summary>
    public int BuzzerHz { get; init; } = 2700;
    /// <summary>Âm lượng còi 1..100 %: độ rộng xung kích (100 % = xung 50 %, to nhất).</summary>
    public int BuzzerVol { get; init; } = 100;
}

/// <summary>User-facing settings edited on the Dashboard Settings page. Times are whole seconds or minutes, as shown in the UI.</summary>
public record HubSettings(
    double DarkLux, double BrightLux, int BrightOffMin, int SofaSec, int FanOffMin, int NightStartHour, int NightEndHour, int ManualBlockMin,
    int MinHoldOnSec, int MinHoldOffSec, int MaxAutoChangesPerHour, int AutoLockMin,
    int VerifyAwaySec, int AlertFirstMin, int AlertRemindMin,
    bool AutoOffEnabled, string[] AutoOffAllowed, int AutoOffMin,
    int SensorEnvSec, double TempOffset, double HumOffset, double LuxScale, int GasAlarm, int BuzzerHz = 2700, int BuzzerVol = 100)
{
    public static HubSettings Read(AutomationOptions a, OccupancyOptions o, AlertOptions al, IReadOnlyCollection<string> allowed, SensorConfig sc) => new(
        a.DarkLux, a.BrightLux, M(a.BrightFor), S(a.SofaFor), M(a.FanOffAfter), a.NightStart.Hours, a.NightEnd.Hours, M(a.ManualBlock),
        S(a.MinHoldOn), S(a.MinHoldOff), a.MaxAutoChangesPerHour, M(a.AutoLockFor),
        S(o.VerifyAway), M(al.FirstAfter), M(al.RemindEvery),
        al.AutoOffEnabled, [.. allowed], M(al.AutoOffAfter),
        sc.EnvSec, sc.TempOffset, sc.HumOffset, sc.LuxScale, sc.GasAlarm, sc.BuzzerHz, sc.BuzzerVol);

    static int S(TimeSpan t) => (int)Math.Round(t.TotalSeconds);
    static int M(TimeSpan t) => (int)Math.Round(t.TotalMinutes);

    /// <summary>First out-of-range field as a Vietnamese message for the UI, or null when valid.</summary>
    public string? Validate()
    {
        string? R(double v, double lo, double hi, string name) => v >= lo && v <= hi ? null : $"{name} phải từ {lo} đến {hi}";
        return R(DarkLux, 0, 2000, "Ngưỡng tối (lux)") ?? R(BrightLux, 0, 100000, "Ngưỡng tắt đèn khi sáng (lux)")
            ?? (BrightLux > 0 && BrightLux <= DarkLux ? "Ngưỡng tắt đèn khi sáng phải lớn hơn ngưỡng tối (hoặc 0 để tắt luật)" : null)
            ?? R(BrightOffMin, 1, 240, "Sáng liên tục bao lâu thì tắt (phút)") ?? R(SofaSec, 0, 600, "Ngồi ghế bao lâu thì bật quạt (giây)")
            ?? R(FanOffMin, 1, 240, "Rời ghế bao lâu thì tắt quạt (phút)") ?? R(NightStartHour, 0, 23, "Giờ bắt đầu đêm") ?? R(NightEndHour, 0, 23, "Giờ hết đêm")
            ?? R(ManualBlockMin, 0, 720, "Thời gian nhường sau khi bấm tay (phút)") ?? R(MinHoldOnSec, 0, 3600, "Giữ bật tối thiểu (giây)")
            ?? R(MinHoldOffSec, 0, 3600, "Giữ tắt tối thiểu (giây)") ?? R(MaxAutoChangesPerHour, 1, 60, "Số lần tự đổi tối đa mỗi giờ")
            ?? R(AutoLockMin, 1, 1440, "Thời gian khóa tự động (phút)") ?? R(VerifyAwaySec, 5, 600, "Thời gian xác nhận vắng (giây)")
            ?? R(AlertFirstMin, 0, 120, "Cảnh báo sau (phút)") ?? R(AlertRemindMin, 1, 120, "Nhắc lại mỗi (phút)") ?? R(AutoOffMin, 1, 240, "Tự tắt sau (phút)")
            ?? R(SensorEnvSec, 2, 3600, "Chu kỳ gửi số đo (giây)") ?? R(TempOffset, -10, 10, "Hiệu chỉnh nhiệt độ (°C)")
            ?? R(HumOffset, -20, 20, "Hiệu chỉnh độ ẩm (%)") ?? R(LuxScale, 0.1, 10, "Hệ số ánh sáng") ?? R(GasAlarm, 200, 4095, "Ngưỡng báo rò ga") ?? R(BuzzerHz, 500, 5000, "Tần số còi (Hz)") ?? R(BuzzerVol, 1, 100, "Âm lượng còi (%)")
            ?? (AutoOffAllowed is null || AutoOffAllowed.Any(d => d is not ("light" or "fan")) ? "Thiết bị tự tắt chỉ gồm light, fan" : null);
    }
}

/// <summary>Applies settings to the running engines at once and saves them to a JSON file in appsettings shape, which Program loads on the next start.</summary>
public class SettingsService(AutomationEngine automation, OccupancyEngine occupancy, AlertManager alerts, AlertWiring wiring, IConfiguration cfg, ILogger<SettingsService> log, IMqttPublisher bus)
{
    public const string SensorTopic = "home/sensor/config";
    readonly object _gate = new();
    SensorConfig _sensor = cfg.GetSection("Sensor").Get<SensorConfig>() ?? new();
    public static string PathOf(IConfiguration cfg) => Path.GetFullPath(cfg["Settings:Path"] ?? "./data/settings.json");

    public HubSettings Current
    {
        get { lock (_gate) return HubSettings.Read(automation.Options, occupancy.Options, alerts.Options, wiring.AutoOffAllowed, _sensor); }
    }

    /// <summary>Returns an error message, or null when applied and saved.</summary>
    public string? Update(HubSettings s)
    {
        if (s.Validate() is { } err) return err;
        Func<double, TimeSpan> sec = TimeSpan.FromSeconds, min = TimeSpan.FromMinutes;
        string[] allowed = [.. s.AutoOffAllowed.Distinct()];
        lock (_gate)
        {
            automation.Options = automation.Options with
            {
                DarkLux = s.DarkLux, BrightLux = s.BrightLux, BrightFor = min(s.BrightOffMin), SofaFor = sec(s.SofaSec), FanOffAfter = min(s.FanOffMin),
                NightStart = TimeSpan.FromHours(s.NightStartHour), NightEnd = TimeSpan.FromHours(s.NightEndHour), ManualBlock = min(s.ManualBlockMin),
                MinHoldOn = sec(s.MinHoldOnSec), MinHoldOff = sec(s.MinHoldOffSec), MaxAutoChangesPerHour = s.MaxAutoChangesPerHour, AutoLockFor = min(s.AutoLockMin),
            };
            occupancy.Options = occupancy.Options with { VerifyAway = sec(s.VerifyAwaySec) };
            // IdPrefix and the other alert fields stay as they are
            alerts.Options = alerts.Options with { FirstAfter = min(s.AlertFirstMin), RemindEvery = min(s.AlertRemindMin), AutoOffEnabled = s.AutoOffEnabled, AutoOffAfter = min(s.AutoOffMin) };
            wiring.AutoOffAllowed = allowed;
            wiring.GasAlarm = s.GasAlarm;
            _sensor = new() { EnvSec = s.SensorEnvSec, TempOffset = s.TempOffset, HumOffset = s.HumOffset, LuxScale = s.LuxScale, GasAlarm = s.GasAlarm, BuzzerHz = s.BuzzerHz, BuzzerVol = s.BuzzerVol };
            Save(s, allowed);
        }
        PublishSensor();
        return null;
    }

    /// <summary>Gửi cấu hình xuống bộ cảm biến (retained). Gọi khi lưu và mỗi lần Hub nối MQTT.</summary>
    public void PublishSensor()
    {
        SensorConfig c; lock (_gate) c = _sensor;
        var msg = new JsonObject { ["ts"] = DateTimeOffset.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"), ["env_sec"] = c.EnvSec, ["temp_offset"] = c.TempOffset, ["hum_offset"] = c.HumOffset, ["lux_scale"] = c.LuxScale, ["gas_alarm"] = c.GasAlarm, ["buzzer_hz"] = c.BuzzerHz, ["buzzer_vol"] = c.BuzzerVol };
        bus.Publish(SensorTopic, msg.ToJsonString(), true);
    }

    void Save(HubSettings s, string[] allowed)
    {
        static string T(TimeSpan t) => t.ToString("c");
        Func<double, TimeSpan> sec = TimeSpan.FromSeconds, min = TimeSpan.FromMinutes;
        var doc = new JsonObject
        {
            ["Automation"] = new JsonObject
            {
                ["DarkLux"] = s.DarkLux, ["BrightLux"] = s.BrightLux, ["BrightFor"] = T(min(s.BrightOffMin)), ["SofaFor"] = T(sec(s.SofaSec)), ["FanOffAfter"] = T(min(s.FanOffMin)),
                ["NightStart"] = T(TimeSpan.FromHours(s.NightStartHour)), ["NightEnd"] = T(TimeSpan.FromHours(s.NightEndHour)), ["ManualBlock"] = T(min(s.ManualBlockMin)),
                ["MinHoldOn"] = T(sec(s.MinHoldOnSec)), ["MinHoldOff"] = T(sec(s.MinHoldOffSec)), ["MaxAutoChangesPerHour"] = s.MaxAutoChangesPerHour, ["AutoLockFor"] = T(min(s.AutoLockMin)),
            },
            ["Occupancy"] = new JsonObject { ["VerifyAway"] = T(sec(s.VerifyAwaySec)) },
            ["Alerts"] = new JsonObject
            {
                ["FirstAfter"] = T(min(s.AlertFirstMin)), ["RemindEvery"] = T(min(s.AlertRemindMin)), ["AutoOffEnabled"] = s.AutoOffEnabled,
                ["AutoOffAfter"] = T(min(s.AutoOffMin)), ["AutoOffAllowed"] = new JsonArray([.. allowed.Select(a => (JsonNode)a)]),
            },
            ["Sensor"] = new JsonObject { ["EnvSec"] = s.SensorEnvSec, ["TempOffset"] = s.TempOffset, ["HumOffset"] = s.HumOffset, ["LuxScale"] = s.LuxScale, ["GasAlarm"] = s.GasAlarm, ["BuzzerHz"] = s.BuzzerHz, ["BuzzerVol"] = s.BuzzerVol },
        };
        var path = PathOf(cfg);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var tmp = path + ".tmp"; // ghi tạm rồi đổi tên: mất điện giữa chừng không làm hỏng file cũ
            File.WriteAllText(tmp, doc.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
            File.Move(tmp, path, true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log.LogWarning("Cannot save settings ({Type}); applied until restart only", ex.GetType().Name);
        }
    }
}
