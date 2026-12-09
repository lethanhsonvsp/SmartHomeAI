"""Cầu USB: khi ESP32-S3 mất MQTT (Wi-Fi hỏng), firmware gửi tin qua cổng USB dạng "@r topic json" (r: retained)
hoặc "@n topic json"; cầu này đưa lên Mosquitto trên máy nên Hub vẫn nhận như thường. Chiều xuống: lệnh relay, còi,
cấu hình trên broker được ghi xuống USB dạng "@topic json"; firmware chỉ dùng khi đang mất MQTT.
Dòng không bắt đầu bằng "@" là log của firmware, in ra như cũ."""
import glob, json, threading, time

import serial

from .common import connect, validate

DOWN = ("home/device/+/set", "home/sensor/+/buzzer/set", "home/sensor/config")


def parse(line: str):
    """'@r topic {...}' -> (topic, payload dict, retain); None nếu không phải tin."""
    if not line.startswith("@") or len(line) < 4 or line[1] not in "rn" or line[2] != " ":
        return None
    topic, _, body = line[3:].partition(" ")
    payload = json.loads(body)
    validate(topic, payload)
    return topic, payload, line[1] == "r"


def run(host="localhost", port=1883, dev=None):
    c = connect("usb-bridge", None, host, port)
    lock = threading.Lock()
    ser = None

    def on_message(_c, _u, m):
        with lock:
            if ser is not None:
                try:
                    ser.write(f"@{m.topic} {m.payload.decode()}\n".encode())
                except serial.SerialException:
                    pass  # vòng đọc sẽ mở lại cổng

    c.on_message = on_message

    def ping():  # firmware coi cầu còn sống nếu 15 giây có tin từ USB
        while True:
            with lock:
                if ser is not None:
                    try:
                        ser.write(b"@ping\n")
                    except serial.SerialException:
                        pass
            time.sleep(5)

    threading.Thread(target=ping, daemon=True).start()
    for t in DOWN:
        c.subscribe(t, qos=1)
    while True:
        path = dev or next(iter(sorted(glob.glob("/dev/ttyACM*") + glob.glob("/dev/ttyUSB*"))), None)
        if path is None:
            time.sleep(2)
            continue
        try:
            s = serial.Serial(path, 115200, timeout=1)
        except serial.SerialException as e:
            print(f"không mở được {path}: {e}", flush=True)
            time.sleep(2)
            continue
        print(f"đã mở {path}", flush=True)
        with lock:
            ser = s
        try:
            while True:
                raw = s.readline()
                if not raw:
                    continue
                line = raw.decode(errors="replace").rstrip()
                try:
                    msg = parse(line)
                except ValueError as e:  # JSON hỏng hoặc sai schema
                    print(f"bỏ qua tin USB sai: {e}", flush=True)
                    continue
                if msg is None:
                    print(line, flush=True)
                    continue
                topic, payload, retain = msg
                c.publish(topic, json.dumps(payload), qos=1, retain=retain)
                print(f"USB -> MQTT {topic}", flush=True)
        except (serial.SerialException, OSError) as e:
            print(f"mất cổng USB: {e}", flush=True)
            with lock:
                ser = None
            s.close()
            time.sleep(2)
