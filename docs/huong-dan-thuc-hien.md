# Hướng dẫn thực hiện đồ án (từ dễ đến khó)

Tài liệu gồm 11 bài. Mỗi bài có ba phần: **Mục tiêu**, **Làm**, **Bạn sẽ thấy**. Làm xong bài trước mới
sang bài sau. Nếu kết quả không giống mục "Bạn sẽ thấy" thì xem mục "Nếu không được" của bài đó, đừng đi tiếp.

Trước khi bắt đầu, đọc [README.md](README.md) để biết năm cái tên: AI, Hub, Dashboard, ESP32-S3, Mô phỏng.

| Bậc | Bài | Cần phần cứng? |
|---|---|---|
| 1. Chạy được | 1, 2, 3 | Không |
| 2. Hiểu các khối | 4, 5 | Không |
| 3. Phần cứng thật | 6, 7, 8 | Có |
| 4. Đọc và sửa mã | 9, 10, 11 | Không |

---

## Bậc 1. Chạy được

### Bài 1. Cài và chạy toàn bộ hệ thống

**Mục tiêu.** Mở được trang Dashboard trên máy mình.

**Làm trên Windows.** Tải mã về rồi nháy đúp `run.bat` ở thư mục gốc, không cần Docker. Lần đầu mất vài phút;
trang Dashboard tự mở khi xong. Đóng cửa sổ `run.bat` là tắt. Các lệnh `docker` trong tài liệu này chỉ dành cho cách dưới đây.

**Làm trên Linux (Ubuntu/Debian).** Máy chỉ cần cài Docker và Git.

```bash
curl -fsSL https://get.docker.com | sh
sudo usermod -aG docker $USER        # xong thì đăng xuất, đăng nhập lại
git clone https://github.com/lethanhsonvsp/SmartHomeAI.git
cd SmartHomeAI
docker compose up -d --build         # lần đầu mất vài phút
```

Mở trình duyệt: http://localhost:5037

**Bạn sẽ thấy.** Trang SmartHomeAI, góc trên phải có chấm xanh "Hub chạy". Camera báo "Camera tắt", các
hàng cảm biến hiện dấu gạch. Như vậy là đúng, vì chưa có nguồn dữ liệu nào.

**Giải thích.** Lệnh `docker compose up` dựng ba "hộp" (container): `mosquitto` (bưu điện MQTT),
`hub` (bộ não, kèm file cơ sở dữ liệu SQLite), `dashboard` (trang web, kèm AI và mô phỏng).
Xem chúng bằng `docker compose ps`.

**Nếu không được.**
- `docker: permission denied`: bạn chưa đăng xuất, đăng nhập lại sau lệnh `usermod`.
- Trang không mở: `docker compose logs -f dashboard` để đọc lỗi. Dashboard chỉ lên sau khi Hub "healthy".
- Cổng 5037 đã có chương trình khác dùng: tạo tệp `.env` có dòng `DASHBOARD_PORT=5038` rồi chạy lại.

### Bài 2. Cho hệ thống "ăn" dữ liệu giả

**Mục tiêu.** Thấy số liệu cảm biến chạy trên Dashboard mà chưa cần phần cứng.

**Làm.** Trên Dashboard bấm **Mô phỏng** (góc trên phải), bật hai công tắc: "Mô phỏng cảm biến (ESP32-S3)" và
"Mô phỏng ổ cắm".

**Bạn sẽ thấy.** Ô "Thiết bị": các hàng Nhiệt độ, Ánh sáng, Cửa chuyển chấm xanh và có số (ví dụ 28 °C, 150 lux).
Trong ngăn Mô phỏng có thanh kéo nhiệt độ, độ sáng, cửa: kéo thử, số trên Dashboard đổi theo sau vài giây.

**Giải thích.** Chương trình mô phỏng đóng vai mạch ESP32-S3: cứ 10 giây nó gửi một tin "nhiệt độ, độ ẩm,
ánh sáng" lên bưu điện MQTT. Hub nhận tin đó y như nhận từ mạch thật. Đây là lý do có thể viết và thử gần hết
phần mềm trước khi mua linh kiện.

### Bài 3. Chạy kịch bản đầu tiên: vào phòng tối, đèn tự bật

