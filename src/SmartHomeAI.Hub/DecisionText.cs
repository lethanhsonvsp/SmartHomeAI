using System.Globalization;
using SmartHomeAI.Core.Automation;
using SmartHomeAI.Core.Occupancy;

namespace SmartHomeAI.Hub;

/// <summary>Vietnamese wording of decisions; decimals use a comma.</summary>
public static class DecisionText
{
    public static string DeviceName(string id) => id switch
    {
        "light" => "đèn", "fan" => "quạt phòng khách", "nightlight" => "đèn ngủ", GasFan => "quạt hút", _ when IsRelay(id) => "relay " + id[5..], _ => id
    };
    /// <summary>Kênh relay chỉ bật tay (relay1 thêm luật rò ga). Kênh 2, 3 là fan và nightlight, đi qua tự động hóa như đèn.</summary>
    public static bool IsRelay(string id) => id is "relay1" or "relay4";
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
        "nightlight" => $"Bật đèn ngủ: ban đêm, có người đi lại và phòng tối ({N(d.Params["lux"])} lux < {N(d.Params["threshold"])})",
        _ => $"Bật quạt phòng khách: có người ở ghế đủ {Minutes(d.Params["seconds"])}",
    };

    public static string TurnOff(DeviceCommand c, AutomationOptions o) => c.Why switch
    {
        DiagnosisCode.BrightOff => $"Tắt đèn: phòng đủ sáng (từ {o.BrightLux:0} lux suốt {o.BrightFor.TotalMinutes:0} phút)",
        DiagnosisCode.NightOff => $"Tắt đèn: chế độ đêm ({H(o.NightStart)}–{H(o.NightEnd)}) và có người ngồi ghế",
        DiagnosisCode.SofaEmpty => $"Tắt quạt phòng khách: không còn ai ở ghế suốt {Minutes(o.FanOffAfter.TotalSeconds)}",
        DiagnosisCode.NightLightOff => "Tắt đèn ngủ: hết giờ đêm, có người ngồi ghế hoặc không còn ai",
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
            DiagnosisCode.NightMode => $"chế độ đêm ({H(d.Params["start"])}–{H(d.Params["end"])}), dùng đèn ngủ",
            DiagnosisCode.NotNight => "chỉ dùng ban đêm",
            DiagnosisCode.NightLightOnSofa => "người đang ngồi ghế",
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
