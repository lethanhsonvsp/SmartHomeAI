import pytest

from sim import usb_bridge
from sim.usb_bridge import parse


def test_parse_message_lines_and_logs():
    t, p, r = parse('@r home/sensor/esp1/status {"ts":"2026-12-09T10:00:00Z","online":true,"link":"usb"}')
    assert (t, p["link"], r) == ("home/sensor/esp1/status", "usb", True)
    t, p, r = parse('@n home/sensor/esp1/env {"ts":"2026-12-09T10:00:00Z","temp_c":29.5,"humidity":80}')
    assert t.endswith("/env") and not r and "lux" not in p
    assert parse("SHT30 không trả lời") is None
    assert parse("@") is None


def test_parse_rejects_bad_payload():
    with pytest.raises(ValueError):
        parse('@n home/sensor/esp1/env {"ts":"x"')  # JSON hỏng
    with pytest.raises(ValueError):
        parse('@n home/sensor/esp1/env {"ts":"2026-12-09T10:00:00Z","temp_c":"nóng","humidity":80}')


def test_heartbeat_mang_gio_may_tinh(monkeypatch):
    monkeypatch.setattr(usb_bridge.time, "time", lambda: 1800000000.7)
    assert usb_bridge.heartbeat() == b"@time 1800000000\n"


def test_windows_chon_cong_esp_bo_qua_com1(monkeypatch):
    from types import SimpleNamespace as P
    monkeypatch.setattr(usb_bridge.sys, "platform", "win32")
    ports = [P(device="COM1", vid=None), P(device="COM3", vid=0x1A86), P(device="COM7", vid=0x303A)]
    monkeypatch.setattr(usb_bridge.list_ports, "comports", lambda: ports)
    assert usb_bridge.find_port() == "COM7"
    ports[:] = ports[:1]
    assert usb_bridge.find_port() is None
