using System.Threading.Channels;
using Microsoft.Data.Sqlite;

namespace SmartHomeAI.Hub;

public interface IEventLog
{
    void Env(EnvMsg m);
    void Door(DoorMsg m);
    void Command(DeviceSetMsg m);
    void AiEvent(DateTimeOffset ts, string kind, string json);
    void Occupancy(DateTimeOffset ts, string state);
    void AlertRaised(string id, DateTimeOffset ts);
    void AlertCancelled(string id, DateTimeOffset ts, string reason);
    void AlertFeedback(string id, bool correct);
}

public class NullEventLog : IEventLog
{
    public void Env(EnvMsg m) { }
    public void Door(DoorMsg m) { }
    public void Command(DeviceSetMsg m) { }
    public void AiEvent(DateTimeOffset ts, string kind, string json) { }
    public void Occupancy(DateTimeOffset ts, string state) { }
    public void AlertRaised(string id, DateTimeOffset ts) { }
    public void AlertCancelled(string id, DateTimeOffset ts, string reason) { }
    public void AlertFeedback(string id, bool correct) { }
}

/// /// <summary>Queues writes and runs them on a background loop so MQTT handling never waits on the SQLite file.
/// shortcut: queue is bounded and drops newest on overflow, upgrade when logs must be lossless.</summary>
public class SqliteEventLog(string connectionString, ILogger<SqliteEventLog> logger) : BackgroundService, IEventLog
{
    readonly Channel<(string Sql, SqliteParameter[] P)> _q = Channel.CreateBounded<(string, SqliteParameter[])>(10_000);
    SqliteConnection? _db;
    long _dropped;
    /// <summary>Records lost because the queue was full or the database could not be written (shown on /health).</summary>
    public long Dropped => Interlocked.Read(ref _dropped);

    static SqliteParameter P(string n, object v) => new(n, v);
    // ISO-8601 UTC with fixed width ("O"), so text comparison and max() follow time order
    static SqliteParameter Ts(DateTimeOffset v) => P("ts", v.UtcDateTime.ToString("O"));
    static SqliteParameter S(string n, string v) => P(n, v);
    static SqliteParameter D(string n, double v) => P(n, v);
    static SqliteParameter B(string n, bool v) => P(n, v ? 1 : 0);

    void Enqueue(string sql, params SqliteParameter[] p)
    {
        if (!_q.Writer.TryWrite((sql, p))) Drop("DB log queue full, dropping a record");
    }

    void Drop(string why)
    {
        // warn on the 1st drop and every 100th, so a long outage does not flood the log
        if ((Interlocked.Increment(ref _dropped) - 1) % 100 == 0) logger.LogWarning("{Why} (total dropped {N})", why, Dropped);
    }

    public void Env(EnvMsg m) => Enqueue("INSERT INTO sensor_reading(ts,node,temp_c,humidity,lux) VALUES(@ts,@n,@t,@h,@l)",
        Ts(m.Ts), S("n", m.Node), D("t", m.TempC), D("h", m.Humidity), P("l", (object?)m.Lux ?? DBNull.Value));
    public void Door(DoorMsg m) => Enqueue("INSERT INTO door_event(ts,node,open) VALUES(@ts,@n,@o)", Ts(m.Ts), S("n", m.Node), B("o", m.Door.Open));
    public void Command(DeviceSetMsg m) => Enqueue("INSERT INTO device_command_log(ts,device,\"on\",source) VALUES(@ts,@d,@o,@s)",
        Ts(m.Ts), S("d", m.Device), B("o", m.On), S("s", m.Source));
    public void AiEvent(DateTimeOffset ts, string kind, string json) => Enqueue("INSERT INTO ai_event(ts,kind,payload) VALUES(@ts,@k,@p)",
        Ts(ts), S("k", kind), S("p", json));
    public void Occupancy(DateTimeOffset ts, string state) => Enqueue("INSERT INTO occupancy_log(ts,state) VALUES(@ts,@s)", Ts(ts), S("s", state));