**Mục tiêu.** Thấy hệ thống tự ra quyết định.

**Làm.**
1. Ở ô "Thiết bị" chọn chế độ **Auto**.
2. Tắt công tắc AI camera nếu đang bật (kịch bản và camera cùng gửi dữ liệu người nên không chạy chung).
3. Trong ngăn Mô phỏng, phần Kịch bản, chọn **SC01** rồi bấm chạy.

**Bạn sẽ thấy.** Ô "Hiện diện" đổi sang "Có người". Sau vài giây, ô "Nhật ký hoạt động" có dòng
"Đèn đã bật", hàng Ổ cắm đổi sang "Bật".

**Giải thích.** SC01 là kịch bản "vào phòng khách, trời tối". Mô phỏng gửi tin "có một người ở phòng khách"
và "ánh sáng 18 lux". Hub ghép hai tin, áp luật "có người và dưới 50 lux thì bật đèn", rồi gửi lệnh cho ổ cắm.
Thử tiếp SC02 (trời sáng, đèn giữ nguyên) và SC07 (ra ngoài quên tắt, có cảnh báo). Danh sách 15 kịch bản SC
nằm trong [nhiem-vu.md](nhiem-vu.md).

**Nếu không được.** Nhật ký ghi "Đang chờ: ..." kèm lý do. Đọc lý do đó: thường là đang ở Manual, hoặc vừa
bấm tay nên tự động tạm nghỉ. Nếu máy chạy Hub đang trong giờ đêm (mặc định 22h–6h) thì đèn chính không tự bật;
thử ban ngày hoặc đổi giờ đêm ở tab Tự động hóa.

---

## Bậc 2. Hiểu các khối

### Bài 4. Nhìn tận mắt các tin nhắn MQTT

**Mục tiêu.** Hiểu "các khối nói chuyện với nhau" nghĩa là gì.

**Làm.** Giữ mô phỏng cảm biến đang bật, mở cửa sổ lệnh:

```bash
docker compose exec mosquitto mosquitto_sub -t 'home/#' -v
```

**Bạn sẽ thấy.** Mỗi dòng là một tin, gồm địa chỉ (topic) và nội dung (JSON):

```
home/sensor/esp1/env {"ts": "2026-11-21T11:28:44Z", "temp_c": 28.0, "humidity": 60.0, "lux": 150}
home/sensor/esp1/door {"ts": "2026-11-21T11:28:49Z", "open": false}
home/device/light/state {"ts": "...", "on": true}
```

**Giải thích.** `home/sensor/esp1/env` đọc là: nhà / cảm biến / mạch esp1 / môi trường. `home/#` nghĩa là
"mọi tin bắt đầu bằng home". Chạy lại SC01 và quan sát thứ tự tin: tin AI báo có người, rồi Hub gửi
`home/device/light/set` (lệnh bật), rồi ổ cắm trả `home/device/light/state` (đã bật). Bảng đầy đủ ở
[mqtt-topics.md](mqtt-topics.md). Bấm Ctrl+C để thoát.

### Bài 5. Hỏi thẳng Hub

**Mục tiêu.** Biết Dashboard lấy dữ liệu từ đâu.

**Làm.**

```bash
curl http://localhost:5002/api/state
curl http://localhost:5002/api/events
```

**Bạn sẽ thấy.** Lệnh đầu trả một khối JSON có `occupancy` (trạng thái hiện diện), `mode` (auto/manual),
`env`, `door`, `devices`, `online`. Lệnh sau trả danh sách sự kiện, chính là nội dung ô Nhật ký.

**Giải thích.** Dashboard không tự tính gì. Cứ 2 giây nó hỏi Hub hai câu trên rồi vẽ lại. Mọi quyết định
nằm trong Hub. Đây là nguyên tắc quan trọng nhất của thiết kế: **AI chỉ nhìn và báo cáo, Hub quyết định,
Dashboard chỉ hiển thị.** Lý do ở Mục 8.6 của [kien-thuc-nen-tang.md](kien-thuc-nen-tang.md).

Đến đây nên đọc Mục 1 đến 9 của tài liệu kiến thức nền tảng trước khi sang bậc 3.

---

