"""Cầu USB: khi ESP32-S3 mất MQTT (Wi-Fi hỏng), firmware gửi tin qua cổng USB dạng "@r topic json" (r: retained)
hoặc "@n topic json"; cầu này đưa lên Mosquitto trên máy nên Hub vẫn nhận như thường. Chiều xuống: lệnh relay, còi,
cấu hình trên broker được ghi xuống USB dạng "@topic json"; firmware chỉ dùng khi đang mất MQTT.
Mỗi 5 giây gửi "@time <giây Unix>": báo cầu còn sống và cho bo mượn giờ máy tính khi không có Internet (NTP).
Dòng không bắt đầu bằng "@" là log của firmware, in ra như cũ."""
import glob, json, sys, threading, time

import serial
from serial.tools import list_ports

from .common import connect, validate

# Windows: chỉ nhận cổng COM của Espressif, CP210x, CH34x, FTDI (bỏ qua COM1 của mainboard)
ESP_VIDS = (0x303A, 0x10C4, 0x1A86, 0x0403)
DOWN = ("home/device/+/set", "home/sensor/+/buzzer/set", "home/sensor/config")


def parse(line: str):
    """'@r topic {...}' -> (topic, payload dict, retain); None nếu không phải tin."""
    if not line.startswith("@") or len(line) < 4 or line[1] not in "rn" or line[2] != " ":
        return None
    topic, _, body = line[3:].partition(" ")
    payload = json.loads(body)
    validate(topic, payload)
    return topic, payload, line[1] == "r"


def heartbeat() -> bytes:
    return f"@time {int(time.time())}\n".encode()


def find_port():
    """Cổng ESP32-S3 đầu tiên tìm thấy, None nếu chưa cắm."""
    if sys.platform == "win32":
        found = [p for p in list_ports.comports() if p.vid in ESP_VIDS]
        return min(found, key=lambda p: (ESP_VIDS.index(p.vid), p.device)).device if found else None
    return next(iter(sorted(glob.glob("/dev/ttyACM*") + glob.glob("/dev/ttyUSB*"))), None)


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
                        ser.write(heartbeat())
                    except serial.SerialException:
                        pass
            time.sleep(5)

    threading.Thread(target=ping, daemon=True).start()
    for t in DOWN:
        c.subscribe(t, qos=1)
    while True:
        path = dev or find_port()
        if path is None:
            time.sleep(2)
            continue
        try:
            s = serial.Serial(path, 115200, timeout=1, write_timeout=1)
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
