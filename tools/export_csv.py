"""Xuat cac bang SQLite cua Hub ra CSV theo khoang thoi gian (NV09).

Duong dan file lay tu --db hoac bien moi truong SMARTHOME_DB (mac dinh data/smarthome.db).
Dung: python export_csv.py --from 2026-11-01 --to 2026-11-15 --out data/real
"""
import argparse, csv, os, sqlite3

# bang -> (cot thoi gian, cot xuat); khop infra/sql/*.sql, bo cot id/pk
TABLES = {
    "sensor_reading": ("ts", ["ts", "node", "temp_c", "humidity", "lux"]),
    "ai_event": ("ts", ["ts", "kind", "payload"]),
    "door_event": ("ts", ["ts", "node", "open"]),
    "device_command_log": ("ts", ["ts", "device", '"on"', "source"]),
    "occupancy_log": ("ts", ["ts", "state"]),
    "alert_log": ("raised_at", ["id", "raised_at", "cancelled_at", "reason", "feedback"]),
}

def fmt(v):
    # Hub ghi ts dang ISO-8601 UTC 7 chu so le giay ("...T10:00:00.1234567Z"); rut ve giay
    if isinstance(v, str) and len(v) > 20 and v[10:11] == "T" and v.endswith("Z"):
        return v[:19] + "Z"
    return "" if v is None else str(v)

def main(argv=None):
    p = argparse.ArgumentParser()
    p.add_argument("--from", dest="start", required=True, help="YYYY-MM-DD (UTC, gom)")
    p.add_argument("--to", dest="end", required=True, help="YYYY-MM-DD (UTC, khong gom)")
    p.add_argument("--out", required=True)
    p.add_argument("--db", default=os.environ.get("SMARTHOME_DB", "data/smarthome.db"))
    a = p.parse_args(argv)
    if not os.path.exists(a.db):
        raise SystemExit(f"Khong thay file CSDL {a.db}")
    os.makedirs(a.out, exist_ok=True)
    with sqlite3.connect(f"file:{a.db}?mode=ro", uri=True) as conn:
        for table, (tcol, cols) in TABLES.items():
            q = f"SELECT {','.join(cols)} FROM {table} WHERE {tcol} >= ? AND {tcol} < ? ORDER BY {tcol}"
            rows = conn.execute(q, (a.start, a.end)).fetchall()
            with open(os.path.join(a.out, table + ".csv"), "w", newline="", encoding="utf-8") as f:
                w = csv.writer(f)
                w.writerow([c.strip('"') for c in cols])
                w.writerows([fmt(v) for v in r] for r in rows)
            print(table, len(rows), "dong")

if __name__ == "__main__":
    main()
