# Hợp đồng MQTT

## Quyết định ranh giới (phương án A)
Python AI chỉ **quan sát**, gửi sự kiện qua MQTT. Hub (C#) giữ trạng thái Occupancy, ghép với cảm biến cửa MC-38, quyết định tự động và cảnh báo. Lý do: trạng thái ở một chỗ, test thuần C#, sim thay camera bằng cách publish sự kiện giả.

## Quy ước
- Payload JSON UTF-8. Thời gian `ts` là ISO 8601 UTC, ví dụ `2026-11-14T12:00:00Z`.
- QoS 1 cho mọi topic. `status` và `state` thiết bị: retained.
- Mỗi nguồn gửi `status` retained `online`, đặt LWT `offline` cùng topic.
- Hub coi nguồn `offline` hoặc quá hạn là mất dữ liệu: AI mất thì Occupancy về `UNKNOWN` (SC10).
- Schema JSON ở `docs/schemas/`.

## Topic
| Topic | Chiều | Tần suất | Schema |
|---|---|---|---|
| `home/sensor/{node}/env` | ESP32-S3 → Hub | 10 s (theo `env_sec` của `home/sensor/config`) | `sensor-env.json` |
| `home/sensor/{node}/gas` | ESP32-S3 → Hub | 2 s (sau 60 s sấy nóng MQ-2) | `sensor-gas.json` |
| `home/sensor/{node}/door` | ESP32-S3 → Hub | khi đổi, retained | `sensor-door.json` |
| `home/sensor/{node}/status` | ESP32-S3 → Hub | retained + LWT | `status.json` |
| `home/sensor/{node}/buzzer/set` | Hub → ESP32-S3 | khi cần | `buzzer-set.json` |
| `home/sensor/config` | Hub → mọi ESP32-S3 | khi lưu ở trang Cài đặt và khi Hub nối MQTT, retained | `sensor-config.json` |
| `home/device/{id}/set` | Hub → adapter P100 | khi cần | `device-set.json` |
| `home/device/{id}/state` | adapter → Hub | khi đổi, retained | `device-state.json` |
| `home/device/status` | adapter → Hub | retained + LWT | `status.json` |
| `home/ai/livingroom/state` | AI → Hub | 1–2 Hz | `ai-state.json` |
| `home/ai/livingroom/transition` | AI → Hub | khi có | `ai-transition.json` |
| `home/ai/status` | AI → Hub | retained + LWT | `status.json` |
| `home/alert/{id}` | Hub → mọi nơi | khi cảnh báo, không retained | chưa có schema |
| `home/alert/{id}/cancel` | Hub → mọi nơi | khi hủy | chưa có schema |

`{node}`: `esp1`, `esp2`. `{id}`: `light` (đèn, ổ P100), `fan`, `relay1`, `relay3`, `relay4`, `lock` (relay trên esp1, xem dưới).
Relay 4 kênh trên esp1 dùng chung `home/device/{id}/set|state` (ESP32-S3 nhận lệnh và báo state, không qua adapter P100): kênh 1 `relay1` quạt hút (bật tay bất kỳ lúc nào, tự bật khi rò ga), kênh 2 `fan` quạt phòng khách, (chạy tự động như đèn, bật tay cần chế độ Manual), kênh 3 `relay3` quạt bật tay, kênh 4 `relay4` quạt: ESP32-S3 tự bật khi SR505 thấy chuyển động và tắt sau 60 s không còn chuyển động; bật tay thì chạy tới khi tắt tay, tắt tay thì SR505 không bật lại trong 30 phút.
Relay đơn `lock` (khóa cửa): `on:true` là mở khóa, ESP32-S3 tự ngắt sau 3 s và báo `on:false`. Chỉ mở bằng tay, SR505 không mở khóa.

Luật tự động (sửa ở tab Tự động hóa):
- Đèn (`light`, P100): có người và tối thì bật; đủ sáng lâu thì tắt. Chế độ đêm (mặc định 22h–6h, giờ của máy chạy Hub): không tự bật; có người ở vùng ghế (`sofa`) thì tắt.
- Quạt phòng khách (`fan`): có người ở vùng ghế liên tục 30 s thì bật; vùng ghế trống 2 phút thì tắt; mất camera thì giữ nguyên. Không xét tư thế, nhiệt độ.
`env`: SHT30 (nhiệt độ, độ ẩm). Không có cảm biến ánh sáng nên tin `env` không có `lux`; Hub điền `lux` ước lượng từ camera trong tin `state` gần nhất, nếu tin đó mới trong 30 giây. `door`: MC-38. `gas`: MQ-2, `raw` là số ADC thô 0..4095 (chưa quy ra ppm). Chưa gán ESP nào mang cảm biến nào; chốt khi có phần cứng.

## Cảnh báo (Hub phát)
`{id}` dạng `alert-{yyMMddHHmmss}-N`: tiền tố là giờ Hub khởi động, nên mã không trùng sau khi khởi động lại.
- `home/alert/{id}`: `{"ts","id","level":"first"|"reminder","devices_on":["light","fan"]}`. Mỗi lần phát, Hub cũng gửi `home/sensor/esp1/buzzer/set` với `on:true`.
- `home/alert/{id}/cancel`: `{"ts","id","reason":"person_returned"|"devices_off"|"data_lost"}`. Hub gửi buzzer `on:false`.
- Tự tắt thiết bị (mặc định tắt, bật ở tab Tự động hóa của trang Cài đặt hoặc cấu hình `Alerts`): lệnh `home/device/{id}/set` với `source:"alert"`, `on:false`.
- Rò ga: `raw` ≥ `gas_alarm` (mặc định 1800, sửa ở tab Cảm biến) thì Hub bật còi và gửi `home/device/relay1/set` `on:true`, `source:"alert"`; hết khi `raw` < 80% ngưỡng, Hub tắt còi và relay1. ESP32-S3 tự bật còi và relay1 khi vượt ngưỡng kể cả lúc mất Hub. Còi tắt chỉ khi không còn cả rò ga lẫn cảnh báo rời phòng.
- API: `GET /api/alerts`, `POST /api/alerts/{id}/feedback {"correct":bool}` (404 nếu id lạ).

## Giá trị cho phép
- `zone`: `livingroom`, `sofa`, `door`, `other_exit`.
- `posture`: `standing`, `sitting`, `lying`, `moving`, `unknown`.
- `direction`: `in`, `out`, `unknown`.
- `source` của lệnh thiết bị: `auto`, `manual`, `alert`. Lệnh `manual` ưu tiên hơn `auto` (SC09).

## Ví dụ
`home/ai/livingroom/state`
```json
{"ts":"2026-11-14T12:00:00Z","seq":4812,"camera_ok":true,"lux":96,
 "persons":[{"track_id":3,"zone":"sofa","posture":"lying","conf":0.82}]}
```
`lux` (tùy chọn): độ sáng ước lượng từ khung hình, không phải lux đo thật. Bằng độ sáng trung bình của ảnh (0 đến 255) nhân 2; hình đen trắng (camera đã bật hồng ngoại vì cảm biến của nó thấy tối) thì bằng 0. Camera tự chỉnh phơi sáng nên phải chỉnh ngưỡng "phòng tối" ở trang Cài đặt theo camera thật.
`home/ai/livingroom/transition`
```json
{"ts":"2026-11-14T12:00:05Z","track_id":3,"from_zone":"livingroom","to_zone":"door","direction":"out","conf":0.74}
```
`home/sensor/esp1/env`
```json
{"ts":"2026-11-14T12:00:00Z","temp_c":31.4,"humidity":62.0}
```
`home/sensor/esp1/door`
```json
{"ts":"2026-11-14T12:00:05Z","open":true}
```
`home/device/fan/set`
```json
{"ts":"2026-11-14T12:00:01Z","on":true,"source":"auto"}
```
`home/device/fan/state`
```json
{"ts":"2026-11-14T12:00:02Z","on":true}
```
`home/ai/status` (và các `status`)
```json
{"ts":"2026-11-14T12:00:00Z","online":true}
```

## Chưa chốt
- Cảm biến nào gắn ESP nào.
- Xác thực MQTT: `mosquitto.conf` (`allow_anonymous true`) chỉ dùng dev; Production dùng `mosquitto.secure.conf` và Hub bắt buộc `Mqtt__User`, `Mqtt__Password`.
- Hệ tọa độ vùng camera, thuộc NV01.
