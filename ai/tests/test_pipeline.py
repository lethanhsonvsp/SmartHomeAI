import time
import json
from pathlib import Path

import pytest

from smarthome_ai import posture, transitions
from smarthome_ai.detector import Detection, FakeDetector
from smarthome_ai.pipeline import run
from smarthome_ai.publisher import Publisher, check
from smarthome_ai.source import FakeSource
from smarthome_ai.tracker import Tracker
from smarthome_ai.zones import Zones

CFG = Path(__file__).resolve().parents[1] / "config"
ZONES = Zones.load(CFG / "zones.example.json")


class FakeMqtt:
    def __init__(self):
        self.sent = []

    def publish(self, topic, payload, qos=0, retain=False):
        self.sent.append((topic, json.loads(payload), retain))


def test_zones():
    assert ZONES.zone_of((0.05, 0.5)) == "door"
    assert ZONES.zone_of((0.95, 0.5)) == "other_exit"
    assert ZONES.zone_of((0.5, 0.6)) == "sofa"
    assert ZONES.zone_of((0.5, 0.1)) == "livingroom"
    with pytest.raises(ValueError):
        Zones({"kitchen": []})


def test_tracker_keeps_id_and_new_id():
    tr = Tracker()
    a = tr.update([Detection((0.1, 0.1, 0.2, 0.5), .9)], 0)[0].id
    b = tr.update([Detection((0.12, 0.1, 0.22, 0.5), .9)], 0.25)[0].id
    assert a == b
    c = tr.update([Detection((0.12, 0.1, 0.22, 0.5), .9), Detection((0.7, 0.1, 0.8, 0.5), .9)], 0.5)
    assert len({x.id for x in c}) == 2 and a in {x.id for x in c}


def test_posture_box_and_moving():
    ar = 1  # khung vuông cho dễ tính
    assert posture.classify((0.4, 0.1, 0.5, 0.9), 0, ar) == "standing"
    assert posture.classify((0.3, 0.5, 0.7, 0.8), 0, ar) == "lying"
    assert posture.classify((0.4, 0.4, 0.7, 0.8), 0, ar) == "sitting"
    assert posture.classify((0.4, 0.1, 0.5, 0.9), 2.0, ar) == "moving"
    assert posture.smooth([], "sitting", min_frames=1) == "sitting"


def test_posture_keypoints_lying():
    kp = [(0.5, 0.5, 0.9)] * 17
    kp[5], kp[6] = (0.3, 0.5, .9), (0.3, 0.52, .9)
    kp[11], kp[12] = (0.6, 0.5, .9), (0.6, 0.52, .9)
    assert posture.classify((0.4, 0.1, 0.5, 0.9), 0, 1, kp) == "lying"


def test_direction():
    assert transitions.direction("livingroom", "door") == "out"
    assert transitions.direction("sofa", "other_exit") == "out"
    assert transitions.direction("door", "livingroom") == "in"
    assert transitions.direction("livingroom", "sofa") == "unknown"


def test_schema_rejects_bad_payload():
    with pytest.raises(ValueError):
        check("state", {"ts": "x", "seq": 1, "camera_ok": True, "persons": [{"track_id": 1, "zone": "kitchen", "posture": "lying", "conf": .5}]})


def test_fake_pipeline_end_to_end():
    script = json.loads((CFG / "fake-script.example.json").read_text())
    mq = FakeMqtt()
    pub = Publisher(client=mq)
    run(FakeSource(len(script), 4), FakeDetector(script), ZONES, pub, state_hz=2)
    topics = [t for t, _, _ in mq.sent]
    assert mq.sent[0] == ("home/ai/status", mq.sent[0][1], True) and mq.sent[0][1]["online"] is True
    assert topics.count("home/ai/livingroom/state") >= 4
    trans = [p for t, p, _ in mq.sent if t.endswith("transition")]
    assert [(x["from_zone"], x["to_zone"], x["direction"]) for x in trans] == [("livingroom", "door", "out")]
    # run() đã kiểm schema từng payload qua Publisher.send; sai sẽ ném ValueError


BIG = (0.35, 0.43, 0.65, 0.97)  # tâm (0.5, 0.70) trong sofa, chân (0.5, 0.97) ngoài sofa


def test_zone_for_posture():
    assert ZONES.zone_for(BIG, "lying") == "sofa"
    assert ZONES.zone_for(BIG, "sitting") == "sofa"
    assert ZONES.zone_for(BIG, "standing") == "livingroom"
    assert ZONES.zone_for(BIG, "moving") == "livingroom"


