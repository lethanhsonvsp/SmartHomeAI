using System.Globalization;
using SmartHomeAI.Core.Automation;
using SmartHomeAI.Core.Occupancy;

namespace SmartHomeAI.Hub;

/// <summary>Vietnamese wording of decisions; decimals use a comma.</summary>
public static class DecisionText
{
    public static string DeviceName(string id) => id switch
    {
        "light" => "đèn", "fan" => "quạt phòng khách", GasFan => "quạt hút",
        "relay3" => "quạt relay 3", "relay4" => "quạt relay 4 (chuyển động)", Lock => "khóa cửa", _ => id
    };
    /// <summary>Relay bấm tay được cả khi Auto, Hub không tự điều khiển (trừ relay1 khi rò ga; relay4 do ESP32-S3 tự bật theo SR505). Kênh 2 là fan, đi qua tự động hóa như đèn.</summary>
    public static bool IsRelay(string id) => id is GasFan or "relay3" or "relay4" or Lock;
    /// <summary>Relay đơn của khóa cửa: on = mở khóa, ESP32-S3 tự ngắt sau vài giây.</summary>
    public const string Lock = "lock";
    /// <summary>"Quạt hút đã bật"; với khóa cửa nói rõ mở/khóa vì "bật khóa" dễ hiểu ngược.</summary>
    public static string Reported(string id, bool on) => id == Lock ? (on ? "Cửa đã mở khóa" : "Cửa đã khóa lại") : $"{Cap(DeviceName(id))} đã {(on ? "bật" : "tắt")}";
    public static string ManualRelay(string id, bool on) => id == Lock ? (on ? "Bạn mở khóa cửa" : "Bạn khóa cửa lại") : $"Bạn {(on ? "bật" : "tắt")} {DeviceName(id)} bằng tay";
    /// <summary>Kênh nối quạt hút, tự bật khi rò ga.</summary>
    public const string GasFan = "relay1";
    public static string Zone(string? z) => z switch
    {
        "livingroom" => "phòng khách", "sofa" => "sofa", "door" => "cửa", "other_exit" => "lối sang khu khác", _ => "không rõ"
    };
    public static string State(OccupancyState s) => s switch
    {
        OccupancyState.Occupied => "Có người",
        OccupancyState.OtherArea => "Người ở khu vực khác",
        OccupancyState.ExitPending => "Đang chờ xác nhận rời phòng",
        OccupancyState.AwayConfirmed => "Đã rời phòng",
        _ => "Chưa rõ (mất dữ liệu)",
    };

    static string N(object? v, string fmt = "0.#") => Convert.ToDouble(v, CultureInfo.InvariantCulture).ToString(fmt, CultureInfo.InvariantCulture).Replace('.', ',');
    public static string Cap(string s) => char.ToUpper(s[0]) + s[1..];
    static string Minutes(object? seconds) => Convert.ToDouble(seconds, CultureInfo.InvariantCulture) is var s && s >= 90 ? $"{Math.Ceiling(s / 60)} phút" : $"{s} giây";

    static string H(object? t) => $"{((TimeSpan)t!).Hours}h";

    public static string TurnOn(Diagnosis d) => d.DeviceId switch
    {
        "light" => $"Bật đèn: phòng tối ({N(d.Params["lux"])} lux < {N(d.Params["threshold"])})",
        _ => $"Bật quạt phòng khách: có người ở ghế đủ {Minutes(d.Params["seconds"])}",
    };

    public static string TurnOff(DeviceCommand c, AutomationOptions o) => c.Why switch
    {
        DiagnosisCode.BrightOff => $"Tắt đèn: phòng đủ sáng (từ {o.BrightLux:0} lux suốt {o.BrightFor.TotalMinutes:0} phút)",
        DiagnosisCode.NightOff => $"Tắt đèn: chế độ đêm ({H(o.NightStart)}–{H(o.NightEnd)}) và có người ngồi ghế",
        DiagnosisCode.SofaEmpty => $"Tắt quạt phòng khách: không còn ai ở ghế suốt {Minutes(o.FanOffAfter.TotalSeconds)}",
        _ => $"Tắt {DeviceName(c.DeviceId)}",
    };

    public static string Wait(Diagnosis d)
    {
        var name = Cap(DeviceName(d.DeviceId));
        if (d.Code == DiagnosisCode.StartingUp) return "Đang chờ thiết bị báo trạng thái sau khi khởi động";
        if (d.Code == DiagnosisCode.DeviceUnresponsive) return $"{name} không phản hồi sau {d.Params["count"]} lần: dừng gửi lệnh tự động cho tới khi thiết bị báo trạng thái";
        if (d.Code == DiagnosisCode.AutoLocked) return $"{name} bị khóa tự động 1 giờ: đã đổi {d.Params["count"]} lần trong 1 giờ (nghi bật tắt liên tục)";
        var why = d.Code switch
        {
            DiagnosisCode.SofaNotLongEnough => $"mới ở ghế {N(d.Params["seconds"])} s, chờ đủ {N(d.Params["need"])} s",
            DiagnosisCode.NightMode => $"chế độ đêm ({H(d.Params["start"])}–{H(d.Params["end"])})",
            DiagnosisCode.NotOccupied => $"hiện diện đang là \"{State((OccupancyState)d.Params["state"]!)}\"",
            DiagnosisCode.LightBrightEnough => $"phòng đủ sáng ({N(d.Params["lux"])} lux ≥ {N(d.Params["threshold"])})",
            DiagnosisCode.NoLuxData => "chưa có dữ liệu độ sáng",
            DiagnosisCode.FanNotOnSofa => d.Params["zone"] is string z ? $"chưa có ai ở ghế (đang ở: {Zone(z)})" : "chưa có ai ở ghế (chưa thấy ai)",
            DiagnosisCode.BlockedByManual => $"bạn vừa tắt tay, tự động tạm dừng còn {Minutes(d.Params["seconds"])}",
            DiagnosisCode.Cooldown => $"vừa ra lệnh bật, chờ thêm {Minutes(d.Params["seconds"])}",
            _ => d.Code.ToString(),
        };
        return $"{name} chưa bật: {why}";
    }
}
