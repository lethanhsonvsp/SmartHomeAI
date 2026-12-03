-- Idempotent. One row per alert episode; reminders do not add rows. feedback: none|correct|wrong.
CREATE TABLE IF NOT EXISTS alert_log (
  pk INTEGER PRIMARY KEY, id TEXT NOT NULL, raised_at TEXT NOT NULL,
  cancelled_at TEXT, reason TEXT, feedback TEXT NOT NULL DEFAULT 'none');
CREATE INDEX IF NOT EXISTS alert_log_raised ON alert_log (raised_at);
