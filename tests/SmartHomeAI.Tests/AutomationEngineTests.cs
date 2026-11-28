using Microsoft.Extensions.Time.Testing;
using SmartHomeAI.Core.Automation;
using SmartHomeAI.Core.Occupancy;

namespace SmartHomeAI.Tests;

public class AutomationEngineTests
{
    readonly FakeTimeProvider _t = new(DateTimeOffset.Parse("2026-11-14T12:00:00Z"));
    static readonly AutomationOptions NoWait = new() { StartupGrace = TimeSpan.Zero };
    AutomationEngine E() => new(_t, NoWait);
    static AutomationInput In(OccupancyState s = OccupancyState.Occupied, string zone = "livingroom", string posture = "sitting",
        double? lux = 100, double? temp = 25, bool light = false, bool fan = false, TimeSpan? empty = null, bool night = false, bool noPerson = false)
        => new(s, noPerson ? [] : [new Person(1, zone, posture)], lux, temp, light, fan, null, empty, night);
    static AutomationInput Sofa(bool fan = false) => In(zone: "sofa", fan: fan);
    void At(int hour) => _t.Advance(TimeSpan.FromHours((hour - _t.GetUtcNow().Hour + 24) % 24)); // tới giờ đó (giờ địa phương của FakeTimeProvider = UTC)

    [Fact] public void SC01_DarkOccupied_TurnsLightOn() =>
        Assert.Equal([new DeviceCommand("light", true)], E().Evaluate(In(lux: 10)));

    [Fact] public void SC01_LightAlreadyOn_NoCommand() => Assert.Empty(E().Evaluate(In(lux: 10, light: true)));

    [Fact] public void SC02_Bright_NoCommand() => Assert.Empty(E().Evaluate(In(lux: 50)));

    [Fact] public void SC03_OnSofa_TurnsFanOn_AnyPostureAnyTemp() =>
        Assert.Equal([new DeviceCommand("fan", true)], E().Evaluate(In(zone: "sofa", posture: "sitting", temp: 18)));

    [Fact] public void SC03_FanAlreadyOn_NoCommand() => Assert.Empty(E().Evaluate(Sofa(fan: true)));

    [Fact] public void Fan_off_after_sofa_empty_for_FanOffAfter_but_not_when_camera_lost()
    {
        var e = E();
        Assert.Empty(e.Evaluate(In(fan: true, empty: TimeSpan.FromMinutes(1))));
        Assert.Empty(e.Evaluate(In(OccupancyState.Unknown, fan: true, empty: TimeSpan.FromMinutes(5))));
        Assert.Equal([new DeviceCommand("fan", false, Why: DiagnosisCode.SofaEmpty)], e.Evaluate(In(fan: true, empty: TimeSpan.FromMinutes(2))));
        Assert.Empty(e.Evaluate(In(fan: true, empty: TimeSpan.FromMinutes(2)))); // chờ MinInterval rồi mới gửi lại
    }

    [Fact] public void Night_main_light_never_on_and_off_on_sofa()
    {
        var e = E();
        At(23);
        Assert.DoesNotContain(e.Evaluate(In(lux: 5)), c => c.DeviceId == "light");
        Assert.Contains(new DeviceCommand("light", false, Why: DiagnosisCode.NightOff), e.Evaluate(In(zone: "sofa", lux: 5, light: true, fan: true)));
        At(7);
        Assert.Contains(new DeviceCommand("light", true), E().Evaluate(In(lux: 5)));
    }

