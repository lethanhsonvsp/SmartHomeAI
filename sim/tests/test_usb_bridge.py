import pytest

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
