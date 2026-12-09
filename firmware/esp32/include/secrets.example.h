// Chép thành secrets.h (không commit) rồi điền.
#pragma once
// Wi-Fi không đặt ở đây: lần đầu bo phát Wi-Fi "smarthome-esp1", vào đó để chọn Wi-Fi (xem main.cpp).
#define MQTT_HOST "192.168.1.10"  // IP mặc định của máy chạy Mosquitto; đổi được trên trang cấu hình Wi-Fi
#define MQTT_PORT 1883            // 1884 nếu dùng mosquitto-secure
#define MQTT_USER ""              // để trống với broker dev (anonymous)
#define MQTT_PASS ""