    [Fact] public void Night_light_walking_on_sofa_off_morning_off()
    {
        var e = E();
        At(2);
        Assert.Equal([new DeviceCommand("nightlight", true)], e.Evaluate(In(posture: "moving", lux: 5)));
        Assert.Empty(E().Evaluate(In(zone: "sofa", lux: 5, fan: true))); // ngồi ghế: không bật đèn ngủ
        Assert.Contains(new DeviceCommand("nightlight", false, Why: DiagnosisCode.NightLightOff), E().Evaluate(In(zone: "sofa", lux: 5, fan: true, night: true)));
        Assert.Contains(new DeviceCommand("nightlight", false, Why: DiagnosisCode.NightLightOff), E().Evaluate(In(OccupancyState.AwayConfirmed, night: true, noPerson: true)));
        At(6);
        Assert.Contains(new DeviceCommand("nightlight", false, Why: DiagnosisCode.NightLightOff), E().Evaluate(In(lux: 5, light: true, night: true)));
    }

    [Theory]
    [InlineData(OccupancyState.OtherArea)] [InlineData(OccupancyState.Unknown)]
    [InlineData(OccupancyState.AwayConfirmed)] [InlineData(OccupancyState.ExitPending)]
    public void SC05_NotOccupied_NoCommand(OccupancyState s) =>
        Assert.Empty(E().Evaluate(In(s, "sofa", "lying", lux: 0, temp: 35)));

    [Fact]
    public void SC09_Manual_BlocksThatDeviceOnly_ThenExpires()
    {
        var e = E();
        e.OnManualCommand("fan", false);
        _t.Advance(TimeSpan.FromMinutes(29));
        var dark = In(zone: "sofa", posture: "lying", lux: 10, temp: 30);
        Assert.Equal("light", Assert.Single(e.Evaluate(dark)).DeviceId); // fan blocked, light free
        _t.Advance(TimeSpan.FromMinutes(2));
        Assert.Equal("fan", Assert.Single(e.Evaluate(Sofa())).DeviceId);
    }

    [Fact]
    public void Debounce_NoSecondAutoCommandWithin60s()
    {
        var e = E();
        Assert.Single(e.Evaluate(In(lux: 10)));
        _t.Advance(TimeSpan.FromSeconds(30));
        Assert.Empty(e.Evaluate(In(lux: 10))); // still off (e.g. command not yet applied)
        _t.Advance(TimeSpan.FromSeconds(31));
        Assert.Single(e.Evaluate(In(lux: 10)));
    }
}

public class DiagnoseTests
{
    readonly FakeTimeProvider _t = new(DateTimeOffset.Parse("2026-11-14T12:00:00Z"));
    static readonly AutomationOptions NoWait = new() { StartupGrace = TimeSpan.Zero };
    AutomationEngine E() => new(_t, NoWait);
    static AutomationInput In(OccupancyState s = OccupancyState.Occupied, string zone = "livingroom", string posture = "standing",
        double? lux = 100, double? temp = 25, bool light = false, bool fan = false, bool noPerson = false)
        => new(s, noPerson ? [] : [new Person(1, zone, posture)], lux, temp, light, fan);
    static Diagnosis D(AutomationEngine e, AutomationInput i, string dev) => e.Diagnose(i).Single(d => d.DeviceId == dev);

    [Fact] public void WillTurnOn_light_and_fan()
    {
        var e = E();
        Assert.Equal(DiagnosisCode.WillTurnOn, D(e, In(lux: 5), "light").Code);
        Assert.Equal(DiagnosisCode.WillTurnOn, D(e, In(zone: "sofa"), "fan").Code);
    }

    [Fact] public void Diagnose_has_no_side_effects()
    {
        var e = E();
        e.Diagnose(In(lux: 5));
        Assert.Equal(DiagnosisCode.WillTurnOn, D(e, In(lux: 5), "light").Code);
        Assert.Single(e.Evaluate(In(lux: 5)));
    }

    [Fact] public void AlreadyOn() => Assert.Equal(DiagnosisCode.AlreadyOn, D(E(), In(lux: 5, light: true), "light").Code);

    [Fact] public void NotOccupied_carries_state()
    {
        var d = D(E(), In(OccupancyState.OtherArea), "fan");
        Assert.Equal(DiagnosisCode.NotOccupied, d.Code);
        Assert.Equal(OccupancyState.OtherArea, d.Params["state"]);
    }

