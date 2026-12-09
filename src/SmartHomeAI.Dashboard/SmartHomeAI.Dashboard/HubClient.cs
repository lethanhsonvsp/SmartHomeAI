using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SmartHomeAI.Dashboard;

public record Env(double TempC, double Humidity, double? Lux, DateTimeOffset Ts = default);
public record Door(bool Open);
public record Device(bool On);
public record Gas(int Raw, DateTimeOffset Ts = default);
public record PersonInfo(int TrackId, string Zone, string Posture, double Conf);
public record HubSnapshot(string Mode, string Occupancy, Dictionary<string, Env> Env, Dictionary<string, Door> Door,
    Dictionary<string, Device> Devices, Dictionary<string, bool> Online, List<PersonInfo>? Persons = null, int PersonCount = 0,
    Dictionary<string, Gas>? Gas = null, bool GasAlarm = false, Dictionary<string, string>? Link = null);
// Hub /api/alerts is snake_case (raised_at, cancelled_at); reason: PersonReturned|DevicesOff|DataLost|null; feedback: None|Correct|Wrong.
public record AlertItem(string Id,
    [property: JsonPropertyName("raised_at")] DateTimeOffset RaisedAt,
    [property: JsonPropertyName("cancelled_at")] DateTimeOffset? CancelledAt,
    string? Reason, string Feedback);

public record EnvPt(DateTimeOffset Ts, double TempC, double Humidity, double? Lux);
public record OccPt(DateTimeOffset Ts, string State);
public record PersonPt(DateTimeOffset Ts, int Count);
public record EspState(double TempC, double Humidity, double Lux, bool DoorOpen, bool Buzzer);
// Hub /api/events (camelCase): kind auto|wait|manual|device|alert|occupancy; Message đã định dạng tiếng Việt.
public record EventItem(DateTimeOffset Ts, string Kind, string? Device, bool? On, string Message);
public record TapoStatus(string State, string? Error, string? Host = null);
/// <summary>Thông số tự động hóa/cảnh báo của Hub (GET/PUT /api/settings); có setter để form bind thẳng.</summary>
public class HubSettings
{
    public double DarkLux { get; set; } public double BrightLux { get; set; } public int BrightOffMin { get; set; } public int SofaSec { get; set; } public int FanOffMin { get; set; } public int NightStartHour { get; set; } public int NightEndHour { get; set; } public int ManualBlockMin { get; set; }
    public int MinHoldOnSec { get; set; } public int MinHoldOffSec { get; set; } public int MaxAutoChangesPerHour { get; set; } public int AutoLockMin { get; set; }
    public int VerifyAwaySec { get; set; } public int AlertFirstMin { get; set; } public int AlertRemindMin { get; set; }
    public bool AutoOffEnabled { get; set; } public string[] AutoOffAllowed { get; set; } = []; public int AutoOffMin { get; set; }
    public int SensorEnvSec { get; set; } public double TempOffset { get; set; } public double HumOffset { get; set; } public double LuxScale { get; set; } public int GasAlarm { get; set; } public int BuzzerHz { get; set; } = 2700; public int BuzzerVol { get; set; } = 100;
}
public record History(List<EnvPt> Env, List<OccPt> Occupancy, List<PersonPt> Persons);

/// <summary>Server-side client for the Hub REST API; null/false results mean Hub unreachable or failed.</summary>
public class HubClient(HttpClient http)
{
    static readonly JsonSerializerOptions J = new(JsonSerializerDefaults.Web);

    async Task<T?> Get<T>(string url) where T : class
    {
        try { return await http.GetFromJsonAsync<T>(url, J); } catch (Exception) { return null; }
    }

    async Task<bool> Post(string url, object body)
    {
        try { return (await http.PostAsJsonAsync(url, body, J)).IsSuccessStatusCode; } catch (Exception) { return false; }
    }

    public Task<HubSnapshot?> State() => Get<HubSnapshot>("/api/state");
    public Task<List<AlertItem>?> Alerts() => Get<List<AlertItem>>("/api/alerts");
    public Task<History?> History(int minutes) => Get<History>($"/api/history?minutes={minutes}");
    /// <summary>Items null = Hub không trả lời; Unsupported = Hub cũ chưa có /api/events (404).</summary>
    public async Task<(List<EventItem>? Items, bool Unsupported)> Events(int limit = 50)
    {
        try
        {
            var r = await http.GetAsync($"/api/events?limit={limit}");
            if (r.StatusCode == System.Net.HttpStatusCode.NotFound) return (null, true);
            return (r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<List<EventItem>>(J) : null, false);
        }
        catch (Exception) { return (null, false); }
    }
    public Task<bool> SetMode(bool auto) => Post("/api/mode", new { auto });
    public Task<bool> SetDevice(string id, bool on) => Post($"/api/device/{id}", new { on });
    public Task<bool> SetBuzzer(bool on) => Post("/api/buzzer", new { on });
    public Task<HubSettings?> Settings() => Get<HubSettings>("/api/settings");
    /// <summary>null khi đã lưu; ngược lại là câu lỗi để hiện cạnh form.</summary>
    public async Task<string?> SaveSettings(HubSettings s)
    {
        try
        {
            var r = await http.PutAsJsonAsync("/api/settings", s, J);
            if (r.IsSuccessStatusCode) return null;
            var e = await r.Content.ReadFromJsonAsync<Dictionary<string, string>>(J);
            return e?.GetValueOrDefault("error") ?? $"Hub từ chối (mã {(int)r.StatusCode})";
        }
        catch (Exception) { return "Không nối được Hub"; }
    }
    public Task<TapoStatus?> Tapo() => Get<TapoStatus>("/api/tapo");
    public Task<bool> TapoLogin(string user, string password, string host) => Post("/api/tapo/login", new { user, password, host });
    public Task<bool> TapoLogout() => Post("/api/tapo/logout", new { });
    public Task<bool> Feedback(string id, bool correct) => Post($"/api/alerts/{Uri.EscapeDataString(id)}/feedback", new { correct });
}
