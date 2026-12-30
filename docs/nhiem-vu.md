# Nhiệm vụ phần mềm Smart Home AI

**Mục tiêu:** hệ thống nhà thông minh tự chủ: nhận diện hành động, theo dõi hiện diện theo khu vực, học thói quen, tự điều khiển thiết bị, cảnh báo quên tắt điện khi đi vắng.

**Môi trường:** Linux Server 16 GB RAM, không GPU rời. ASP.NET Core, Blazor, Python AI, PostgreSQL, MQTT, MATLAB. Chạy dịch vụ bằng systemd.

**Lưu ý:** nhận người ở vùng ghế và nhà vắng là hai bài khó nhất; kiểm chứng bằng dữ liệu thật trước khi đặt mục tiêu chính xác. Một camera không biết có người ở phòng ngoài vùng quan sát. Phần cứng chưa có: làm trước bằng mô phỏng (`sim/`).

## Kiến trúc
Camera RTSP → Python AI → Hub (ASP.NET Core) ⇄ MQTT ⇄ ESP32-S3 ×2; Hub → adapter P100 (đèn chính); Hub ⇄ MQTT ⇄ relay 4 kênh trên ESP32-S3 (quạt hút, quạt phòng khách, quạt bật tay, quạt theo chuyển động) và relay khóa cửa; Hub ⇄ PostgreSQL; Blazor Dashboard ⇄ Hub; MATLAB đọc dữ liệu xuất ra.

## 10 nhiệm vụ
- [ ] **NV01 AI Camera và nhận diện hành động** (trọng tâm AI): đọc RTSP Tapo C222; phát hiện và theo dõi nhiều người; phân vùng phòng khách, sofa, cửa chính, lối sang khu khác; vùng đang đứng, hướng đi qua cửa, độ tin cậy, lịch sử chuyển vùng.
- [ ] **NV02 Occupancy Engine** (trọng tâm AI): có người trong phòng khách hay không; chuyển phòng khác rời nhà; nhiều người; kết hợp camera với cảm biến cửa MC-38; trạng thái `OCCUPIED`, `OTHER_AREA`, `EXIT_PENDING`, `AWAY_CONFIRMED`, `UNKNOWN`.
- [ ] **NV03 Habit Engine** (trọng tâm nghiên cứu): ghi thời gian, hành động, nhiệt độ, độ sáng, lần bật/tắt; phân tích thói quen đèn, quạt; đề xuất ngưỡng; học từ điều khiển thủ công; cho duyệt, sửa, tắt luật học được.
- [ ] **NV04 Automation Engine**: có người + tối → bật đèn (ban đêm 22h–6h: không tự bật, ngồi ghế thì tắt); ngồi ghế đủ lâu → bật quạt phòng khách, ghế trống một lúc → tắt; có chuyển động (SR505) → quạt relay 4; rò ga → còi + quạt hút; sang phòng khác → không kết luận đi vắng; nhà vắng + thiết bị bật → cảnh báo; thời gian chờ, chống bật/tắt liên tục, ưu tiên lệnh thủ công.
- [ ] **NV05 IoT và Device Manager**: Mosquitto MQTT; nhận SHT30, MC-38, MQ-2, SR505 từ ESP32-S3, độ sáng ước lượng từ camera; lệnh buzzer, relay 4 kênh và khóa cửa; ổ Tapo P100 qua adapter LAN; theo dõi kết nối, xử lý mất kết nối.
- [ ] **NV06 Alert Manager**: thiết bị còn bật khi đủ bằng chứng nhà vắng; xác minh đi vắng ~30 giây; cảnh báo đầu sau 2 phút, nhắc lại sau 5 phút; tùy chọn tự tắt sau 10 phút; hủy khi người về hoặc thiết bị tắt; lưu lịch sử đúng, sai, phản hồi.
- [ ] **NV07 Blazor Dashboard**: camera, vùng, trạng thái người; nhiệt độ, độ ẩm, lux, cửa; điều khiển đèn, quạt, quạt hút, khóa cửa, Auto/Manual; báo rò ga; cấu hình ngưỡng, thời gian cảnh báo, luật; lịch sử, biểu đồ, thói quen đã học.
- [ ] **NV08 PostgreSQL và Backend API**: người dùng, thiết bị, phòng, vùng camera; dữ liệu cảm biến, hành động, hiện diện; luật, thói quen, lịch sử điều khiển; API cho Dashboard và AI; phân quyền, bảo vệ API, sao lưu.
- [ ] **NV09 MATLAB nghiên cứu và đánh giá**: phân tích dữ liệu thực nghiệm; quan hệ nhiệt độ, ánh sáng, hành động, thói quen; tối ưu ngưỡng; độ chính xác nhận diện; so luật cố định với luật thích nghi; xuất biểu đồ, bảng cho luận văn.
- [ ] **NV10 Kiểm thử, triển khai, an toàn**: triển khai systemd; tải CPU/RAM khi chạy AI; độ trễ camera/cảm biến đến P100; thử mất Internet, MQTT, camera, server; nhiều người, mất dấu; thiết bị không tự bật lại trái lệnh thủ công.