## Bậc 3. Phần cứng thật

Ghép **từng thiết bị một**. Mỗi lần ghép một thiết bị thật thì tắt đúng phần mô phỏng tương ứng.

### Bài 6. Camera Tapo C222

**Mục tiêu.** Dashboard hiện hình camera và nhận ra người.

**Làm.**
1. Trong ứng dụng Tapo: bật RTSP, tạo "tài khoản camera" (khác tài khoản TP-Link). Xem IP camera trong app.
2. Mở http://localhost:5037/setup, tab **Camera & AI**: nhập IP camera, tài khoản camera, mật khẩu, chọn luồng
   (`stream2` nhẹ, AI chạy nhanh hơn), bấm **Lưu camera**. Thông tin lưu ở `ai/config/camera-source.txt`
   (không đưa lên Git vì có mật khẩu).
3. Vẫn ở tab **Camera & AI**: bật công tắc **Camera AI**.
4. Muốn tải thêm mô hình để chọn ở tab Camera & AI: với Docker, đặt trong tệp `.env` ở thư mục gốc
   `AI_MODELS="yolov8m-pose yolo26s-pose rtmo-m"` rồi `docker compose up -d --build dashboard`.
5. Về Dashboard, bấm **Vẽ lại vùng**: kéo vùng `sofa` trùm đúng chỗ ngồi (ghế, sofa), vùng `door` trùm lối ra vào,
   rồi **Lưu**. Có thể nhập số cạnh và bấm "Tạo đa giác" để có sẵn hình rồi kéo đỉnh.

**Bạn sẽ thấy.** Hình camera có khung xanh quanh người, kèm nhãn như `#1 0.89 [livingroom]` (số thứ tự, độ tin cậy, vùng; không hiện tư thế, khung xương ẩn mặc định).
Ô Hiện diện ghi vùng. Trình vẽ vùng dùng được bằng bàn phím: "Chọn đỉnh tiếp", phím mũi tên để dời
đỉnh (giữ Shift để bước lớn), Esc để đóng.

**Nếu không được.**
- Camera không lên hình: kiểm tra IP và tài khoản camera (sửa ở tab Camera & AI), máy tính và camera phải
  cùng mạng Wi-Fi/LAN. Thử `ffplay -rtsp_transport tcp "rtsp://..."`.
- AI báo lỗi: dòng log cuối hiện ngay dưới công tắc.
- Chi tiết các lỗi đã gặp: [nhat-ky-camera-tapo.md](nhat-ky-camera-tapo.md).

### Bài 7. Ổ cắm Tapo P100

**Mục tiêu.** Bấm nút trên Dashboard, ổ cắm thật kêu "tách".

**Làm.**
1. Thêm ổ cắm vào ứng dụng Tapo như bình thường. Xem IP ổ cắm trong app.
2. Trong app Tapo: **Tôi → Tapo Lab → Third-Party Compatibility**, bật lên (firmware mới bắt buộc).
3. Trang Cài đặt, tab **Ổ cắm**: nhập email tài khoản (đúng chữ hoa/thường như trong app), mật khẩu, IP ổ cắm,
   bấm Đăng nhập. Ổ cắm mô phỏng tự tắt (ổ giả và ổ thật dùng chung tên `light`).
4. Về Dashboard, chọn **Manual**, bấm Bật/Tắt ở hàng Ổ cắm.

**Bạn sẽ thấy.** Hàng Ổ cắm có chấm xanh và dòng phụ "Ổ cắm thông minh" (nếu ghi "Ổ cắm mô phỏng" là ổ
thật chưa kết nối); bấm nút thì ổ cắm đóng cắt trong khoảng 1 giây.

**Giải thích.** Hub lưu thông tin đăng nhập trên máy để tự kết nối lại sau khi khởi động lại. Sai mật khẩu
thì Hub không thử lại (tránh bị hãng khóa tài khoản); ổ cắm chưa lên mạng thì Hub thử lại mỗi 60 giây.

**Nếu không được.** "Hết thời gian chờ": sai IP hoặc khác mạng. "Ổ cắm từ chối đăng nhập": chưa bật
Third-Party Compatibility hoặc sai tài khoản. "Email hoặc mật khẩu không khớp": thường do gõ email có chữ hoa.
Bảng lỗi đầy đủ và lệnh kiểm tra từ terminal: [tapo-p100.md](tapo-p100.md).

