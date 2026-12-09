-- Idempotent; Hub runs every infra/sql/*.sql at startup (SQLite).
-- ts: ISO-8601 UTC text (e.g. 2026-12-03T10:00:00.0000000Z), sorts in time order. Booleans: 0/1.
PRAGMA journal_mode=WAL;
CREATE TABLE IF NOT EXISTS sensor_reading (
  id INTEGER PRIMARY KEY, ts TEXT NOT NULL, node TEXT NOT NULL,
  temp_c REAL NOT NULL, humidity REAL NOT NULL, lux REAL);  -- lux NULL khi BH1750 hỏng/chưa lắp
CREATE INDEX IF NOT EXISTS sensor_reading_ts ON sensor_reading (ts);
CREATE TABLE IF NOT EXISTS ai_event (
  id INTEGER PRIMARY KEY, ts TEXT NOT NULL, kind TEXT NOT NULL, payload TEXT NOT NULL);
CREATE INDEX IF NOT EXISTS ai_event_ts ON ai_event (ts);
CREATE TABLE IF NOT EXISTS door_event (
  id INTEGER PRIMARY KEY, ts TEXT NOT NULL, node TEXT NOT NULL, open INTEGER NOT NULL);
CREATE INDEX IF NOT EXISTS door_event_ts ON door_event (ts);
CREATE TABLE IF NOT EXISTS device_command_log (
  id INTEGER PRIMARY KEY, ts TEXT NOT NULL, device TEXT NOT NULL, "on" INTEGER NOT NULL, source TEXT NOT NULL);
CREATE INDEX IF NOT EXISTS device_command_log_ts ON device_command_log (ts);
CREATE TABLE IF NOT EXISTS occupancy_log (
  id INTEGER PRIMARY KEY, ts TEXT NOT NULL, state TEXT NOT NULL);
CREATE INDEX IF NOT EXISTS occupancy_log_ts ON occupancy_log (ts);