    [Fact] public void LightBrightEnough() => Assert.Equal(DiagnosisCode.LightBrightEnough, D(E(), In(lux: 50), "light").Code);
    [Fact] public void NoLuxData() => Assert.Equal(DiagnosisCode.NoLuxData, D(E(), In(lux: null), "light").Code);

    [Fact] public void FanNotOnSofa_carries_zone()
    {
        var d = D(E(), In(), "fan");
        Assert.Equal(DiagnosisCode.FanNotOnSofa, d.Code);
        Assert.Equal("livingroom", d.Params["zone"]);
        Assert.Null(D(E(), In(noPerson: true), "fan").Params["zone"]);
    }

    [Fact] public void BlockedByManual_seconds_left()
    {
        var e = E();
        e.OnManualCommand("fan", false);
        _t.Advance(TimeSpan.FromMinutes(8));
        var d = D(e, In(zone: "sofa"), "fan");
        Assert.Equal(DiagnosisCode.BlockedByManual, d.Code);
        Assert.Equal(22 * 60.0, d.Params["seconds"]);
    }

    [Fact] public void Cooldown_seconds_left()
    {
        var e = E();
        e.Evaluate(In(lux: 5));
        _t.Advance(TimeSpan.FromSeconds(20));
        var d = D(e, In(lux: 5), "light");
        Assert.Equal(DiagnosisCode.Cooldown, d.Code);
        Assert.Equal(40.0, d.Params["seconds"]);
    }

    // Tắt đèn khi phòng đủ sáng (BrightLux 400, BrightFor 10 phút)
    AutomationEngine AutoOnLight()
    {
        var e = E();
        Assert.Equal([new DeviceCommand("light", true)], e.Evaluate(In(lux: 10)));
        e.OnDeviceState("light", true);
        return e;
    }

    [Fact] public void Bright_AutoOnLight_TurnsOffAfterBrightFor()
    {
        var e = AutoOnLight();
        Assert.Empty(e.Evaluate(In(lux: 500, light: true)));
        _t.Advance(TimeSpan.FromMinutes(9));
        Assert.Empty(e.Evaluate(In(lux: 500, light: true)));
        _t.Advance(TimeSpan.FromMinutes(1));
        Assert.Equal([new DeviceCommand("light", false, Why: DiagnosisCode.BrightOff)], e.Evaluate(In(lux: 500, light: true)));
        Assert.Empty(e.Evaluate(In(lux: 500, light: true))); // một lần cho mỗi lần tự bật
    }

    [Fact] public void Bright_DipBelowThreshold_RestartsCount()
    {
        var e = AutoOnLight();
        e.Evaluate(In(lux: 500, light: true));
        _t.Advance(TimeSpan.FromMinutes(8));
        e.Evaluate(In(lux: 300, light: true)); // mây che
        _t.Advance(TimeSpan.FromMinutes(1));
        e.Evaluate(In(lux: 500, light: true));
        _t.Advance(TimeSpan.FromMinutes(9));
        Assert.Empty(e.Evaluate(In(lux: 500, light: true)));
    }

    [Fact] public void Bright_ManualLight_NeverTurnedOff()
    {
        var e = AutoOnLight();
        e.OnManualCommand("light", true); // người bật lại bằng tay (vd đọc sách)
        e.Evaluate(In(lux: 900, light: true));
        _t.Advance(TimeSpan.FromMinutes(30));
        Assert.Empty(e.Evaluate(In(lux: 900, light: true)));
    }

    [Fact] public void Bright_ZeroDisables()
    {
        var e = AutoOnLight();
        e.Options = e.Options with { BrightLux = 0 };
        e.Evaluate(In(lux: 900, light: true));
        _t.Advance(TimeSpan.FromMinutes(30));
        Assert.Empty(e.Evaluate(In(lux: 900, light: true)));
    }
}