def test_posture_change_no_transition():
    class T:
        zone = pending_zone = None
        pending_n = 0
    t = T()
    z = lambda p: ZONES.zone_for(BIG, p)
    assert transitions.step(t, z("standing")) is None
    out = [transitions.step(t, z("lying")) for _ in range(3)]
    assert t.zone == "sofa" and out[-1] == ("livingroom", "sofa")
    assert transitions.direction("livingroom", "sofa") == "unknown"


def test_smooth_window_warmup_tie():
    h = []
    assert [posture.smooth(h, "standing") for _ in range(4)] == ["unknown"] * 3 + ["standing"]
    h = []
    for x in ("sitting", "sitting", "lying", "lying"):
        out = posture.smooth(h, x, prev="sitting")
    assert out == "sitting"  # hòa 2-2 giữ prev
    assert posture.smooth(["a", "a", "b"], "b") == "unknown"  # hòa, chưa có prev
    h = []
    for _ in range(10):
        posture.smooth(h, "standing", n=8)
    assert len(h) == 8


def _run_script(script, **kw):
    mq = FakeMqtt()
    run(FakeSource(len(script), 4), FakeDetector(script), ZONES, Publisher(client=mq), state_hz=4, **kw)
    return [p["persons"] for t, p, _ in mq.sent if t.endswith("/state") and p.get("camera_ok")]


def test_track_kept_through_gaps_then_expires():
    d = [{"box": [0.4, 0.1, 0.5, 0.5], "conf": .9}]
    script = [d] * 5 + [[], []] + [d] + [[]] * 10
    ps = _run_script(script)
    assert all(ps[i] for i in range(0, 9))  # khung hụt xen kẽ vẫn có người
    assert len({x["track_id"] for p in ps[:9] for x in p}) == 1
    assert ps[-1] == []  # mất > max_missed thì biến mất


def test_zone_stable_default_is_6():
    import inspect
    assert inspect.signature(run).parameters["stable_frames"].default == 6


def test_sofa_lying_maps_sitting_in_sofa():
    d = [{"box": [0.44, 0.45, 0.56, 0.8], "conf": .9}]  # hộp dáng ngồi, tâm trong sofa
    last = lambda **kw: _run_script([d] * 8, **kw)[-1][0]["posture"]
    assert last() == "sitting"
    assert last(sofa_lying=True) == "lying"
    d = [{"box": [0.47, 0.45, 0.53, 0.8], "conf": .9}]  # hộp dáng đứng, tâm trong sofa, chân ngoài
    assert last() == "standing"
    assert last(sofa_lying=True) == "lying"


def test_capture_posture_samples_then_use_them(tmp_path):
    # Ghi 15 khung "lying" + 5 mẫu sitting có sẵn: sau đó cùng khớp xương ấy ra lying dù hộp đứng (quy tắc sẽ nói khác)
    from smarthome_ai.stream import StreamServer
    kp = [[.2 + i * .03, .3 + i * .02, .9] for i in range(17)]
    d = [{"box": [0.4, 0.1, 0.5, 0.9], "conf": .9, "keypoints": kp}]
    srv = StreamServer(0, host="127.0.0.1", zones_path=tmp_path / "zones.json")
    try:
        for _ in range(posture.MIN_SAMPLES):
            srv.samples.add("sitting", [0.0] * 34)
        srv.capture = {"label": "lying", "start": time.time(), "left": 15}
        ps = _run_script([d] * 30, viewer=srv)
        assert srv.capture is None and srv.samples.counts()["lying"] == 15  # không đặt gap: lấy mọi khung and (tmp_path / "posture-samples.json").exists()
        assert ps[-1][0]["posture"] == "lying"
    finally:
        srv.close()


def test_frame_lux():
    import numpy as np
    from smarthome_ai.pipeline import frame_lux
    ir = np.full((64, 64, 3), 180, np.uint8)  # hồng ngoại: sáng nhưng đen trắng
    assert frame_lux(ir) == 0
    dark, bright = np.zeros((64, 64, 3), np.uint8), np.zeros((64, 64, 3), np.uint8)
    dark[..., 2] = 30
    bright[:] = (200, 255, 255)  # nắng ấm: màu, sáng
    assert frame_lux(dark) < 50 < 400 <= frame_lux(bright)
    check("state", {"ts": "2026-11-14T12:00:00Z", "seq": 1, "camera_ok": True, "persons": [], "lux": frame_lux(dark)})