### Bài 8. Mạch ESP32-S3 với cảm biến

**Mục tiêu.** Số nhiệt độ, ánh sáng, cửa, khí ga trên Dashboard là số thật; relay đóng cắt được quạt và khóa cửa.

**Nối dây (ESP32-S3 DevKitC-1 N16R8; GPIO là số in cạnh chân trên bo).**

| Linh kiện | Nối |
|---|---|
| SHT30 (nhiệt độ, độ ẩm) | VCC → 3V3, GND → GND, SDA → GPIO9, SCL → GPIO10 |
| MC-38 (cửa) | một dây → GPIO6, dây kia → GND |
| Mô-đun buzzer MH-FMD | VCC → 3V3, GND → GND, I/O → GPIO5 |
| MQ-2 (khí ga) | VCC → 3V3, GND → GND, AO → GPIO4; chân DO bỏ trống |
| Relay 4 kênh | VCC → 5V (LM2596 #2), để nguyên jumper JD-VCC–VCC, không nối 3V3; GND → GND, IN1, IN2, IN3, IN4 → GPIO18, 17, 16, 15 |
| HC-SR505 (chuyển động) | VCC → 5V (LM2596 #2; cần 4,5–20 V, không dùng 3V3), GND → GND, OUT → GPIO7 |
| Relay đơn 5V (khóa cửa) | VCC → 5V (LM2596 #2), GND → GND, IN → GPIO8 |
| Khóa chốt điện 12V | COM của relay đơn → 12V (LM2596 #1), NO → cực + của khóa, cực − → OUT− |
| Nguồn tổ ong 24V | +24V, 0V → IN+, IN− của hai LM2596 và XL4016 |
| XL4016 (chỉnh 3,3V) | OUT+ → chân 3V3 của ESP32-S3 và mọi chân VCC 3V3 ở trên; OUT− → GND. Chân 5V của bo bỏ trống |
| LM2596 #2 (chỉnh 5V) | OUT+ → VCC của relay 4 kênh, relay đơn và SR505; OUT− → GND |
| LM2596 #1 (chỉnh 12V) | OUT+ → COM1, COM2, COM3, COM4 và COM của relay đơn; OUT− → cực − của quạt, khóa |

Mô-đun buzzer MH-FMD có sẵn transistor nên I/O nối thẳng GPIO5. Còi thụ động nên firmware phát xung PWM 2,7 kHz
(`BUZZER_HZ`). Phải cấp VCC từ 3V3: cấp 5V thì GPIO không tắt được còi.

MQ-2 cấp 3,3 V nên chân AO không vượt 3,3 V, nối thẳng GPIO4 không cần chia áp. Không cấp MQ-2 từ chân 5V khi AO
nối thẳng GPIO: AO có thể ra tới 5 V và làm hỏng chân.
Đặt jumper chọn mức kích của mô-đun relay ở H (firmware đặt `RELAY_ON = HIGH`): 3,3 V là bật, 0 V là tắt. Để
jumper ở L thì mức cao 3,3 V có thể không tắt được relay (bật nguồn lên cả 4 đèn kênh sáng); khi đó chuyển
jumper sang H. Mô-đun chỉ cần nguồn 5V: để nguyên jumper JD-VCC–VCC và **không nối dây 3V3 vào VCC của relay**. Nếu mạch cũ
đang có dây 3V3 này thì tháo dây trước rồi mới cắm jumper, ngược lại 5V sẽ chạy vào đường 3V3 và làm cháy ESP32-S3. Tải là quạt DC 12 V của mô hình nhà: COM nối 12V của LM2596 #1,
NO ra cực + của tải, cực − của tải về OUT− của LM2596 #1. Dòng tải không đi qua board.

**Chỉnh LM2596 và XL4016 trước khi nối.** Cấp 24V vào từng mô-đun, vặn biến trở và đo bằng đồng hồ cho tới khi ra
đúng 3,3V (XL4016), 5,0V (LM2596 #2) và 12V (LM2596 #1), rồi mới nối ra tải. Mô-đun mới mua có thể đang ra gần 24V:
nối thẳng vào chân 3V3 sẽ cháy ESP32-S3 và mọi cảm biến. XL4016 không được vượt 3,6V.

Vì sao có XL4016: trước đây ESP32-S3 nhận 5V rồi tự hạ xuống 3,3V bằng bộ ổn áp trên bo, nuôi luôn cảm biến, còi
và phần điều khiển relay. Lúc Wi-Fi phát cộng với các tải này, điện áp 3,3V bị sụt, bo khởi động lại hoặc mất cảm biến.
XL4016 cấp thẳng 3,3V vào chân 3V3, bỏ qua bộ ổn áp trên bo. Cáp USB (nạp firmware, cầu USB khi mất MQTT) cắm cùng
lúc vẫn được: bộ ổn áp trên bo chỉ đẩy dòng ra, không hút dòng, nên hai nguồn 3,3V không đánh nhau.

Bốn kênh relay: kênh 1 quạt hút (`relay1`: bấm tay bất kỳ lúc nào, tự bật khi rò ga), kênh 2 quạt phòng khách (`fan`),
kênh 3 quạt `relay3` chỉ bấm tay, kênh 4 quạt `relay4` tự bật khi SR505 thấy chuyển động, tắt sau 60 giây không còn chuyển động.
Kênh 2 chạy tự động; bấm tay cần chuyển sang Manual. Quạt `relay4` bật tay thì chạy tới khi tắt tay; tắt tay thì SR505
không bật lại trong 30 phút. SR505 bị bỏ qua 30 giây đầu sau khi cấp điện.

Relay đơn cho khóa cửa phải là loại kích mức cao (hoặc có jumper H/L, đặt ở H): loại kích mức thấp cấp 5V thì mức cao
3,3 V có thể không nhả được relay. Bấm "Mở khóa" thì khóa có điện 3 giây (`LOCK_MS`) rồi tự ngắt, vì giữ lâu cuộn khóa
nóng. Khóa từ (mất điện là mở) thì nối vào NC thay cho NO, firmware giữ nguyên. Dashboard không có đăng nhập: ai vào
được mạng LAN đều mở được khóa.

**Làm.** Cần PlatformIO (tiện ích mở rộng của VS Code).
1. Chép `firmware/esp32/include/secrets.example.h` thành `secrets.h`, điền `MQTT_HOST` là IP mặc định của máy
   chạy Docker (không phải `localhost`). Wi-Fi không điền ở đây (xem "Đổi Wi-Fi" bên dưới).
2. Cắm cáp vào cổng USB-C "USB" hoặc "COM" của bo (firmware in log ra cả hai), đóng ứng dụng nếu đang chạy vì nó giữ cổng. Trong thư mục `firmware/esp32`: `pio run -t upload`, rồi
   `pio device monitor`. Nếu không nạp được: giữ nút BOOT, nhấn RST, thả BOOT rồi nạp lại.
3. Tắt "Mô phỏng cảm biến (ESP32-S3)" trên Dashboard.

**Bạn sẽ thấy.** Cửa sổ monitor in `MQTT đã nối`, một dòng `config: ...` (cấu hình nhận từ Hub), rồi mỗi
10 giây một dòng `env {...}`. Dòng `env` không có `lux`: Dashboard hiện lux ước lượng từ camera (cần chạy AI), che ống kính thì lux giảm; tách nam châm khỏi MC-38 thì
Cửa báo "Mở". MQ-2 cần sấy nóng 60 giây sau khi cấp điện, sau đó mỗi 2 giây gửi một tin `gas` (ô Khí ga trên
Dashboard hiện `raw / 4095`). Trong Dashboard, bấm các nút relay thì monitor in `relay1 on`, `fan off`... và relay kêu tách.
Thử rò ga: đưa bật lửa gas (không đánh lửa) lại gần MQ-2 cho `raw` vượt 1800: còi kêu, quạt hút (relay 1) bật, Dashboard
hiện chip đỏ "Phát hiện rò ga" và nhật ký ghi lại; khi `raw` xuống dưới 80% ngưỡng thì còi và quạt hút tự tắt.
ESP32-S3 tự bật còi và relay 1 khi vượt ngưỡng kể cả lúc mất Hub.

**An toàn.** Phần khí ga chỉ để trình diễn. Lắp thật phải dùng quạt hút chống cháy nổ hoặc van ngắt ga; quạt thường
đóng cắt bằng relay có thể phát tia lửa trong môi trường có ga.

**Chỉnh thông số không cần nạp lại.** Trang Cài đặt, tab **Cảm biến**: chu kỳ gửi số đo, cộng bù nhiệt độ và
độ ẩm (so với nhiệt kế tin cậy), hệ số nhân độ sáng (cảm biến nằm sau nắp che), ngưỡng báo rò ga (mặc định 1800,
mục "Khí ga (MQ-2)"). Hub gửi xuống topic
`home/sensor/config` (retained), mạch áp dụng ngay và in lại dòng `config: ...`. **Đổi Wi-Fi hoặc IP máy chạy Hub không cần nạp lại.** Khi bo không vào được Wi-Fi đã lưu (lần đầu, hoặc đổi
mạng), hoặc khi giữ nút BOOT 3 giây, bo phát Wi-Fi `smarthome-esp1` (không mật khẩu). Dùng điện thoại vào Wi-Fi này,
trang cấu hình tự mở (hoặc mở `http://192.168.4.1`): chọn Configure WiFi, chọn mạng (chỉ 2,4 GHz), nhập mật khẩu
và "IP máy chạy Hub" (`hostname -I` trên máy đó), bấm Save. Bo lưu lại và tự vào mạng mới; 5 phút không cấu hình
thì trang tự đóng.

**Nếu không được.** Monitor báo "SHT30 không trả lời": xem lại dây SDA/SCL. Cửa báo ngược: đổi `DOOR_OPEN`
thành `LOW` trong `src/main.cpp`. `raw` khí ga luôn gần 0 hoặc 4095: xem lại dây AO và chân GPIO4. Relay đảo ngược (bật là tắt): đổi `RELAY_ON`. Không thấy `MQTT đã nối`: mạch cần Internet để lấy giờ (NTP) trước khi gửi tin.

---

## Bậc 4. Đọc và sửa mã

Từ bài này cần cài thêm công cụ lập trình. Chạy `./run.sh` (Windows: `run.bat`) ở thư mục gốc: nó cài .NET 10, Python và các
môi trường ảo. Nên đọc Mục 10 đến 18 của tài liệu kiến thức nền tảng song song.

### Bài 9. Đọc mã theo một luồng: "tối thì bật đèn"

**Mục tiêu.** Lần theo một quyết định từ đầu đến cuối trong mã. Đừng đọc cả dự án một lúc.

Mở lần lượt bảy tệp sau, mỗi tệp chỉ tìm đúng chỗ được nêu:

| Bước | Việc xảy ra | Tệp |
|---|---|---|
| 1 | AI tìm người trong khung hình | `ai/smarthome_ai/pose.py`, hàm `detect` |
| 2 | AI xác định vùng của từng người, gửi tin `state` | `ai/smarthome_ai/pipeline.py`, hàm `run` |
| 3 | Hub nhận tin và phân loại | `src/SmartHomeAI.Hub/Messages.cs`, `MqttParser.Parse` |
| 4 | Hub cập nhật "có người hay không" | `src/SmartHomeAI.Core/Occupancy/OccupancyEngine.cs` |
| 5 | Hub quyết định bật đèn | `src/SmartHomeAI.Core/Automation/AutomationEngine.cs` |
| 6 | Hub gửi lệnh, có chống dồn lệnh | `src/SmartHomeAI.Hub/MessageRouter.cs`, `CommandGate.cs` |
| 7 | Ổ cắm nhận lệnh | `src/SmartHomeAI.Hub/TapoP100Adapter.cs` |

Mục 18 của tài liệu kiến thức nền tảng mô tả cùng luồng này bằng lời, cho lệnh bật quạt.

### Bài 10. Chạy bộ kiểm thử

**Mục tiêu.** Biết cách kiểm tra mình có làm hỏng gì không.

```bash
dotnet test                                      # lõi và Hub (C#)
ai/.venv/bin/python -m pytest ai/tests           # AI
sim/.venv/bin/python -m pytest sim               # mô phỏng
sim/.venv/bin/python -m pytest tests/e2e -v      # đầu-cuối: Hub thật + kịch bản, vài phút
```

**Bạn sẽ thấy.** Mỗi lệnh kết thúc bằng dòng "passed", không có "failed".

**Giải thích.** Ba lệnh đầu thử từng phần riêng lẻ, chạy trong vài giây. Lệnh cuối chạy Hub thật với
Mosquitto thật, phát lần lượt các kịch bản SC01 đến SC11 và R01 đến R20 rồi so kết quả với kỳ vọng. Thời
gian trong kịch bản được nén lại để không phải chờ hàng giờ. Kết quả 20 kịch bản thực tế ghi ở
[kich-ban-thuc-te.md](kich-ban-thuc-te.md).

### Bài 11. Tự sửa một luật

**Mục tiêu.** Thay đổi hành vi hệ thống một cách an toàn. Đề bài: đổi ngưỡng "tối" mặc định từ 50 lux thành
80 lux. (Khi vận hành chỉ cần sửa ở tab Tự động hóa của trang Cài đặt; bài này tập sửa giá trị mặc định trong
mã cùng với test.)

1. Mở `src/SmartHomeAI.Core/Automation/AutomationEngine.cs`, tìm dòng `DarkLux { get; init; } = 50;` (ngưỡng lux coi là tối).
2. Sửa thành 80.
3. Chạy `dotnet test`. Sẽ có test đỏ, vì test đang kỳ vọng ngưỡng 50. Đọc tên test đỏ để hiểu nó kiểm gì.
4. Sửa test cho khớp ngưỡng mới, chạy lại đến khi xanh.
5. Chạy lại kịch bản SC01 và SC02 trên Dashboard để xem hành vi thật.

Quy tắc làm việc trong dự án, rút từ bài này:
- Mỗi kịch bản SC có một test tự động. Đổi luật thì đổi cả test.
- Muốn đổi nội dung một loại tin MQTT thì sửa [mqtt-topics.md](mqtt-topics.md) và tệp trong `schemas/` trước, mã sau.
- Ranh giới cố định: Python (AI) chỉ quan sát và gửi sự kiện; Hub (C#) giữ trạng thái và ra quyết định.
- Mỗi việc xong thì commit riêng, câu commit nói rõ đã làm gì.

---

## Điều cần cẩn thận (đọc lại trước khi bảo vệ)

- Một camera không biết có người ở phòng ngoài vùng quan sát. Chỉ kết luận "đi vắng" khi đủ chuỗi bằng chứng:
  cửa mở, người đi ra, hết người trong hình, qua thời gian xác minh. Thiếu bằng chứng thì ở trạng thái chưa biết.
- Camera mất kết nối không được suy ra nhà trống.
- Thiết bị không tự bật lại trái lệnh bấm tay, và hệ thống không tự tắt đèn người dùng bấm tay.
- Các con số mặc định (50 lux, 400 lux, 30 giây, 2 phút, 30 phút, ngưỡng ga 1800) là giá trị tạm, phải chỉnh theo dữ liệu
  thật ở tab Tự động hóa. Ngưỡng tắt đèn khi sáng phải cao hơn hẳn số lux đo được khi chỉ có ánh đèn.
- Mô phỏng chạy qua chưa chứng minh hệ thống đúng ngoài đời.

## Tình trạng hiện tại (cập nhật 28/11/2026)

**Đã chạy thật.**
- Camera Tapo C222 qua RTSP, nhận người và khung xương bằng YOLOv8/YOLO26/RTMO (chọn ở trang Cài đặt).
- Ổ cắm Tapo P100 qua LAN, đăng nhập và điều khiển từ Dashboard.
- Toàn bộ hệ thống chạy bằng Docker; AI tự bật lại và Hub tự đăng nhập lại P100 sau khi khởi động lại.
- Trang Cài đặt chia tab: camera (cả tài khoản), mô hình, ổ cắm, thông số bộ cảm biến, thông số
  tự động hóa. Lưu là áp dụng ngay, không phải sửa mã hay tệp cấu hình.

**Đã có, kiểm bằng mô phỏng và test.** Occupancy, Automation, Alert, Hub (MQTT, API, ghi SQLite),
Dashboard, kịch bản SC01–SC11 và R01–R20, bảo mật MQTT và khóa API (profile `secure`).

**Đã viết nhưng chưa thử đủ.**
- Firmware ESP32-S3: biên dịch được, chưa nạp vào mạch thật (gồm cả phần nhận cấu hình từ tab Cảm biến).
- Tắt đèn khi phòng đủ sáng (400 lux suốt 10 phút): có test, chưa chỉnh ngưỡng theo phòng thật.
- Tự tắt khi vắng người: có, mặc định đang tắt, bật ở tab Tự động hóa.
- MQ-2, SR505, relay 4 kênh và relay khóa cửa: firmware có, chưa thử trên mạch thật; ngưỡng ga 1800 chưa hiệu chuẩn.
- Luật quạt theo vùng ghế và chế độ đêm: có test và kịch bản mô phỏng, chưa chỉnh theo phòng thật.
- Habit Engine (học thói quen): có và có test, chưa nối vào Hub và Dashboard.
- Script MATLAB: chưa chạy với dữ liệu thật.

**Chưa có.**
- Số đo độ chính xác nhận diện trên video thật có nhãn.
- Đăng nhập cho Dashboard: ai cùng mạng LAN cũng mở được.
- Ổ cắm P100 thứ hai: quạt phòng khách giờ chạy qua relay trên ESP32-S3 nên không cần.

## Phụ lục cho người triển khai

- **Chạy Hub ngoài Docker:** `dotnet run` dùng cổng 5002 trong `launchSettings.json`. Nhật ký ghi vào file
  SQLite `data/smarthome.db` (tính từ thư mục chạy); đổi chỗ bằng `ConnectionStrings__Sqlite`, để trống thì không ghi.
- **Chạy Dashboard ngoài Docker với camera:** nhập IP, tài khoản, mật khẩu camera ở trang Cài đặt (`/setup`),
  lưu vào `ai/config/camera-source.txt` (không commit) và thắng cấu hình. Hoặc đặt trong `appsettings.Local.json`:
  `{ "Ai": { "Source": "rtsp://..." } }`. Dừng container dashboard trước: `docker compose stop dashboard`.
- **Bật bảo mật MQTT:** chạy `infra/mosquitto/make-passwd.sh`, rồi
  `docker compose --profile secure up -d mosquitto-secure` (cổng 1884). Hub dùng `Mqtt__User`,
  `Mqtt__Password`, `Api__Key`; ngoài môi trường Development thiếu một trong ba thì Hub không khởi động.
- **Chạy 24/7 bằng systemd:** mẫu ở `infra/systemd/`, sửa đường dẫn và tài khoản cho đúng máy.
- **Ngưỡng và thời gian của Hub** (ngưỡng tối, ngồi ghế bao lâu thì bật quạt, rời ghế bao lâu thì tắt, giờ bắt đầu và hết đêm, xác nhận vắng, cảnh báo, tự tắt, chống bật tắt liên tục)
  sửa ở tab Tự động hóa của trang Cài đặt; lưu là áp dụng ngay, Hub ghi vào `data/settings.json` (đè lên
  `appsettings.json`). Các thông số nội bộ khác vẫn ở mục `Automation` (`SofaFor`, `FanOffAfter`, `NightStart`, `NightEnd`...),
  `Occupancy`, `Alerts`, `Sensor` (`GasAlarm`) của `appsettings.json`. Container `hub` đặt `TZ: Asia/Ho_Chi_Minh` vì giờ đêm tính theo giờ máy chạy Hub.
- **Thông số bộ cảm biến** (chu kỳ gửi số đo, hiệu chỉnh nhiệt độ, độ ẩm, hệ số ánh sáng, ngưỡng báo rò ga) sửa ở tab Cảm biến. Hub gửi
  xuống `home/sensor/config` (retained), ESP32-S3 áp dụng ngay. Cần nạp firmware bản có hỗ trợ topic này một lần; chế độ
  bảo mật MQTT cần dòng `topic read home/sensor/config` cho user `sensor` trong `infra/mosquitto/acl`.
