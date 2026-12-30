# Smart Home AI

Nhà thông minh tự chủ: nhận diện hành động, theo dõi hiện diện, học thói quen, tự điều khiển đèn/quạt, báo rò ga (MQ-2), cảnh báo quên tắt khi đi vắng. Chi tiết: `docs/nhiem-vu.md`.

## Cấu trúc
- `src/SmartHomeAI.Core` — miền (Occupancy, Automation, Alert, Habit). Logic và test đã có; Habit chưa nối vào Hub.
- `src/SmartHomeAI.Hub` — ASP.NET Core API, MQTT, thiết bị.
- `src/SmartHomeAI.Dashboard` — Blazor (server + client, Auto).
- `ai/` — Python: camera RTSP, tracking, hành động.
- `firmware/esp32` — firmware ESP32-S3: SHT30, MC-38, buzzer, MQ-2 (khí ga), relay 4 kênh (quạt hút, quạt phòng khách, quạt bật tay, quạt theo chuyển động SR505), relay đơn khóa cửa.
- `sim/` — mô phỏng ESP32-S3 (kể cả relay), P100, camera (chưa có phần cứng).
- `matlab/` — phân tích thực nghiệm.
- `infra/` — Mosquitto, unit systemd. `docker-compose.yml` chạy Mosquitto, Hub và Dashboard; nhật ký lưu SQLite (`data/smarthome.db`).

## Chạy trên Windows (không cần Docker)
Nháy đúp `run.bat` ở thư mục gốc. Lần đầu nó tạo môi trường Python, tải mô hình YOLOv8m, dựng mã (mất vài phút; thiếu .NET 10, Python hay Mosquitto thì cài bằng `winget`), các lần sau chỉ kiểm tra rồi mở http://localhost:5037. Đóng cửa sổ đó là tắt ứng dụng.

ESP32-S3 thật cần nối được vào Mosquitto qua mạng LAN. Nếu Mosquitto chạy dạng dịch vụ Windows, mặc định nó chỉ nhận kết nối từ chính máy đó: thêm `listener 1883` và `allow_anonymous true` vào `C:\Program Files\mosquitto\mosquitto.conf`, khởi động lại dịch vụ và mở cổng 1883 ở Windows Firewall (chỉ làm trong mạng nhà tin cậy). Cắm ESP32-S3 bằng cáp USB (cổng "USB" hay "COM" của bo đều được) thì không cần bước này, cũng không cần Wi-Fi: dữ liệu, lệnh và giờ đều đi qua cáp. Muốn nạp firmware thì đóng `run.bat` trước vì ứng dụng đang giữ cổng COM.

## Chạy nhanh trên Linux (Debian/Ubuntu)
    ./run.sh      # cài .NET 10, Python venv, Docker, mô hình pose, dựng mã, bật Mosquitto
    dotnet run --project src/SmartHomeAI.Dashboard/SmartHomeAI.Dashboard   # mở http://localhost:5037

## Chạy
    docker compose up -d
    dotnet build
    dotnet test
    dotnet run --project src/SmartHomeAI.Hub

## Chạy bằng Docker (máy chỉ cần Docker)

```bash
echo 'AI_SOURCE=rtsp://user:pass@IP:554/stream2' > .env   # nguồn camera; có thể bỏ qua và nhập ở trang Cài đặt
docker compose up -d --build                              # mở http://localhost:5037
```

Ba container: `mosquitto`, `hub` (Hub + cầu nối ổ cắm P100, file SQLite trong volume `hubdata`), `dashboard` (giao diện + AI camera + mô phỏng; mô hình YOLOv8m tải sẵn lúc build). Chạy nền (`restart: unless-stopped`); dừng bằng `docker compose stop`, xóa cả dữ liệu bằng `docker compose down -v`. Thêm mô hình: `AI_MODELS="yolov8m-pose yolov8s-pose"` trong `.env` rồi build lại. Đổi cổng giao diện: `DASHBOARD_PORT`. Container `hub` đặt `TZ: Asia/Ho_Chi_Minh` để chế độ đêm (mặc định 22h–6h) tính theo giờ Việt Nam. Hub trong container ở chế độ Development (Mosquitto dev cho kết nối ẩn danh); production cần khóa API và tài khoản MQTT.

Phát triển trên máy vẫn như cũ (`./run.sh`, `dotnet run` Dashboard); khi đó dừng container trùng cổng: `docker compose stop dashboard hub`.