    // Alert ids carry a per-start prefix (AlertOptions.IdPrefix), so they stay unique across Hub restarts.
    const string Latest = " WHERE id=@i AND raised_at=(SELECT max(raised_at) FROM alert_log WHERE id=@i)";
    public void AlertRaised(string id, DateTimeOffset ts) => Enqueue("INSERT INTO alert_log(id,raised_at) VALUES(@i,@ts)", S("i", id), Ts(ts));
    public void AlertCancelled(string id, DateTimeOffset ts, string reason) =>
        Enqueue("UPDATE alert_log SET cancelled_at=@ts, reason=@r" + Latest, S("i", id), Ts(ts), S("r", reason));
    public void AlertFeedback(string id, bool correct) =>
        Enqueue("UPDATE alert_log SET feedback=@f" + Latest, S("i", id), S("f", correct ? "correct" : "wrong"));

    async Task<SqliteConnection?> OpenAsync(CancellationToken ct)
    {
        SqliteConnection? c = null;
        try
        {
            var file = new SqliteConnectionStringBuilder(connectionString).DataSource;
            if (Path.GetDirectoryName(Path.GetFullPath(file)) is { } dir) Directory.CreateDirectory(dir);
            c = new SqliteConnection(connectionString);
            await c.OpenAsync(ct);
            foreach (var f in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "sql"), "*.sql").Order())
            {
                await using var cmd = c.CreateCommand();
                cmd.CommandText = await File.ReadAllTextAsync(f, ct);
                await cmd.ExecuteNonQueryAsync(ct);
            }
            await AllowNullLux(c, ct);
            logger.LogInformation("SQLite ready ({File}), logging enabled", Path.GetFullPath(file));
            return c;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning("SQLite unavailable: {Error}", ex.Message);
            c?.Dispose();
            return null;
        }
    }

    /// <summary>DB tạo trước khi lux được phép rỗng (BH1750 hỏng) có cột lux NOT NULL: dựng lại bảng một lần, giữ dữ liệu.</summary>
    static async Task AllowNullLux(SqliteConnection c, CancellationToken ct)
    {
        await using var chk = c.CreateCommand();
        chk.CommandText = "SELECT \"notnull\" FROM pragma_table_info('sensor_reading') WHERE name='lux'";
        if (Convert.ToInt64(await chk.ExecuteScalarAsync(ct)) != 1) return;
        await using var cmd = c.CreateCommand();
        cmd.CommandText = """
            BEGIN;
            CREATE TABLE sensor_reading_new (
              id INTEGER PRIMARY KEY, ts TEXT NOT NULL, node TEXT NOT NULL,
              temp_c REAL NOT NULL, humidity REAL NOT NULL, lux REAL);
            INSERT INTO sensor_reading_new SELECT id, ts, node, temp_c, humidity, lux FROM sensor_reading;
            DROP TABLE sensor_reading;
            ALTER TABLE sensor_reading_new RENAME TO sensor_reading;
            CREATE INDEX sensor_reading_ts ON sensor_reading (ts);
            COMMIT;
            """;
        await cmd.ExecuteNonQueryAsync(ct);
    }

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        _db = await OpenAsync(ct);
        try
        {
            await foreach (var (sql, p) in _q.Reader.ReadAllAsync(ct))
            {
                if (_db is null && (_db = await OpenAsync(ct)) is null) { Drop("SQLite unavailable, record dropped"); continue; } // retried per record
                try
                {
                    await using var c = _db.CreateCommand();
                    c.CommandText = sql;
                    c.Parameters.AddRange(p);
                    await c.ExecuteNonQueryAsync(ct);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _db.Dispose();
                    _db = null;
                    Drop("DB write failed: " + ex.Message);
                }
            }
        }
        finally { _db?.Dispose(); }
    }
}