## Kịch bản phải qua
| Mã | Kịch bản | Mong muốn |
|----|----------|-----------|
| SC01 | Vào phòng khách, trời tối | Đèn tự bật |
| SC02 | Vào phòng khách, trời sáng | Đèn giữ nguyên |
| SC03 | Ngồi ghế đủ lâu; rời ghế | Quạt phòng khách bật; rời ghế thì tắt |
| SC04 | (bỏ) Nằm sofa, nhiệt độ mát | Không còn áp dụng: luật quạt không xét tư thế và nhiệt độ |
| SC05 | Rời sofa sang khu khác | Không kết luận đi vắng |
| SC06 | Ra cửa rồi quay lại | Hủy xác minh đi vắng |
| SC07 | Ra ngoài, đèn/quạt còn bật | Cảnh báo |
| SC08 | Hai người, một người ra ngoài | Không kết luận nhà vắng |
| SC09 | Tắt quạt thủ công | AI không bật lại ngay |
| SC10 | Camera mất kết nối | Không suy luận nhà trống |
| SC11 | Người trở về | Hủy cảnh báo còn hiệu lực |
| SC12 | Đổi thói quen | Cập nhật đề xuất sau khi đủ dữ liệu |
| SC13 | Rò ga (MQ-2 vượt ngưỡng) | Còi kêu, quạt hút bật, ghi nhật ký; hết khi dưới 80% ngưỡng |
| SC14 | Chế độ đêm, ngồi ghế | Đèn chính tắt |
| SC15 | Có chuyển động trước SR505 | Quạt relay 4 bật; 60 giây không còn chuyển động thì tắt; vừa tắt tay thì không bật lại trong 30 phút |
| SC16 | Bấm "Mở khóa" trên Dashboard | Khóa có điện 3 giây rồi tự ngắt; SR505 không mở khóa |

## Công nghệ
C# / .NET 10: Hub, thiết bị, Automation, Habit. Blazor: giao diện. Python + OpenCV + mô hình AI: camera, tracking, hành động. Mosquitto: MQTT. PostgreSQL: lưu trữ. MATLAB: phân tích. Linux + systemd: chạy 24/7.

## Thứ tự làm
Luồng lõi trước: camera → hành động → quyết định → P100 → lịch sử (dùng mô phỏng trong `sim/`). Học thói quen nâng cao sau. Phạm vi tối thiểu của đồ án: SC01–SC11 (trừ SC04 đã bỏ); SC13–SC16 là phần mở rộng; NV03 chỉ đề xuất ngưỡng.
0. Hợp đồng dữ liệu: `docs/mqtt-topics.md`, ranh giới: Python chỉ quan sát, Hub giữ Occupancy (xong)
1. Mô phỏng `sim/` (ESP32-S3, P100, phát kịch bản) và Occupancy Engine trong Core, song song
2. NV05 và NV08 mức tối thiểu (bảng cần thiết); bật ghi log cảm biến và lệnh điều khiển ngay từ đây (SC12, NV09 cần nhiều tuần dữ liệu)
3. NV04 theo SC01–SC11 bằng test
4. NV01 với video thật
5. NV06, NV07
6. NV03, NV09 (gồm SC12)
7. NV08 phần phân quyền, sao lưu; NV10

Việc chạy song song, không chờ bước nào:
- Ghi video thật (điện thoại đặt đúng góc camera dự kiến) để đánh giá nhận người ở vùng ghế.
- Thử nhanh điều khiển P100 qua LAN khi có thiết bị (nguy cơ firmware đổi giao thức); dự phòng: relay qua ESP32-S3 (đã có relay 4 kênh cho các quạt).
- Đóng MQTT ẩn danh (`allow_anonymous`) và nâng gói Blazor dính cảnh báo NU1903 trước khi triển khai.
