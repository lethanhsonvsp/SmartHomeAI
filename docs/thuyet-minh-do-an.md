<div align="center">

**[TÊN TRƯỜNG ĐẠI HỌC]**

**[TÊN KHOA]**

---

# ĐỒ ÁN TỐT NGHIỆP

## NGHIÊN CỨU, THIẾT KẾ HỆ THỐNG NHÀ THÔNG MINH TỰ ĐỘNG ĐIỀU KHIỂN THIẾT BỊ VÀ CẢNH BÁO DỰA TRÊN NHẬN DIỆN HIỆN DIỆN, VỊ TRÍ NGƯỜI BẰNG CAMERA AI

Giảng viên hướng dẫn: **[Học hàm, học vị, họ tên GVHD]**

Sinh viên thực hiện: **[Họ tên sinh viên]**

Mã số sinh viên: **[MSSV]**

Lớp: **[Lớp]** — Ngành: **[Ngành học]**

**[Địa danh], tháng [..] năm 2026**

</div>

---

## LỜI CAM ĐOAN

Đồ án tốt nghiệp với đề tài "Nghiên cứu, thiết kế hệ thống nhà thông minh tự động điều khiển thiết bị và cảnh báo dựa trên nhận diện
hiện diện, vị trí người bằng camera AI" là công trình được thực hiện dưới sự hướng dẫn của thầy/cô
[họ tên GVHD]. Các số liệu và kết quả nêu trong đồ án là trung thực, được ghi lại trong quá trình thực hiện đề
tài. Các tài liệu được sử dụng trong quá trình thực hiện được liệt kê ở phần Tài liệu tham khảo.

Sinh viên thực hiện xin chịu hoàn toàn trách nhiệm về nội dung của đồ án.

<div align="right">

[Địa danh], ngày … tháng … năm 2026

Sinh viên thực hiện

[Họ tên sinh viên]

</div>

## LỜI CẢM ƠN

Em xin chân thành cảm ơn thầy/cô [họ tên GVHD] đã hướng dẫn, góp ý và giúp em tháo gỡ những khó khăn trong
quá trình thực hiện đồ án.

Em cũng xin cảm ơn quý thầy cô Khoa [tên khoa], Trường [tên trường] đã giảng dạy và trang bị cho em những kiến
thức cần thiết trong suốt quá trình học tập. Xin cảm ơn gia đình và bạn bè đã động viên, hỗ trợ em trong thời
gian làm đồ án.

Do thời gian và kinh nghiệm còn hạn chế, đồ án vẫn còn những thiếu sót. Em mong nhận được ý kiến góp ý của
quý thầy cô để tiếp tục hoàn thiện đề tài.

Xin chân thành cảm ơn!

## TÓM TẮT ĐỒ ÁN

Đồ án trình bày việc thiết kế và xây dựng một hệ thống nhà thông minh cho phòng khách. Hệ thống sử dụng một
camera IP kết hợp với mô hình ước lượng tư thế người để nhận biết trong phòng có người hay không và người đang ở
khu vực nào. Tư thế người cũng được nghiên cứu và đánh giá, nhưng do camera gắn trần dễ nhầm ngồi với nằm
nên chưa được dùng để điều khiển. Khối cảm biến được thiết kế với ESP32-S3 để đo nhiệt độ, độ ẩm, khí ga (MQ-2), theo dõi trạng
thái cửa, phát hiện chuyển động (HC-SR505), điều khiển mô-đun rơ-le 4 kênh và khóa cửa; cường độ ánh sáng được ước lượng từ ảnh camera. Từ các thông tin thu được, bộ xử lý trung tâm tự động bật đèn khi có người và trời tối,
bật quạt phòng khách khi có người ngồi ở ghế đủ lâu, bật quạt khi có chuyển động, bật còi và quạt hút khi phát hiện rò ga, phát cảnh báo khi cả nhà đã đi vắng mà thiết bị vẫn còn bật.

Hệ thống gồm khối AI viết bằng Python, bộ xử lý trung tâm và giao diện web viết bằng C#, firmware ESP32-S3 viết
bằng C++. Các khối trao đổi dữ liệu với nhau qua giao thức MQTT. Kết quả đạt được: hệ thống đã chạy được với
camera Tapo C222 và ổ cắm Tapo P100 thật, 173 ca kiểm thử đơn vị đều đạt, 20/20 kịch bản thực tế chạy trên mô
phỏng đều đạt (kết quả kịch bản thực tế đo trước khi đổi luật điều khiển quạt, xem mục 4.3). Phần mạch ESP32-S3 và việc đo độ chính xác nhận diện người chưa hoàn thành.

**Từ khóa:** nhà thông minh, IoT, MQTT, ESP32-S3, ước lượng tư thế, YOLO, cảnh báo rò ga.

## MỤC LỤC

- Lời cam đoan
- Lời cảm ơn
- Tóm tắt đồ án
- Danh mục từ viết tắt
- Danh mục thuật ngữ
- Danh mục bảng
- Danh mục hình
- Mở đầu
- Chương 1. Cơ sở lý thuyết
- Chương 2. Phân tích và thiết kế hệ thống
- Chương 3. Xây dựng hệ thống
- Chương 4. Kết quả thử nghiệm và đánh giá
- Kết luận và hướng phát triển
- Tài liệu tham khảo
- Phụ lục

## DANH MỤC TỪ VIẾT TẮT

| Từ viết tắt | Tiếng Anh | Ý nghĩa |
|---|---|---|
| AC | Alternating Current | Dòng điện xoay chiều (điện lưới 220 V) |
| ADC | Analog-to-Digital Converter | Bộ chuyển tín hiệu tương tự sang số; trên ESP32-S3 có độ phân giải 12 bit (0 đến 4095) |
| AI | Artificial Intelligence | Trí tuệ nhân tạo |
| AO | Analog Output | Chân ra tương tự của mô-đun MQ-2 |
| API | Application Programming Interface | Giao diện lập trình ứng dụng |
| COCO | Common Objects in Context | Bộ dữ liệu ảnh; quy ước 17 khớp xương người dùng trong đồ án |
| COM | Common | Chân chung của tiếp điểm rơ-le |
| CPU | Central Processing Unit | Bộ xử lý trung tâm của máy tính |
| CRC | Cyclic Redundancy Check | Mã kiểm tra lỗi dữ liệu (SHT30 gửi kèm mỗi số đo) |
| CSDL |  | Cơ sở dữ liệu |
| DC | Direct Current | Dòng điện một chiều |
| DO | Digital Output | Chân ra số của mô-đun MQ-2 (không dùng) |
| GND | Ground | Mát, điểm 0 V của mạch |
| GPIO | General Purpose Input/Output | Chân vào/ra đa dụng |
| GVHD |  | Giảng viên hướng dẫn |
| HOG | Histogram of Oriented Gradients | Đặc trưng biểu đồ hướng gradient, dùng phát hiện người kiểu truyền thống |
| HTTP | Hypertext Transfer Protocol | Giao thức truyền dữ liệu web, dùng giữa Dashboard và Hub |
| I2C | Inter-Integrated Circuit | Chuẩn giao tiếp nối tiếp hai dây (SDA, SCL) |
| IN | Input | Chân điều khiển của mỗi kênh rơ-le (IN1 đến IN4) |
| IoT | Internet of Things | Internet vạn vật |
| IoU | Intersection over Union | Tỉ số diện tích giao trên diện tích hợp của hai hộp bao |
| IP | Internet Protocol | Giao thức mạng; camera IP là camera truyền hình qua mạng |
| JD-VCC |  | Chân nguồn cấp cho cuộn hút của mô-đun rơ-le |
| JSON | JavaScript Object Notation | Định dạng trao đổi dữ liệu |
| k-NN | k-Nearest Neighbors | k láng giềng gần nhất |
| KLAP |  | Giao thức có mã hóa mà ổ cắm Tapo dùng để nhận lệnh |
| LAN | Local Area Network | Mạng cục bộ |
| LED | Light-Emitting Diode | Điốt phát quang |
| LPG | Liquefied Petroleum Gas | Khí dầu mỏ hóa lỏng (ga dùng trong bếp) |
| LTS | Long-Term Support | Phiên bản phần mềm được hỗ trợ dài hạn |
| LWT | Last Will and Testament | Tin "di chúc" của MQTT, broker tự phát khi thiết bị mất kết nối |
| MQTT | Message Queuing Telemetry Transport | Giao thức nhắn tin cho IoT |
| MSSV |  | Mã số sinh viên |
| NC | Normally Closed | Tiếp điểm thường đóng |
| NMS | Non-Maximum Suppression | Loại bỏ hộp trùng |
| NO | Normally Open | Tiếp điểm thường hở của rơ-le |
| NTP | Network Time Protocol | Giao thức lấy giờ chuẩn qua mạng |
| ONNX | Open Neural Network Exchange | Định dạng mô hình mạng nơ-ron |
| PIR | Passive Infrared | Cảm biến chuyển động hồng ngoại thụ động |
| PNP |  | Loại transistor lưỡng cực dẫn khi cực gốc thấp hơn cực phát |
| ppm | parts per million | Phần triệu, đơn vị nồng độ khí |
| PSRAM | Pseudo-Static RAM | RAM ngoài của bo ESP32-S3 N16R8 (8 MB, giao tiếp octal) |
| PWM | Pulse Width Modulation | Điều chế độ rộng xung; dùng phát tiếng cho còi thụ động |
| QoS | Quality of Service | Mức bảo đảm chuyển tin của MQTT (0, 1, 2) |
| RAM | Random Access Memory | Bộ nhớ truy cập ngẫu nhiên |
| RH | Relative Humidity | Độ ẩm tương đối (%RH) |
| RTSP | Real Time Streaming Protocol | Giao thức truyền hình ảnh thời gian thực |
| SCL | Serial Clock | Dây xung nhịp của bus I2C |
| SDA | Serial Data | Dây dữ liệu của bus I2C |
| SDK | Software Development Kit | Bộ công cụ phát triển phần mềm |
| SHA-256 | Secure Hash Algorithm 256-bit | Hàm băm dùng kiểm tra tệp mô hình tải về |
| SPI | Serial Peripheral Interface | Chuẩn giao tiếp nối tiếp bốn dây |
| SQL | Structured Query Language | Ngôn ngữ truy vấn có cấu trúc, dùng để tạo bảng, ghi và đọc dữ liệu trong CSDL |
| STT |  | Số thứ tự |
| SVM | Support Vector Machine | Máy vectơ hỗ trợ, bộ phân loại dùng cùng HOG |
| TPAP |  | Giao thức đăng nhập mới của Tapo, thư viện chưa hỗ trợ |
| UART | Universal Asynchronous Receiver-Transmitter | Giao tiếp nối tiếp không đồng bộ |
| USB | Universal Serial Bus | Cổng nối tiếp đa năng, dùng nạp firmware cho ESP32-S3 |
| UTC | Coordinated Universal Time | Giờ quốc tế; mọi thời gian ts trong tin MQTT theo UTC |
| VCC |  | Chân cấp nguồn dương của mô-đun |

## DANH MỤC THUẬT NGỮ

| Thuật ngữ | Tiếng Anh | Ý nghĩa trong đồ án |
|---|---|---|
| Broker | Broker | Máy chủ trung gian của MQTT, nhận tin từ bên gửi và chuyển cho các bên đã đăng ký |
| Bộ đếm thời gian | Timer | Biến lưu một điều kiện đã đúng liên tục bao lâu, ví dụ sofa đã trống bao nhiêu giây |
| Chế độ Auto / Manual | Auto / Manual mode | Auto: Hub tự điều khiển thiết bị; Manual: chỉ người dùng bật tắt |
| Chế độ đêm | Night mode | Khung giờ (mặc định 22 giờ đến 6 giờ) đèn chính không tự bật |
| Chống dội | Debounce | Chỉ nhận trạng thái công tắc khi đã ổn định một khoảng (50 ms) để bỏ rung tiếp điểm |
| Chủ đề | Topic | Tên kênh của tin MQTT, ví dụ home/sensor/esp1/env |
| Cuộn hút | Relay coil | Cuộn dây trong rơ-le, có điện thì hút tiếp điểm đóng lại |
| Còi thụ động | Passive buzzer | Còi không tự dao động, phải cấp xung PWM mới kêu |
| Docker | Docker | Công cụ đóng gói và chạy phần mềm trong container, giúp cài hệ thống trên máy mới nhanh |
| Firmware | Firmware | Chương trình nạp vào vi điều khiển ESP32-S3 |
| Hub | Hub | Bộ xử lý trung tâm của hệ thống (C#), ra mọi quyết định điều khiển |
| Hộp bao | Bounding box | Hình chữ nhật bao quanh một người trong ảnh |
| Jumper | Jumper | Miếng nối tắt hai chân trên mô-đun; tháo ra để tách nguồn |
| Khớp xương | Keypoint | Điểm đặc trưng trên cơ thể (vai, hông, gối...), mô hình trả 17 khớp mỗi người |
| Kiểm thử đơn vị | Unit test | Chương trình tự động kiểm tra từng hàm, từng luật riêng lẻ |
| Kích mức thấp | Active-low | Thiết bị hoạt động khi chân điều khiển ở mức 0 V |
| Kịch bản | Scenario | Chuỗi sự kiện mô phỏng tình huống thực tế để kiểm tra cả hệ thống |
| Luồng hình | Video stream | Dãy khung hình camera gửi liên tục qua RTSP |
| Lưu đồ | Flowchart | Hình mô tả thuật toán bằng các khối và mũi tên |
| Lớp bảo vệ | Guard | Các giới hạn chặn lệnh tự động dồn dập (Bảng 2.6) |
| Máy trạng thái hữu hạn | Finite State Machine | Mô hình hệ thống chỉ ở một trong số ít trạng thái và chuyển theo điều kiện |
| Mô phỏng | Simulation | Chương trình giả lập camera, ESP32-S3, ổ cắm để thử hệ thống khi chưa có phần cứng |
| Mạch hạ áp | Buck converter | Mạch đổi điện áp một chiều cao xuống thấp (LM2596) |
| Ngưỡng | Threshold | Giá trị giới hạn để quyết định, ví dụ 50 lux, 1800 mức ADC |
| Nhật ký quyết định | Decision log | Bản ghi mỗi quyết định của Hub kèm lý do |
| Optocoupler | Optocoupler | Linh kiện ghép quang, truyền tín hiệu qua ánh sáng để cách ly hai mạch |
| Publish / Subscribe | Publish / Subscribe | Gửi tin lên một chủ đề / đăng ký nhận tin của một chủ đề |
| Retained | Retained message | Tin MQTT được broker lưu lại và gửi ngay cho bên mới đăng ký |
| Rơ-le | Relay | Công tắc điện cơ, dùng tín hiệu nhỏ để đóng cắt tải |
| SQLite | SQLite | Hệ CSDL nhúng: chạy ngay trong chương trình Hub, lưu toàn bộ dữ liệu trong một file, không cần máy chủ CSDL riêng |
| Sợi đốt | Heater | Dây nung bên trong MQ-2, làm nóng lớp cảm biến |
| Theo dõi đối tượng | Tracking | Giữ cùng một số hiệu cho một người qua các khung hình |
| Tiếp điểm | Contact | Phần đóng/mở mạch của rơ-le (COM, NO, NC) |
| Đa giác vùng | Zone polygon | Vùng do người dùng vẽ trên ảnh camera: livingroom, sofa, door, other_exit |
| Điện trở kéo lên | Pull-up resistor | Điện trở nối chân tín hiệu lên nguồn để chân có mức cao khi không có tác động |
| Độ tin cậy | Confidence | Số từ 0 đến 1 mô hình AI gán cho mỗi kết quả, càng lớn càng chắc chắn |
| Độ trễ (ngưỡng) | Hysteresis | Dùng hai ngưỡng khác nhau cho bật và tắt để không bật tắt liên tục quanh một ngưỡng |
| Ước lượng tư thế | Pose estimation | Bài toán tìm vị trí các khớp xương người trong ảnh |

## DANH MỤC BẢNG

- Bảng 1.1. So sánh MQTT và HTTP trong bài toán của đồ án
- Bảng 2.1. Yêu cầu chức năng của hệ thống
- Bảng 2.2. Danh mục linh kiện
- Bảng 2.3. Sơ đồ nối chân ESP32-S3
- Bảng 2.4. Các chủ đề MQTT của hệ thống
- Bảng 2.5. Năm trạng thái hiện diện
- Bảng 2.6. Các lớp bảo vệ khi điều khiển thiết bị
- Bảng 2.7. Các bảng trong cơ sở dữ liệu
- Bảng 3.1. Môi trường phát triển
- Bảng 3.2. Khó khăn gặp phải và cách giải quyết
- Bảng 4.1. Kết quả kiểm thử đơn vị
- Bảng 4.2. Kết quả 12 kịch bản cơ bản
- Bảng 4.3. Kết quả 20 kịch bản thực tế
- Bảng 4.4. So sánh các mô hình trên camera thật
- Bảng 4.5. Đối chiếu mục tiêu và kết quả

## DANH MỤC HÌNH

- Hình 2.1. Mô hình hóa bài toán điều khiển
- Hình 2.2. Sơ đồ khối tổng quát của hệ thống
- Hình 2.3. Sơ đồ kết nối phần cứng
- Hình 2.4. Lưu đồ thuật toán của khối AI
- Hình 2.5. Sơ đồ chuyển trạng thái hiện diện
- Hình 2.6. Lưu đồ xử lý chung của Hub
- Hình 2.7. Lưu đồ luật điều khiển đèn chính
- Hình 2.8. Lưu đồ luật điều khiển quạt phòng khách và quạt theo chuyển động
- Hình 2.9. Lưu đồ cảnh báo đi vắng và cảnh báo rò ga
- Hình 3.1. Lưu đồ thuật toán firmware ESP32-S3
- Hình 3.2. Giao diện trang chính
- Hình 3.3. Giao diện trang cài đặt
- Hình 4.1. Kết quả nhận diện người trên camera thật

---

# MỞ ĐẦU

## 1. Lý do chọn đề tài

Các thiết bị như ổ cắm Wi-Fi, đèn thông minh và camera IP ngày càng được sử dụng nhiều trong gia đình. Với
những thiết bị này, người dùng có thể theo dõi hoặc bật tắt từ xa. Tuy nhiên, nếu chỉ điều khiển bằng điện thoại
hoặc đặt lịch cố định, người dùng vẫn cần tự thao tác và có thể quên tắt thiết bị khi ra khỏi nhà.

Một cách tự động hóa là sử dụng cảm biến chuyển động để bật đèn khi có người. Tuy nhiên, cảm biến PIR có thể
khó phát hiện người ngồi yên hoặc nằm nghỉ trong thời gian dài. Camera kết hợp với mô hình ước lượng tư thế có
thể cung cấp thêm thông tin về vị trí và tư thế của người trong phòng, từ đó hỗ trợ hệ thống đưa ra quyết định
phù hợp hơn.

Từ ý tưởng đó, em lựa chọn đề tài "Nghiên cứu, thiết kế hệ thống nhà thông minh tự động điều khiển thiết bị
và cảnh báo dựa trên nhận diện hiện diện, vị trí người bằng camera AI". Đồ án tập trung xây dựng và thử nghiệm hệ thống trong
phạm vi một phòng, sử dụng camera IP và máy tính xử lý không có card đồ họa rời.

Trong quá trình thực hiện, phần xác định tư thế được nghiên cứu, xây dựng và đánh giá trên camera thật. Kết quả
cho thấy với camera gắn trần, tư thế ngồi và nằm dễ bị nhầm với nhau (mục 3.3.3 và 4.5). Vì vậy các luật điều
khiển hiện tại dựa vào sự hiện diện và vị trí (khu vực) của người; tư thế được giữ ở mức nghiên cứu và sẽ được
đưa vào điều khiển khi đạt độ tin cậy cần thiết.

## 2. Mục tiêu của đề tài

Mục tiêu của đề tài là thiết kế và xây dựng một hệ thống nhà thông minh cho một phòng, có khả năng tự động điều
khiển đèn, quạt theo sự hiện diện và vị trí của người, đồng thời cảnh báo khi quên tắt thiết bị lúc đi vắng và
khi rò ga.
Cụ thể:

- Đọc được hình ảnh từ camera IP, phát hiện người và xác định khu vực của người trong phòng.
- Nghiên cứu và đánh giá khả năng xác định tư thế người (đứng, ngồi, nằm) bằng camera gắn trần, làm cơ sở
  để đưa tư thế vào luật điều khiển.
- Thu thập được nhiệt độ, độ ẩm, nồng độ khí ga và trạng thái cửa bằng ESP32-S3; ước lượng cường độ ánh sáng
  từ ảnh camera.
- Xây dựng được bộ xử lý trung tâm có nhiệm vụ tổng hợp dữ liệu và ra quyết định điều khiển.
- Điều khiển được ổ cắm Wi-Fi qua mạng nội bộ.
- Xây dựng được giao diện web để theo dõi, điều khiển và cài đặt hệ thống.
- Xây dựng được các kịch bản để kiểm thử hệ thống.

## 3. Đối tượng và phạm vi nghiên cứu

Đối tượng nghiên cứu:

- Giao thức MQTT.
- Vi điều khiển ESP32-S3, các cảm biến SHT30, MC-38, MQ-2, HC-SR505, mô-đun rơ-le 4 kênh và khóa cửa điện; độ sáng ước lượng từ camera.
- Các mô hình ước lượng tư thế người YOLOv8-pose, YOLO26-pose, RTMO.
- Phương pháp xác định trạng thái hiện diện bằng máy trạng thái.

Phạm vi nghiên cứu:

- Hệ thống áp dụng cho một phòng với một camera.
- Thiết bị được điều khiển là thiết bị bật/tắt: đèn qua ổ cắm, quạt (DC 12 V trong mô hình nhà) qua mô-đun rơ-le 4 kênh, khóa cửa qua một rơ-le đơn.
- Hệ thống không nhận dạng danh tính của từng người.
- Phần học thói quen của người dùng mới dừng ở mức thuật toán, chưa được tích hợp vào Hub; luật bật quạt hiện
  tại không còn dùng đến thói quen.
- Cảm biến khí ga chỉ dùng để cảnh báo ở mức đo thô (chưa quy đổi ra ppm) và chỉ ở mức thử nghiệm, không thay
  thế thiết bị báo rò ga chuyên dụng.

## 4. Phương pháp nghiên cứu

- Phương pháp nghiên cứu lý thuyết: tìm hiểu tài liệu về MQTT, ESP32-S3, các mô hình ước lượng tư thế người.
- Phương pháp mô phỏng: viết chương trình giả lập ESP32-S3, ổ cắm và camera để xây dựng phần mềm khi chưa có
  phần cứng.
- Phương pháp thực nghiệm: lắp đặt camera và ổ cắm trong phòng, chạy thử và hiệu chỉnh.

## 5. Ý nghĩa khoa học và thực tiễn

Đề tài tìm hiểu cách kết hợp thông tin từ camera, cảm biến cửa và thời gian chờ để xác định trạng thái hiện
diện. Đây là cơ sở để thử nghiệm các tình huống điều khiển và cảnh báo trong phòng.

Về ứng dụng, hệ thống được xây dựng từ các thiết bị phổ thông và xử lý hình ảnh trong mạng nội bộ. Kết quả của
đồ án có thể dùng làm cơ sở để tiếp tục hoàn thiện một mô hình nhà thông minh phù hợp với điều kiện thực tế.

## 6. Bố cục của đồ án

Ngoài phần mở đầu và kết luận, nội dung đồ án gồm 4 chương:

- Chương 1: Cơ sở lý thuyết.
- Chương 2: Phân tích và thiết kế hệ thống.
- Chương 3: Xây dựng hệ thống.
- Chương 4: Kết quả thử nghiệm và đánh giá.

---

# CHƯƠNG 1. CƠ SỞ LÝ THUYẾT

Chương này trình bày các kiến thức cơ sở được sử dụng trong đồ án, bao gồm: tổng quan về IoT và nhà thông minh,
giao thức MQTT, vi điều khiển ESP32-S3 và các cảm biến, camera IP, bài toán phát hiện người và ước lượng tư thế,
thuật toán k láng giềng gần nhất, máy trạng thái hữu hạn và các công nghệ phần mềm.

## 1.1. Tổng quan về IoT và nhà thông minh

### 1.1.1. Khái niệm IoT

Internet vạn vật (Internet of Things - IoT) là mạng lưới các thiết bị được gắn cảm biến, phần mềm và có khả năng
kết nối mạng để thu thập và trao đổi dữ liệu với nhau. Một hệ thống IoT thường gồm 3 thành phần chính:

- Khối cảm biến: đo các đại lượng vật lý như nhiệt độ, độ ẩm, ánh sáng.
- Khối xử lý: nhận dữ liệu từ cảm biến, xử lý và đưa ra quyết định.
- Khối chấp hành: sử dụng các thiết bị như rơ-le, còi hoặc động cơ để thực hiện lệnh điều khiển.

### 1.1.2. Nhà thông minh

Nhà thông minh (Smart Home) là ngôi nhà được trang bị các thiết bị điện, điện tử có thể điều khiển tự động hoặc
bán tự động. Trong phạm vi đồ án, có thể xét một số mức độ điều khiển thường gặp:

- Điều khiển từ xa: người dùng điều khiển thiết bị qua điện thoại.
- Tự động theo lịch hoặc theo một cảm biến: ví dụ hẹn giờ bật đèn, bật đèn khi có chuyển động.
- Tự động theo ngữ cảnh: hệ thống nhận biết được tình huống đang diễn ra trong nhà để điều khiển.

Hệ thống trong đồ án hướng đến điều khiển theo ngữ cảnh, dựa trên thông tin thu thập được trong phòng.

## 1.2. Giao thức MQTT

### 1.2.1. Giới thiệu

MQTT (Message Queuing Telemetry Transport) là giao thức truyền tin theo mô hình xuất bản/đăng ký
(publish/subscribe), được thiết kế cho các thiết bị có tài nguyên hạn chế và đường truyền không ổn định [1].
Các thành phần chính của MQTT gồm:

- Broker: máy chủ trung gian, nhận tin từ thiết bị gửi và chuyển đến các thiết bị nhận.
- Publisher: thiết bị gửi tin.
- Subscriber: thiết bị nhận tin.
- Topic (chủ đề): địa chỉ của tin, có dạng phân cấp, ví dụ `home/sensor/esp1/env`.

Nguyên lý hoạt động: thiết bị gửi không gửi tin trực tiếp cho thiết bị nhận mà gửi lên broker kèm theo một chủ
đề. Thiết bị nào cần nhận tin thuộc chủ đề nào thì đăng ký chủ đề đó với broker. Khi có tin mới, broker sẽ
chuyển tin đến tất cả các thiết bị đã đăng ký.

### 1.2.2. Một số cơ chế của MQTT được sử dụng

- QoS (Quality of Service): mức 0 gửi tin không cần xác nhận; mức 1 gửi lại khi cần để tin được chuyển đến
  ít nhất một lần.
- Retained: broker lưu lại tin cuối cùng của một chủ đề và gửi ngay cho thiết bị mới đăng ký. Trong đồ án cơ
  chế này được dùng cho trạng thái cửa và trạng thái thiết bị.
- LWT (Last Will and Testament): thiết bị đăng ký trước với broker một tin báo mất kết nối. Khi thiết bị bị mất
  kết nối đột ngột thì broker sẽ tự động phát tin này. Nhờ đó bộ xử lý trung tâm biết được thiết bị nào đang
  không hoạt động.

### 1.2.3. So sánh với HTTP

**Bảng 1.1. So sánh MQTT và HTTP trong bài toán của đồ án**

| Tiêu chí | MQTT | HTTP |
|---|---|---|
| Mô hình | Xuất bản/đăng ký qua broker | Yêu cầu/đáp ứng trực tiếp |
| Thiết bị cần biết địa chỉ nhau | Không, chỉ cần biết broker | Có |
| Phát hiện thiết bị mất kết nối | Có sẵn (LWT) | Phải tự làm |
| Phù hợp vi điều khiển | Tốt, gói tin nhỏ | Nặng hơn |
| Một nguồn, nhiều nơi nhận | Tự nhiên | Phải gửi nhiều lần |

Từ bảng so sánh trên, MQTT được chọn để truyền dữ liệu giữa các khối trong hệ thống, HTTP chỉ được dùng giữa
giao diện web và bộ xử lý trung tâm.

## 1.3. Vi điều khiển ESP32-S3 và các cảm biến

### 1.3.1. ESP32-S3 DevKitC-1 N16R8

ESP32-S3 là dòng vi điều khiển của hãng Espressif có tích hợp sẵn Wi-Fi và Bluetooth LE [6]. Đồ án sử dụng bo mạch
ESP32-S3 DevKitC-1 phiên bản N16R8 (mô-đun ESP32-S3-WROOM-1-N16R8): N16 là 16 MB bộ nhớ flash, R8 là 8 MB PSRAM.

Thông số kỹ thuật chính:

- Vi xử lý: 2 nhân Xtensa LX7, tốc độ tối đa 240 MHz; SRAM trong chip 512 KB.
- Bộ nhớ: flash 16 MB (QIO), PSRAM 8 MB (octal).
- Kết nối không dây: Wi-Fi 2.4 GHz (802.11 b/g/n), Bluetooth 5 (LE).
- Điện áp hoạt động của chân GPIO: 3,3 V.
- Nguồn cấp: 5 V qua cổng USB-C hoặc chân 5V.
- Hai cổng USB-C: cổng "COM" qua chip chuyển USB-UART (dùng để nạp firmware và xem log) và cổng "USB" nối thẳng
  USB của chip.
- Hai bộ ADC 12 bit: ADC1 (GPIO1 đến GPIO10) và ADC2 (GPIO11 đến GPIO20).
- Hỗ trợ các chuẩn giao tiếp: I2C, SPI, UART, USB.

Trên bản N16R8, flash và PSRAM octal chiếm GPIO26 đến GPIO37; GPIO19, GPIO20 là chân USB; GPIO0, GPIO3, GPIO45,
GPIO46 là chân strapping quyết định chế độ khởi động. Đồ án không dùng các chân này.

ESP32-S3 được lựa chọn vì có giá thành rẻ, có sẵn Wi-Fi, có mạch nạp qua cổng USB, bộ nhớ lớn dư cho các tính năng
về sau và có nhiều thư viện hỗ trợ.

### 1.3.2. Cảm biến nhiệt độ, độ ẩm SHT30

SHT30 là cảm biến đo nhiệt độ và độ ẩm của hãng Sensirion [7].

Thông số kỹ thuật chính:

- Điện áp hoạt động: 2,4 V đến 5,5 V.
- Chuẩn giao tiếp: I2C, địa chỉ mặc định 0x44.
- Dải đo nhiệt độ: -40 °C đến 125 °C.
- Dải đo độ ẩm: 0 đến 100 %RH.

Mỗi lần đo cảm biến trả về 6 byte, gồm 2 byte nhiệt độ, 1 byte kiểm tra CRC, 2 byte độ ẩm và 1 byte kiểm tra
CRC. Giá trị nhiệt độ và độ ẩm được tính theo công thức của nhà sản xuất:

- T (°C) = -45 + 175 × S_T / 65535
- RH (%) = 100 × S_RH / 65535

Trong đó S_T và S_RH là giá trị 16 bit đọc được từ cảm biến.

### 1.3.3. Đo độ sáng bằng camera

Thiết kế ban đầu dùng cảm biến ánh sáng BH1750 của hãng ROHM, đo trực tiếp theo đơn vị lux qua I2C [8]. Khi lắp thử,
module BH1750 bị lỗi kéo dây SDA xuống 0, làm mất luôn SHT30 trên cùng đường I2C. Vì vậy đồ án bỏ BH1750 và ước lượng
độ sáng ngay từ khung hình của camera mà khối AI đã dùng, không cần thêm linh kiện:

- Độ sáng được tính từ độ sáng trung bình của các điểm ảnh, quy đổi về thang gần với lux.
- Khi camera chuyển sang chế độ hồng ngoại (hình đen trắng) thì độ sáng bằng 0, vì cảm biến ánh sáng của camera đã
  thấy phòng tối.

Số này không phải lux đo thật, vì camera tự cân sáng, nhưng đủ để phân biệt phòng sáng và phòng tối. Các ngưỡng tối,
sáng vẫn ghi theo đơn vị lux cho dễ hiểu và chỉnh được trên trang Cài đặt theo số đo thực tế của camera.

### 1.3.4. Cảm biến cửa MC-38

MC-38 là công tắc từ, gồm một công tắc lưỡi gà và một nam châm. Nguyên lý hoạt động: khi nam châm ở gần công
tắc (cửa đóng) thì hai tiếp điểm chạm vào nhau, mạch kín. Khi nam châm rời xa (cửa mở) thì mạch hở. Cảm biến
chỉ cần nối vào một chân GPIO có điện trở kéo lên.

### 1.3.5. Mô-đun còi buzzer MH-FMD

Đồ án sử dụng mô-đun còi MH-FMD (điện áp 3,3 đến 5 V). Còi trên mô-đun là loại thụ động nên cần cấp xung PWM
(khoảng 2,7 kHz) thì mới kêu; giữ mức điện áp cố định chỉ nghe một tiếng "tách". Mô-đun có sẵn transistor PNP
đóng cắt và kích ở mức thấp, nên chân I/O nối thẳng vào GPIO của ESP32-S3, không cần thêm linh kiện bên ngoài. Mô-đun
được cấp nguồn 3,3 V: nếu cấp 5 V thì mức cao 3,3 V của GPIO không đủ để khóa transistor PNP và còi kêu liên tục.

### 1.3.6. Cảm biến khí ga MQ-2

MQ-2 là cảm biến khí dạng bán dẫn oxit kim loại, nhạy với khí ga (LPG), khói và một số khí cháy khác. Cảm biến
có một sợi đốt (dòng khoảng 150 mA) và cần khoảng vài chục giây để nóng lên; trong thời gian
này số đo cao giả. Chân AO cho điện áp tăng theo nồng độ khí. Đồ án cấp nguồn 3,3 V cho MQ-2 từ chân 3V3 của ESP32-S3
nên chân AO không vượt quá 3,3 V và được nối thẳng vào GPIO, không cần bộ chia áp. Chân đọc là GPIO4 thuộc bộ ADC1 (bộ ADC2 không dùng được
khi bật Wi-Fi). Đồ án chỉ dùng giá trị ADC thô từ 0 đến 4095 để so với ngưỡng, chưa hiệu chuẩn ra ppm.

### 1.3.7. Mô-đun rơ-le 4 kênh

Mô-đun rơ-le 4 kênh cho phép ESP32-S3 đóng cắt 4 tải điện qua các chân IN1 đến IN4. Mô-đun có jumper chọn mức
kích (H hoặc L); đồ án đặt jumper ở H: chân IN ở mức cao (3,3 V) thì rơ-le đóng, ở 0 V thì nhả. Mức 3,3 V của
ESP32-S3 đủ để kích, và lúc vi điều khiển mới khởi động các chân ở mức thấp nên rơ-le không đóng nhầm. Cuộn rơ-le
dùng 5 V. Mô-đun có jumper nối chân VCC (nguồn
cho đầu vào optocoupler) với chân JD-VCC (nguồn cho cuộn rơ-le). Đồ án bỏ jumper này, cấp VCC bằng 3,3 V để mức cao
3,3 V của GPIO tắt hẳn được optocoupler, và cấp JD-VCC bằng 5 V cho cuộn rơ-le. Nếu để jumper và cấp VCC 5 V thì
mức cao 3,3 V vẫn còn chênh khoảng 1,7 V so với VCC, optocoupler có thể vẫn dẫn và rơ-le không nhả.

### 1.3.8. Cảm biến chuyển động HC-SR505

HC-SR505 là cảm biến hồng ngoại thụ động (PIR) cỡ nhỏ. Cảm biến nhận ra sự thay đổi bức xạ hồng ngoại khi người hoặc vật
ấm di chuyển trong vùng quan sát (khoảng 3 m). Khi có chuyển động, chân OUT lên mức cao 3,3 V và giữ khoảng 8 giây sau
lần phát hiện cuối. Cảm biến cần nguồn 4,5 đến 20 V nên được cấp 5 V; chân OUT chỉ ra 3,3 V nên nối thẳng vào GPIO7.

Cảm biến PIR không thấy người ngồi yên và không phân biệt được là ai. Vì vậy đồ án chỉ dùng nó để bật một quạt, không
dùng để xác định hiện diện hay mở khóa cửa.

### 1.3.9. Khóa chốt điện và rơ-le đơn 5 V

Khóa chốt điện 12 V có một cuộn dây: có điện thì chốt thụt vào, cửa mở được; mất điện thì lò xo đẩy chốt ra. Dòng của
khóa cỡ 0,5 đến 1 A, lớn hơn nhiều khả năng của chân GPIO, nên khóa được đóng cắt qua một rơ-le đơn 5 V điều khiển từ
GPIO8. Rơ-le đơn phải là loại kích mức cao: loại kích mức thấp cấp 5 V thì mức cao 3,3 V của GPIO có thể không nhả được
rơ-le, giống trường hợp ở mục 1.3.7.

Khi ngắt điện, cuộn dây của khóa sinh ra xung điện áp ngược. Một diode 1N4007 mắc song song với khóa (cực âm về phía
+12 V) dập xung này. Khóa chỉ được cấp điện 3 giây mỗi lần mở để cuộn dây không nóng.

## 1.4. Camera IP và giao thức RTSP

Camera IP là loại camera truyền hình ảnh qua mạng. Đồ án sử dụng camera TP-Link Tapo C222, độ phân giải 4MP,
kết nối Wi-Fi, có hồng ngoại để quan sát ban đêm và hỗ trợ giao thức RTSP.

RTSP (Real Time Streaming Protocol) là giao thức điều khiển phiên truyền dữ liệu đa phương tiện theo thời gian thực. Máy tính đọc hình từ
camera thông qua một địa chỉ có dạng:

`rtsp://tài_khoản:mật_khẩu@địa_chỉ_IP:554/stream2`

Camera Tapo C222 có 2 luồng hình: luồng chính (stream1) có độ phân giải cao và luồng phụ (stream2) có độ phân
giải 640×360. Đồ án sử dụng luồng phụ để giảm băng thông và chi phí xử lý khi đọc ảnh. Khung hình sau đó được chuẩn bị
về kích thước 640×640 trước khi đưa vào mô hình.

## 1.5. Phát hiện người và ước lượng tư thế

### 1.5.1. Bài toán

Phát hiện đối tượng (object detection) là bài toán xác định vị trí của đối tượng trong ảnh, kết quả là một hộp
chữ nhật bao quanh đối tượng (bounding box) kèm theo độ tin cậy. Ước lượng tư thế (pose estimation) là bài toán
xác định vị trí các khớp trên cơ thể người. Theo bộ dữ liệu COCO, cơ thể người được biểu diễn bằng 17 điểm khớp
gồm: mũi, 2 mắt, 2 tai, 2 vai, 2 khuỷu tay, 2 cổ tay, 2 hông, 2 đầu gối và 2 cổ chân [3].

### 1.5.2. Các mô hình được sử dụng

- HOG kết hợp SVM [5]: là phương pháp truyền thống, chạy nhanh nhưng chỉ phát hiện tốt người đang đứng và không
  cho thông tin về khớp. Phương pháp này chỉ được dùng để thử nghiệm ở giai đoạn đầu.
- YOLOv8-pose [2]: là mô hình mạng nơ-ron tích chập, xử lý toàn bộ ảnh trong một lần chạy. Đầu ra của mô hình
  có kích thước [1, 56, 8400], trong đó mỗi cột gồm 4 giá trị của hộp bao, 1 giá trị độ tin cậy và 51 giá trị
  của 17 khớp (mỗi khớp gồm tọa độ x, y và độ tin cậy). Sau khi có đầu ra cần thực hiện thêm bước loại bỏ các
  hộp trùng nhau (NMS).
- YOLO26-pose: là phiên bản mới hơn, đã tích hợp bước loại bỏ hộp trùng vào trong mô hình. Đầu ra có kích thước
  [1, 300, 57].
- RTMO [4]: là mô hình ước lượng tư thế nhiều người của nhóm OpenMMLab. Đầu ra gồm 2 mảng: mảng hộp bao và mảng
  khớp.

Các mô hình ước lượng tư thế được sử dụng ở định dạng ONNX và chạy bằng thư viện ONNX Runtime trên CPU [12].

## 1.6. Thuật toán k láng giềng gần nhất

k láng giềng gần nhất (k-Nearest Neighbors, k-NN) là thuật toán phân loại đơn giản [13]. Nguyên lý hoạt động:
để phân loại một mẫu mới, thuật toán tính khoảng cách từ mẫu đó đến tất cả các mẫu đã biết nhãn, chọn ra k mẫu
gần nhất và lấy nhãn xuất hiện nhiều nhất làm kết quả.

Ưu điểm của thuật toán là không cần huấn luyện, khi thêm hoặc xóa mẫu thì có tác dụng ngay. Nhược điểm là khi
số mẫu lớn thì tốc độ tính toán chậm. Trong phạm vi đồ án, số lượng mẫu dự kiến chỉ từ vài chục đến vài trăm nên chi phí tính toán được giữ ở mức
thấp.

## 1.7. Máy trạng thái hữu hạn

Máy trạng thái hữu hạn (Finite State Machine) là mô hình trong đó hệ thống tại mỗi thời điểm chỉ ở một trạng
thái trong một tập hữu hạn các trạng thái. Hệ thống chuyển từ trạng thái này sang trạng thái khác khi có sự
kiện xảy ra hoặc khi hết một khoảng thời gian. Mô hình này giúp cho việc mô tả và kiểm tra hoạt động của hệ
thống được rõ ràng.

## 1.8. Các công nghệ phần mềm sử dụng

- .NET 10 và ASP.NET Core [9]: dùng để xây dựng bộ xử lý trung tâm.
- Blazor: dùng để xây dựng giao diện web bằng ngôn ngữ C#.
- Python và OpenCV [14]: dùng để xây dựng khối AI, đọc hình từ camera và xử lý ảnh.
- Mosquitto [10]: phần mềm MQTT broker mã nguồn mở.
- SQLite [11]: cơ sở dữ liệu nhúng, lưu toàn bộ dữ liệu trong một file, không cần chạy máy chủ cơ sở dữ liệu
  riêng; dùng để lưu lịch sử hoạt động.
- Docker: dùng để đóng gói và triển khai hệ thống.
- PlatformIO: môi trường lập trình cho ESP32-S3.

## 1.9. Kết luận chương 1

Chương 1 đã giới thiệu các kiến thức và công nghệ được sử dụng trong đồ án. Trên cơ sở đó, chương 2 trình bày
cách phân chia các khối và thiết kế hệ thống.

---

# CHƯƠNG 2. PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG

Chương này trình bày yêu cầu của hệ thống, sơ đồ khối tổng quát và thiết kế của từng khối trong hệ thống.

## 2.1. Yêu cầu của hệ thống

### 2.1.1. Yêu cầu chức năng

**Bảng 2.1. Yêu cầu chức năng của hệ thống**

| STT | Yêu cầu | Mô tả |
|---|---|---|
| 1 | Nhận biết người | Phát hiện, theo dõi nhiều người; xác định khu vực (phòng khách, vùng ghế sofa, cửa chính, lối sang khu khác). Tư thế vẫn được tính nhưng không dùng để điều khiển và không hiển thị |
| 2 | Theo dõi hiện diện | Kết luận phòng có người, người sang khu khác, đang chờ xác minh đi vắng, đã đi vắng hoặc chưa rõ |
| 3 | Thu thập môi trường | Đo nhiệt độ, độ ẩm mỗi 10 giây, khí ga mỗi 2 giây; ước lượng độ sáng từ camera; báo trạng thái cửa ngay khi thay đổi |
| 4 | Tự động điều khiển | Có người và tối thì bật đèn; ngồi ở ghế đủ lâu thì bật quạt phòng khách, rời ghế thì tắt; ban đêm không tự bật đèn chính; có chuyển động thì bật quạt kênh 4 |
| 5 | Ưu tiên lệnh tay | Người dùng bật/tắt bằng tay thì hệ thống không tự làm ngược lại; khóa cửa chỉ mở bằng tay và tự khóa lại sau 3 giây |
| 6 | Cảnh báo | Đi vắng mà thiết bị còn bật thì kêu còi và hiện cảnh báo, có nhắc lại; rò ga thì kêu còi, bật quạt hút và hiện cảnh báo |
| 7 | Giao diện | Xem camera, trạng thái, nhật ký; điều khiển; cài đặt camera, mô hình, ổ cắm |
| 8 | Lưu trữ | Lưu số liệu cảm biến, sự kiện, lệnh điều khiển để phân tích về sau |

### 2.1.2. Yêu cầu phi chức năng

- Khi mất dữ liệu từ camera thì hệ thống không được kết luận là nhà vắng.
- Không bật tắt thiết bị liên tục trong thời gian ngắn để tránh hỏng rơ-le của ổ cắm.
- Hình ảnh camera chỉ được xử lý trong mạng nội bộ, không lưu lại và không gửi lên Internet.
- Hệ thống chạy được trên máy tính không có card đồ họa rời.
- Việc cài đặt hệ thống trên máy tính mới phải đơn giản.

### 2.1.3. Mô hình hóa bài toán

**Bài toán nói đơn giản.** Hệ thống làm việc giống một người quản gia trong nhà. Người quản gia liên tục nhìn và
nghe xem trong nhà có gì, hiểu ra tình huống (có ai ở nhà không, đang ngồi đâu, đã ra ngoài chưa), rồi quyết định
nên bật hay tắt thiết bị nào, và cuối cùng đi bật tắt thiết bị đó. Hệ thống trong đồ án làm đúng 4 việc này, lặp đi
lặp lại mỗi khi có dữ liệu mới và ít nhất 1 lần mỗi giây (Hình 2.1).

![Hình 2.1. Mô hình hóa bài toán điều khiển](hinh/hinh-mo-hinh-bai-toan.png)

**Hình 2.1. Mô hình hóa bài toán điều khiển**

**Đọc hình thế nào?** Đọc từ trái sang phải, mỗi khối trả lời một câu hỏi:

1. **Thu thập (khối vàng): hệ thống thấy gì?** Camera kèm AI cho biết có mấy người và mỗi người đang ở vùng nào
   (phòng khách, sofa, cửa ra vào). Các cảm biến cho biết cửa đang mở hay đóng, phòng sáng hay tối, nhiệt độ, độ ẩm và
   có khí ga hay không. Hệ thống cũng biết giờ hiện tại và thiết bị nào đang bật.
   Bài toán chỉ dùng vùng của người, không dùng tư thế (đứng, ngồi, nằm), vì camera gắn trần dễ nhầm ngồi với
   nằm (Bảng 3.2).
2. **Hiểu tình huống (khối xanh dương): trong nhà đang thế nào?** Từ dữ liệu người và cửa, hệ thống chọn đúng 1 trong
   5 trạng thái: có người trong phòng; người đang ở khu khác của nhà; có người vừa ra cửa và đang chờ xác minh; cả nhà
   đã đi vắng; không đủ dữ liệu để biết (ví dụ camera bị lỗi). Cách chuyển giữa 5 trạng thái này được trình bày ở
   mục 2.6.
3. **Quyết định (khối xanh lá): nên làm gì?** Hệ thống áp dụng các luật đơn giản dạng "nếu ... thì ...", ví dụ có
   người và phòng tối thì bật đèn; ngồi sofa đủ 30 giây thì bật quạt; đi vắng mà quên tắt đèn thì bật còi nhắc.
4. **Thực hiện (khối hồng): điều khiển thiết bị.** Lệnh được gửi tới 5 đầu ra: đèn chính, quạt phòng khách, đèn
   ngủ, quạt hút và còi kèm thông báo trên web. Trước khi gửi, mỗi lệnh phải qua bước kiểm tra an toàn để thiết bị
   không bị bật tắt dồn dập (Bảng 2.6).

Mũi tên nét đứt phía dưới cho biết sau bước 4 hệ thống quay lại bước 1, tức là quá trình này chạy liên tục.

**Ví dụ một buổi tối.** Để dễ hình dung, xét một tình huống cụ thể:

| Thời điểm | Hệ thống thấy | Hệ thống hiểu | Hệ thống làm |
|---|---|---|---|
| 19:00 | Camera thấy 1 người ở phòng khách; ánh sáng 20 lux (tối) | Có người trong phòng | Bật đèn chính |
| 19:05 | Người ngồi xuống sofa và ngồi yên 30 giây | Có người trong phòng | Bật quạt phòng khách |
| 21:00 | Người đi ra cửa, cảm biến cửa báo mở rồi đóng, camera không còn thấy ai | Có người vừa ra cửa, chờ xác minh 30 giây | Chưa làm gì, vì người có thể quay lại ngay |
| 21:00:30 | Vẫn không thấy ai | Cả nhà đã đi vắng | Chưa làm gì, đợi thêm |
| 21:02:30 | Đèn và quạt vẫn bật đã 2 phút | Đi vắng nhưng quên tắt thiết bị | Bật còi và hiện cảnh báo trên web |
| 21:10 | Người quay về, camera thấy người | Có người trong phòng | Hủy cảnh báo, tắt còi |

Riêng cảnh báo rò ga không phụ thuộc có người hay không: bất cứ lúc nào số đo ga vượt ngưỡng thì bật còi và quạt hút.

**Vì sao chia làm 4 bước?**

- Không thể kết luận "nhà vắng" chỉ từ một khung hình không có người, vì người có thể vừa đi khuất khỏi camera.
  Phải kết hợp camera, cảm biến cửa và thời gian chờ. Vì vậy bước "hiểu tình huống" được tách riêng và làm cẩn thận.
- Khi đã biết chắc tình huống, mỗi luật ở bước 3 chỉ còn vài dòng, dễ đọc và có thể kiểm thử riêng từng luật.
- Bước kiểm tra an toàn đặt ở cuối và dùng chung cho mọi luật, nên dù một luật có sai thì thiết bị cũng không bị bật
  tắt liên tục.

**Các con số dùng trong bài toán**

| Con số | Ý nghĩa | Vì sao chọn |
|---|---|---|
| 1 giây | Hệ thống đánh giá lại ít nhất mỗi 1 giây, kể cả khi không có dữ liệu mới | Đủ nhanh để người dùng không thấy chậm, mà máy tính không phải làm việc thừa |
| 5 trạng thái | Số tình huống hệ thống phân biệt (mục 2.6) | Đủ để biết khi nào được bật, khi nào được cảnh báo, khi nào phải đứng yên vì thiếu dữ liệu |
| 50 lux | Dưới mức này coi là phòng tối, được phép bật đèn | Phòng buổi tối chỉ có đèn ngủ khoảng 5 đến 30 lux; phòng bật đèn trần khoảng 100 đến 300 lux |
| 400 lux, 10 phút | Đèn do hệ thống bật sẽ tự tắt khi phòng sáng trên 400 lux liên tục 10 phút | Ngưỡng tắt cao hơn nhiều ngưỡng bật, vì cảm biến đo cả ánh sáng của chính bóng đèn |
| 30 giây (sofa) | Ngồi sofa liên tục 30 giây mới bật quạt | Người chỉ đi ngang qua ghế không làm quạt bật |
| 30 giây (xác minh) | Sau khi ra cửa phải 30 giây không thấy ai mới coi là đi vắng | Tránh kết luận sai khi người ra rồi quay vào ngay |
| 0 đến 4095 | Số đo khí ga thô của MQ-2 | Xem giải thích bên dưới |
| 1800 và 1440 | Số đo ga từ 1800 trở lên thì báo động; xuống dưới 1440 (80% của 1800) mới hết báo động | Hai ngưỡng cách xa nhau để còi không bật tắt liên tục khi số đo dao động quanh một ngưỡng |

**Đơn vị lux.** Lux (lx) là đơn vị đo độ sáng chiếu lên một bề mặt. 1 lux là độ sáng khi ánh sáng 1 lumen chiếu đều
lên 1 m². Đồ án ước lượng độ sáng từ ảnh camera (mục 1.3.3). Để so sánh: phòng tối chỉ bật đèn ngủ khoảng 5 đến 30 lux, phòng
bật đèn trần khoảng 100 đến 300 lux, cạnh cửa sổ ban ngày từ 500 lux trở lên.

**Số đo khí ga 0 đến 4095.** Cảm biến MQ-2 xuất ra một điện áp: càng nhiều khí ga thì điện áp càng cao. ESP32-S3 đổi
điện áp này thành số bằng bộ ADC (bộ chuyển tương tự sang số) 12 bit, tức chia dải đo thành 2¹² = 4096 mức, đánh số
từ 0 đến 4095. Dải đo khoảng 0 đến 3,1 V, nên mỗi mức khoảng 3,1 V / 4096 ≈ 0,76 mV. Ví dụ số đo 1800 ứng với điện
áp khoảng 1800 / 4095 × 3,1 V ≈ 1,4 V. Đồ án dùng trực tiếp số này để so ngưỡng, chưa đổi ra đơn vị nồng độ ppm
(phần triệu) vì cần khí chuẩn để hiệu chuẩn.

**Viết gọn bằng ký hiệu (tham khảo).** Có thể viết 4 bước trên thành công thức ngắn:

- Bước 2: S(t) = F(S(t − Δt), P(t), d(t), τ)
- Bước 3 và 4: uk(t) = B(Gk(S(t), P(t), E(t), g(t), z(t), τ)), với k = 1 đến 5

| Ký hiệu | Đọc là | Ví dụ |
|---|---|---|
| t, Δt | Thời điểm đánh giá; khoảng cách giữa hai lần đánh giá (không quá 1 giây) | t = 19:00:00 |
| P(t) | Danh sách người camera thấy, mỗi người có số hiệu và vùng đang đứng | Người số 3 ở vùng sofa |
| d(t) | Trạng thái cửa: 0 là đóng, 1 là mở | d = 1 khi cửa mở |
| E(t) | Độ sáng, đơn vị lux | E = 20 lux |
| g(t) | Số đo khí ga thô, 0 đến 4095 | g = 1900 thì vượt ngưỡng 1800, báo động |
| z(t) | Thiết bị nào đang bật, lần bật tắt bằng tay gần nhất, giờ hiện tại | Đèn đang bật, 22:15 |
| τ | Các bộ đếm thời gian | Đã 25 giây không thấy ai |
| S(t) | Trạng thái hiện diện, 1 trong 5 trạng thái | Occupied (có người) |
| F | Cách chọn trạng thái, chính là máy trạng thái ở Hình 2.5 | |
| Gk | Luật của thiết bị thứ k: G1 đèn chính, G2 quạt phòng khách, G3 quạt theo chuyển động, G4 quạt hút, G5 còi | G1: có người và E < 50 lux thì bật |
| B | Bước kiểm tra an toàn (Bảng 2.6) | Chặn lệnh nếu thiết bị vừa đổi trạng thái chưa tới 10 giây |
| uk(t) | Lệnh cuối cùng gửi tới thiết bị k: bật, tắt hoặc giữ nguyên | u1 = bật đèn |

Mục tiêu của bài toán là chọn F, các luật Gk và bước kiểm tra B sao cho thiết bị bật tắt đúng với thực tế, không
kết luận nhà vắng khi thiếu dữ liệu, và rơ-le đóng cắt càng ít lần càng tốt.

## 2.2. Sơ đồ khối của hệ thống

Dựa trên các yêu cầu đã nêu, sơ đồ khối của hệ thống được xây dựng như sau:

![Hình 2.2. Sơ đồ khối tổng quát của hệ thống](hinh/hinh-so-do-khoi.png)

**Hình 2.2. Sơ đồ khối tổng quát của hệ thống**

**Hình này cho biết gì?** Hệ thống gồm những thiết bị nào, mỗi thiết bị nằm ở đâu và chúng gửi dữ liệu cho nhau theo
đường nào. Có thể hình dung đây là "bản đồ" của cả hệ thống.

**Đọc hình thế nào?**

1. **Cột bên trái** là các thiết bị đặt trong phòng: camera, ESP32-S3 (kèm cảm biến, còi, rơ-le), ổ cắm Tapo P100 và
   các tải (bốn quạt và khóa cửa).
2. **Khung nét đứt bên phải** là máy tính. Mọi phần mềm (khối AI, Hub, bộ nối ổ cắm, cơ sở dữ liệu, trang web) đều
   chạy trên máy tính này.
3. **Ở giữa máy tính là MQTT broker**, giống như một "bưu điện": khối nào cần gửi tin thì gửi tới broker, khối nào
   cần nhận thì đăng ký với broker. Các khối không gửi thẳng cho nhau.
4. **Chữ trên mũi tên** là cách hai bên nói chuyện (giao thức), giải thích ở bảng dưới.

Đường đi của dữ liệu theo một ví dụ: camera phát hình, khối AI đọc hình và thấy 1 người ở sofa, khối AI gửi tin lên
broker; Hub nhận tin, quyết định bật quạt, gửi lệnh lên broker; ESP32-S3 nhận lệnh và đóng rơ-le, quạt chạy.

**Vì sao làm như vậy?**

- Có "bưu điện" MQTT ở giữa thì thêm hoặc thay một thiết bị không phải sửa các khối khác. Khi chưa có camera hay
  ESP32-S3 thật, có thể dùng chương trình mô phỏng gửi tin giống hệt để thử Hub.
- Hình ảnh camera chỉ được xử lý trên máy tính trong nhà, không gửi ra Internet, nên giữ được riêng tư.
- Quạt dùng rơ-le thay vì ổ cắm Wi-Fi vì rẻ hơn, và ESP32-S3 tự bật được quạt hút khi rò ga kể cả lúc mất
  mạng.

**Các chữ và con số trong hình**

| Chữ / con số | Ý nghĩa |
|---|---|
| 4MP | Camera Tapo C222 có khoảng 4 triệu điểm ảnh (2560 × 1440) |
| RTSP | Giao thức khối AI dùng để lấy luồng hình từ camera |
| MQTT | Giao thức gửi tin qua broker, dùng giữa ESP32-S3, khối AI, Hub và bộ nối ổ cắm |
| KLAP | Giao thức có mã hóa mà ổ cắm Tapo P100 dùng để nhận lệnh bật/tắt |
| "đóng cắt qua rơ-le" | Các quạt và khóa cửa không nối mạng; ESP32-S3 bật tắt chúng qua rơ-le, chạy điện 12 V một chiều (DC) |
| i7-10610U | Vi xử lý Intel thế hệ 10 của máy tính: 4 nhân, 8 luồng, 1,8 GHz, không có card đồ họa rời |
| state, transition | Hai loại tin của khối AI: state gửi mỗi 1 giây (có mấy người, ở vùng nào); transition gửi khi có người đổi vùng |
| set / state | set là lệnh bật/tắt gửi tới ổ cắm; state là trạng thái ổ cắm báo về |
| HTTP API | Cách trang web Dashboard (trên máy tính hoặc điện thoại) lấy dữ liệu và gửi lệnh tới Hub |

Chức năng của từng khối:

- Khối camera: quan sát căn phòng và truyền hình ảnh về máy tính qua giao thức RTSP.
- Khối AI: đọc hình ảnh từ camera, phát hiện người, xác định khu vực của người (và tư thế, nhưng tư thế không
  được dùng để điều khiển) rồi gửi kết quả lên MQTT broker.
- Khối cảm biến (ESP32-S3): đo nhiệt độ, độ ẩm, nồng độ khí ga, đọc trạng thái cửa, phát hiện chuyển động, điều khiển còi,
  mô-đun rơ-le 4 kênh (quạt hút, quạt phòng khách, quạt bật tay, quạt theo chuyển động) và khóa cửa.
- Khối xử lý trung tâm (Hub): nhận toàn bộ dữ liệu, xác định trạng thái hiện diện, ra quyết định điều khiển,
  gửi lệnh đến thiết bị và lưu dữ liệu vào cơ sở dữ liệu.
- Khối điều khiển ổ cắm: nhận lệnh từ Hub và điều khiển ổ cắm Tapo P100 qua mạng nội bộ.
- Khối giao diện (Dashboard): hiển thị thông tin và nhận thao tác của người dùng.

Trong quá trình hoạt động, camera truyền hình ảnh về khối AI. Khối AI xử lý các khung hình và
mỗi giây gửi một tin lên MQTT broker cho biết trong hình có bao nhiêu người, mỗi người ở khu vực nào và độ sáng của phòng. Đồng thời ESP32-S3 cứ 10 giây gửi một tin chứa nhiệt độ, độ ẩm và cứ 2 giây gửi một tin chứa số đo khí ga. Hub nhận các tin này, xác định trạng
thái hiện diện của căn phòng, sau đó so sánh với các điều kiện điều khiển. Nếu thỏa mãn điều kiện thì Hub gửi
lệnh bật đến khối điều khiển ổ cắm hoặc đến ESP32-S3 (với các thiết bị nối qua rơ-le). Khi phát hiện cả nhà đã đi vắng mà thiết bị vẫn còn bật thì Hub gửi lệnh
bật còi đến ESP32-S3 và hiển thị cảnh báo trên giao diện. Khi số đo khí ga vượt ngưỡng, Hub bật còi và quạt hút.

Trong hệ thống, khối AI chỉ có nhiệm vụ quan sát và gửi kết quả, còn việc xác định trạng thái hiện diện và ra quyết định điều khiển do Hub thực hiện. Cách phân chia này được chọn vì để kết luận nhà vắng cần kết hợp
dữ liệu từ camera, cảm biến cửa và thời gian chờ. Ngoài ra khi chưa có camera thì có thể dùng chương trình mô
phỏng gửi tin thay cho khối AI để kiểm tra hoạt động của Hub.

## 2.3. Thiết kế phần cứng

### 2.3.1. Lựa chọn linh kiện

**Bảng 2.2. Danh mục linh kiện**

| STT | Linh kiện | Số lượng | Chức năng |
|---|---|---|---|
| 1 | Camera TP-Link Tapo C222 4MP | 1 | Quan sát phòng, phát luồng RTSP |
| 2 | Ổ cắm Wi-Fi Tapo P100 | 1 | Đóng cắt nguồn cho đèn chính |
| 3 | ESP32-S3 DevKitC-1 N16R8 (flash 16 MB, PSRAM 8 MB) | 1 | Vi điều khiển của nút cảm biến |
| 4 | SHT30 I2C dạng đầu dò | 1 | Đo nhiệt độ, độ ẩm |
| 5 | MC-38 loại NC | 1 | Phát hiện cửa mở/đóng |
| 6 | Mô-đun còi buzzer MH-FMD (thụ động, kích mức thấp) | 1 | Phát âm thanh cảnh báo |
| 7 | Cảm biến khí ga MQ-2 | 1 | Phát hiện rò ga (đọc giá trị tương tự qua GPIO4) |
| 8 | Mô-đun rơ-le 4 kênh 5V (jumper mức kích đặt ở H) | 1 | Đóng cắt quạt hút, quạt phòng khách, quạt bật tay và quạt theo chuyển động |
| 9 | Quạt DC 12 V (quạt phòng khách) | 1 | Tải nối kênh rơ-le 2, bật khi có người ngồi ở ghế đủ lâu |
| 10 | Quạt DC 12 V (quạt hút) | 1 | Tải nối kênh rơ-le 1, bật khi phát hiện rò ga |
| 11 | Quạt DC 12 V (quạt bật tay, quạt theo chuyển động) | 2 | Tải nối kênh rơ-le 3 và 4 |
| 11b | Cảm biến chuyển động HC-SR505 | 1 | Phát hiện chuyển động để bật quạt kênh 4 |
| 11c | Rơ-le đơn 5 V (kích mức cao) | 1 | Đóng cắt khóa cửa |
| 11d | Khóa chốt điện 12 V, kèm diode 1N4007 và điện trở 10 kΩ | 1 | Khóa cửa, mở từ trang web |
| 12 | Nguồn tổ ong 24 V DC, 300 W | 1 | Nguồn chung cho mô hình nhà |
| 13 | Mô-đun hạ áp LM2596 3 A (vào 4-35 V, ra 1-30 V) | 2 | Một mạch chỉnh ra 12 V cho quạt và khóa cửa, một mạch chỉnh ra 5 V cho cuộn rơ-le và HC-SR505 |
| 13b | Mô-đun hạ áp XL4016 8 A (vào 8-40 V, ra 1,25-36 V) | 1 | Chỉnh ra 3,3 V cấp thẳng cho ESP32-S3, cảm biến, còi và phần điều khiển rơ-le |
| 14 | Máy tính Intel Core i7-10610U, RAM 16 GB, không card đồ họa rời | 1 | Chạy Hub, AI, cơ sở dữ liệu |

### 2.3.2. Sơ đồ kết nối

Hình 2.3 thể hiện cách nối dây giữa ESP32-S3, các mô-đun và nguồn; Bảng 2.3 liệt kê chi tiết từng chân.

![Hình 2.3. Sơ đồ kết nối phần cứng](hinh/hinh-ket-noi-phan-cung.png)

**Hình 2.3. Sơ đồ kết nối phần cứng**

**Hình này cho biết gì?** Cách nối từng sợi dây giữa ESP32-S3, các mô-đun cảm biến, rơ-le, tải và nguồn điện. Đây là
hình dùng khi lắp mạch thật.

**Đọc hình thế nào?** Nên đọc theo hai đường riêng: đường điện (nuôi thiết bị) và đường tín hiệu (truyền dữ liệu).

1. **Đường điện, bắt đầu từ góc trên bên phải.** Nguồn tổ ong đổi điện lưới 220 V xoay chiều thành 24 V một chiều.
   Điện 24 V đi vào hai mạch hạ áp LM2596 và một mạch XL4016:
   - LM2596 #2 hạ xuống 5 V (dây cam), nuôi cuộn hút của rơ-le, rơ-le đơn và HC-SR505.
   - LM2596 #1 hạ xuống 12 V (dây đỏ sẫm), nuôi quạt và khóa cửa.
   - XL4016 hạ xuống 3,3 V (dây đỏ), cấp vào chân 3V3 của ESP32-S3 và nuôi các cảm biến, còi, phần điều khiển của
     rơ-le. Chân 5V của bo để trống (dấu ×).
2. **Đường tín hiệu, từ các mô-đun vào ESP32-S3.**
   - MQ-2 (khí ga) gửi một điện áp vào GPIO4.
   - MC-38 (cửa) báo cửa mở hay đóng qua GPIO6.
   - HC-SR505 (chuyển động) báo có người di chuyển qua GPIO7.
   - SHT30 (nhiệt độ, độ ẩm) dùng đường I2C: GPIO9 và GPIO10. Độ sáng lấy từ camera nên không có cảm biến ánh sáng.
3. **Đường tín hiệu, từ ESP32-S3 ra.**
   - GPIO5 điều khiển còi.
   - GPIO15 đến GPIO18 điều khiển 4 kênh rơ-le.
   - GPIO8 điều khiển rơ-le đơn của khóa cửa.
4. **Phần tải.** Khi một kênh rơ-le đóng, điện 12 V đi qua tiếp điểm của rơ-le tới quạt, làm quạt
   chạy. Rơ-le đơn làm tương tự với khóa cửa: có điện thì khóa mở.

**Cách đọc ký hiệu trong hình**

- Màu dây: đỏ là 3,3 V, cam là 5 V, đen là GND, đỏ sẫm là +12 V, xanh đậm là 0 V của phần tải. GND (mát) là mức 0 V
  của phần điều khiển. Các dây tín hiệu có màu riêng để dễ lần theo.
- Chấm tròn đặc ở chỗ hai dây gặp nhau là có nối. Hai dây cắt nhau mà không có chấm là không nối.
- Dấu "×" ở một chân (DO của MQ-2, chân 5V của ESP32-S3) nghĩa là chân đó để trống.

**Vì sao làm như vậy?**

- Chân của ESP32-S3 chỉ chịu được tối đa 3,3 V. Vì vậy mọi mô-đun gửi tín hiệu vào ESP32-S3 đều được nuôi bằng 3,3 V.
  Riêng HC-SR505 nuôi bằng 5 V vì chân OUT của nó chỉ ra 3,3 V.
  Nếu nuôi bằng 5 V, tín hiệu có thể làm hỏng chân ESP32-S3, hoặc còi và rơ-le không tắt được.
- MQ-2 nối vào GPIO4 vì chân này thuộc bộ ADC1 (kênh ADC1_CH3), vẫn đọc được điện áp khi Wi-Fi đang bật.
- Các chân được chọn tránh chân strapping, chân USB và các chân flash, PSRAM octal đã bị chiếm trên bản N16R8.
- Quạt và khóa cửa chạy điện 12 V, tách riêng khỏi mạch điều khiển qua tiếp điểm rơ-le. Như vậy dòng điện lớn của tải
  không đi qua bo ESP32-S3, và điện áp thấp nên an toàn khi làm mô hình.
- Một nguồn 24 V cộng hai mạch hạ áp giúp cả mô hình chỉ cần cắm vào một ổ điện.

**Các con số trong hình**

Đơn vị dùng: V (vôn) đo điện áp; A (ampe) đo dòng điện; mA là 1/1000 A; W (oát) đo công suất. Công suất bằng điện
áp nhân dòng điện: W = V × A.

| Con số | Ý nghĩa | Vì sao chọn |
|---|---|---|
| 24 V, 300 W | Điện áp và công suất của nguồn tổ ong. Nguồn cho dòng tối đa 300 W / 24 V = 12,5 A | Dư nhiều so với nhu cầu của mô hình |
| 4 đến 35 V, 1 đến 30 V, 3 A | LM2596 nhận điện vào 4 đến 35 V, cho ra 1 đến 30 V (chỉnh bằng biến trở), dòng ra tối đa 3 A | Nhận được 24 V và chỉnh ra được cả 5 V lẫn 12 V |
| 5 V | Nuôi cuộn hút rơ-le (chân JD-VCC), rơ-le đơn và HC-SR505 | 5 cuộn rơ-le khoảng 5 × 70 = 350 mA, nhỏ hơn nhiều 3 A |
| 12 V | Nuôi quạt và khóa cửa qua tiếp điểm rơ-le | Điện áp phổ biến của quạt DC và khóa chốt điện |
| 10 kΩ | Điện trở nối IN của rơ-le đơn xuống GND | Giữ rơ-le tắt khi chân GPIO8 còn thả nổi lúc khởi động |
| 3,3 V | Điện áp làm việc của ESP32-S3, do XL4016 cấp thẳng vào chân 3V3 | ESP32-S3 khi phát Wi-Fi dùng tới khoảng 350 mA (đỉnh tới 500 mA) cộng 150 mA của MQ-2; bộ ổn áp trên bo bị sụt áp ở mức này, XL4016 (8 A) dư nhiều. Chân ESP32-S3 chịu tối đa 3,3 V |
| 150 mA | Dòng của sợi đốt bên trong MQ-2 | Là tải lớn nhất trên đường 3,3 V |
| GPIO18, 17, 16, 15... | Số hiệu chân của chip ESP32-S3 (GPIO là chân vào/ra đa năng), không phải thứ tự chân trên bo | Tránh chân strapping (GPIO0, 3, 45, 46), chân của flash và PSRAM octal (GPIO26 đến 37) và chân USB (GPIO19, 20) |
| 0x44 | Địa chỉ I2C của SHT30, viết dạng thập lục phân (bằng 68) | Địa chỉ mặc định của cảm biến (chân ADDR bỏ trống) |

**Hai chi tiết dễ nhầm khi lắp rơ-le**

- Mỗi kênh rơ-le có chân điều khiển IN và hai tiếp điểm COM (chân chung) và NO (thường hở). Khi IN ở mức cao
  (3,3 V) thì rơ-le hút, COM nối với NO. Ở đây COM1 đến COM4 cùng nối +12 V; NO1 đến NO4 nối cực + của quạt hút, quạt
  phòng khách, quạt bật tay, quạt theo chuyển động; cực − của tải về 0 V của nguồn 12 V. Rơ-le đơn của khóa cửa nối tương tự.
- Phải tháo jumper JD-VCC trên mô-đun rơ-le. Khi đó phần điều khiển (chân VCC) được nuôi 3,3 V, còn cuộn hút (chân
  JD-VCC) được nuôi 5 V. Nếu để jumper, phần điều khiển chạy 5 V và mức 3,3 V của ESP32-S3 không tắt hẳn được rơ-le.

**Bảng 2.3. Sơ đồ nối chân ESP32-S3**

| Linh kiện | Chân linh kiện | Chân ESP32-S3 |
|---|---|---|
| SHT30 | VCC | 3V3 (đường 3,3 V của XL4016) |
| SHT30 | GND | GND |
| SHT30 | SDA, SCL | GPIO9, GPIO10 (I2C) |
| MC-38 | Dây 1 | GPIO6 (kéo lên bên trong) |
| MC-38 | Dây 2 | GND |
| Mô-đun buzzer | VCC | 3V3 |
| Mô-đun buzzer | GND | GND |
| Mô-đun buzzer | I/O | GPIO5 |
| MQ-2 | VCC | 3V3 |
| MQ-2 | GND | GND |
| MQ-2 | AO | GPIO4 (chân DO để trống) |
| HC-SR505 | VCC | 5 V từ LM2596 #2 |
| HC-SR505 | GND | GND |
| HC-SR505 | OUT | GPIO7 (kéo xuống bên trong) |
| Rơ-le đơn (khóa cửa) | VCC, GND | 5 V từ LM2596 #2, GND |
| Rơ-le đơn (khóa cửa) | IN | GPIO8 (thêm điện trở 10 kΩ từ IN xuống GND) |
| Tiếp điểm rơ-le đơn | COM, NO | OUT+ của LM2596 #1 (12 V); cực + của khóa (cực − về OUT−, diode 1N4007 song song khóa) |
| Mô-đun rơ-le 4 kênh | VCC, GND | 3V3, GND |
| Mô-đun rơ-le 4 kênh | JD-VCC (đã bỏ jumper) | 5 V từ LM2596 #2 |
| Mô-đun rơ-le 4 kênh | IN1, IN2, IN3, IN4 | GPIO18, GPIO17, GPIO16, GPIO15 |
| Tiếp điểm rơ-le kênh 1, 2, 3, 4 | COM | OUT+ của LM2596 #1 (12 V) |
| Tiếp điểm rơ-le kênh 1, 2, 3, 4 | NO | Cực + của quạt hút, quạt phòng khách, quạt bật tay, quạt theo chuyển động (cực − của tải về OUT− của LM2596 #1) |
| LM2596 #2 (5 V) | OUT+, OUT− | JD-VCC của rơ-le 4 kênh, VCC của rơ-le đơn và HC-SR505; GND |
| XL4016 (3,3 V) | OUT+, OUT− | Chân 3V3 của ESP32-S3 (chân 5V của bo để trống); GND |
| LM2596 #1, #2, XL4016 | IN+, IN− | +24 V, 0 V của nguồn tổ ong |

Giải thích sơ đồ kết nối:

- SHT30 nối đường I2C (GPIO9 là SDA, GPIO10 là SCL). Không có cảm biến ánh sáng: độ sáng lấy từ camera (mục 1.3.3).
- Cảm biến cửa MC-38 nối giữa GPIO6 và GND, chân GPIO6 được cấu hình điện trở kéo lên. Khi cửa đóng chân
  GPIO6 ở mức thấp, khi cửa mở chân GPIO6 ở mức cao. Với cách nối này nếu dây cảm biến bị đứt thì hệ thống
  hiểu là cửa đang mở.
- Mô-đun còi được cấp nguồn 3,3 V, chân I/O nối thẳng GPIO5. ESP32-S3 phát xung PWM 2,7 kHz để còi kêu và giữ mức
  cao để tắt còi (mô-đun kích mức thấp).
- MQ-2 được cấp nguồn 3,3 V nên chân AO không vượt quá 3,3 V và nối thẳng vào GPIO4. GPIO4 thuộc
  bộ ADC1 nên vẫn đọc được khi bật Wi-Fi.
- Mô-đun rơ-le kích ở mức cao (jumper đặt ở H: chân IN ở mức cao thì rơ-le đóng). Khi khởi động, ESP32-S3 đặt mức tắt cho các chân
  này trước khi chuyển sang chế độ xuất để không làm rơ-le đóng nhầm.
- Bốn kênh rơ-le có vai trò: kênh 1 (`relay1`) là quạt hút, kênh 2 (`fan`) là quạt phòng khách, kênh 3
  (`relay3`) là quạt bật bằng tay, kênh 4 (`relay4`) là quạt tự bật khi HC-SR505 thấy chuyển động.
- Khóa cửa dùng rơ-le đơn riêng (`lock`), chỉ mở bằng tay từ trang web và tự ngắt sau 3 giây.
- Trong mô hình nhà, các tải là quạt và khóa cửa DC 12 V lấy điện từ LM2596 #1. Chân COM nối 12 V, chân NO nối cực +
  của tải, cực − của tải về 0 V.

Lưu ý an toàn: quạt hút thông thường có thể phát tia lửa ở cổng đóng cắt hoặc chổi than trong lúc đang có ga
rò rỉ. Chỉ nên coi cách bật quạt hút khi rò ga trong đồ án là minh họa; lắp đặt thực tế cần quạt chống nổ hoặc
van cắt ga, và không thay thế thiết bị báo rò ga chuyên dụng.

Camera được gắn ở góc trần của căn phòng để quan sát được toàn bộ phòng.

### 2.3.3. Nguồn cấp

Toàn bộ mô hình dùng một nguồn tổ ong 24 V DC (300 W), hai mô-đun hạ áp LM2596 và một mô-đun hạ áp XL4016:

- LM2596 #1 chỉnh ra 12 V, cấp cho bốn quạt và khóa cửa qua tiếp điểm rơ-le.
- LM2596 #2 chỉnh ra 5 V, cấp cho chân JD-VCC của mô-đun rơ-le, rơ-le đơn và HC-SR505.
- XL4016 chỉnh ra 3,3 V, cấp thẳng vào chân 3V3 của ESP32-S3 và nuôi cảm biến, còi, phần điều khiển rơ-le.

Lý do thêm XL4016: bản đầu cấp 5 V vào chân 5V của bo, bo tự hạ xuống 3,3 V. Khi lắp thật, lúc ESP32-S3 phát Wi-Fi
cùng với sợi đốt MQ-2 và các mô-đun khác, đường 3,3 V bị sụt áp. Cấp thẳng 3,3 V từ XL4016 bỏ qua bộ ổn áp trên bo.
Cáp USB vẫn cắm được cùng lúc (nạp firmware, cầu USB khi mất MQTT): bộ ổn áp trên bo chỉ đẩy dòng ra, không hút dòng,
nên hai nguồn 3,3 V không đánh nhau.

Ước tính công suất: phía 3,3 V dưới 1 A (khoảng 3 W), phía 5 V dưới 0,5 A, phía 12 V gồm 4 quạt nhỏ, mỗi quạt thường
dưới 0,3 A, và khóa cửa tối đa khoảng 1 A trong 3 giây mỗi lần mở, tổng lớn nhất khoảng 2,2 A (26 W). Dòng của khóa cần đối chiếu với loại khóa mua được. Các mức này nằm trong định mức của LM2596 (3 A), XL4016 (8 A) và rất nhỏ so với 300 W của nguồn, nên
nguồn và mạch hạ áp còn dư công suất.

Phải chỉnh điện áp ra của các mô-đun hạ áp bằng đồng hồ đo trước khi nối tải, vì mô-đun mới có thể đang ở mức ra
bất kỳ (tới gần 24 V), nối vào chân 3V3 sẽ làm hỏng ESP32-S3 và các cảm biến. XL4016 chỉnh đúng 3,3 V, không vượt
3,6 V. Các mô-đun không cách ly nên 0 V của nguồn 24 V, 0 V của
đường 12 V và GND của ESP32-S3 là chung một điểm.

## 2.4. Thiết kế giao thức truyền dữ liệu

Các khối trong hệ thống trao đổi dữ liệu qua MQTT. Dữ liệu trong mỗi tin có định dạng JSON. Các chủ đề được quy
định như sau:

**Bảng 2.4. Các chủ đề MQTT của hệ thống**

| Chủ đề | Chiều | Tần suất | Nội dung |
|---|---|---|---|
| `home/sensor/esp1/env` | ESP32-S3 → Hub | 10 giây | `ts`, `temp_c`, `humidity` |
| `home/sensor/esp1/gas` | ESP32-S3 → Hub | 2 giây (sau 60 giây sấy nóng) | `ts`, `raw` (ADC thô 0 đến 4095) |
| `home/sensor/esp1/door` | ESP32-S3 → Hub | khi đổi, retained | `ts`, `open` |
| `home/sensor/esp1/status` | ESP32-S3 → Hub | retained, LWT | `ts`, `online` |
| `home/sensor/esp1/buzzer/set` | Hub → ESP32-S3 | khi cần | `ts`, `on` |
| `home/sensor/config` | Hub → ESP32-S3 | khi đổi cài đặt, retained | `ts`, `env_sec`, `temp_offset`, `hum_offset`, `lux_scale`, `gas_alarm` |
| `home/device/{id}/set` | Hub → bộ nối P100 hoặc ESP32-S3 | khi cần | `ts`, `on`, `source` |
| `home/device/{id}/state` | bộ nối P100 hoặc ESP32-S3 → Hub | khi đổi, retained | `ts`, `on` |
| `home/ai/livingroom/state` | AI → Hub | 1 lần/giây | `ts`, `seq`, `camera_ok`, danh sách người |
| `home/ai/livingroom/transition` | AI → Hub | khi có | người nào đi từ vùng nào sang vùng nào |
| `home/ai/status` | AI → Hub | retained, LWT | `ts`, `online` |
| `home/alert/{id}` | Hub → mọi nơi | khi cảnh báo | mã cảnh báo, mức, thiết bị đang bật |

Mã thiết bị `{id}` gồm: `light` (đèn chính, ổ cắm P100) 4 kênh rơ-le của ESP32-S3 là `relay1` (quạt hút), `fan` (quạt
phòng khách), `relay3` (quạt bật tay), `relay4` (quạt theo chuyển động), và rơ-le đơn `lock` (khóa cửa, `on` là mở). Với các rơ-le, ESP32-S3 nhận lệnh `set` và tự báo `state`, không đi qua
bộ nối P100.

Tất cả các tin đều có trường `ts` là thời điểm gửi tin theo giờ UTC. Tọa độ của người trong tin của khối AI
được chuẩn hóa về khoảng từ 0 đến 1 để không phụ thuộc vào độ phân giải của camera.

Ví dụ một tin môi trường do ESP32-S3 gửi:

```json
{"ts": "2026-11-21T11:28:44Z", "temp_c": 28.0, "humidity": 60.0}
```

## 2.5. Thiết kế khối AI

Quá trình xử lý của khối AI được thực hiện theo các bước sau:

![Hình 2.4. Lưu đồ thuật toán của khối AI](hinh/hinh-luu-do-ai.png)

**Hình 2.4. Lưu đồ thuật toán của khối AI**

**Hình này cho biết gì?** Khối AI làm gì với mỗi khung hình camera gửi về, từ lúc đọc ảnh tới lúc gửi kết quả cho
Hub.

**Quy ước hình khối** (dùng cho mọi lưu đồ trong đồ án): hình chữ nhật bo tròn là bắt đầu hoặc kết thúc; hình chữ
nhật là một bước xử lý; hình bình hành là đọc dữ liệu vào hoặc gửi dữ liệu ra; hình thoi là một câu hỏi, có hai
nhánh "Có" và "Không".

**Đọc hình thế nào?** Đi từ trên xuống, mỗi vòng xử lý một khung hình:

1. **Đọc khung hình** từ camera. Nếu không đọc được (camera lỗi, mất mạng), khối AI báo cho Hub biết camera đang
   lỗi, chờ 2 giây rồi mở lại camera.
2. **Tìm người:** mô hình YOLO-pose tìm mọi người trong ảnh. Với mỗi người, mô hình vẽ một hộp bao quanh người và
   chỉ ra 17 khớp xương (vai, khuỷu tay, đầu gối...).
3. **Theo dõi:** gán cho mỗi người một số hiệu và giữ số hiệu đó qua các khung, để biết "người số 3 ở khung này
   chính là người số 3 ở khung trước".
4. **Xác định tư thế:** đứng, ngồi, nằm hay đang di chuyển.
5. **Xác định vùng:** người đang ở vùng nào trong các vùng người dùng đã vẽ (phòng khách, sofa, cửa, lối sang khu
   khác).
6. **Gửi tin:** nếu có người vừa đổi vùng thì gửi tin transition; cứ đủ 1 giây thì gửi tin state (tổng hợp). Sau đó
   quay lại bước 1.

**Vì sao làm như vậy?**

- Cần theo dõi số hiệu vì Hub phải biết chính người vừa ra cửa có quay lại hay không.
- Tư thế và vùng không lấy theo một khung duy nhất mà phải ổn định qua nhiều khung. Nhờ vậy một khung nhận sai
  không làm kết quả nhảy lung tung.
- Tin state được gửi đều 1 giây một lần kể cả khi không có gì thay đổi. Nếu Hub không còn nhận được tin này nữa thì
  biết ngay khối AI đã dừng.

**Các con số trong hình**

| Con số | Ý nghĩa | Vì sao chọn |
|---|---|---|
| 4 khung/giây | Mỗi 0,25 giây xử lý 1 khung hình | Đủ để theo kịp người đi lại trong phòng, mà vẫn chạy được trên CPU không có card đồ họa |
| 2 giây | Chờ trước khi mở lại camera bị lỗi | Không thử lại dồn dập khi camera đang khởi động lại |
| 640 × 640 | Kích thước ảnh (điểm ảnh) đưa vào mô hình | Kích thước chuẩn của YOLO-pose; ảnh to hơn chạy chậm hơn |
| 17 khớp | Số khớp xương của mỗi người theo chuẩn COCO: mũi, 2 mắt, 2 tai, 2 vai, 2 khuỷu tay, 2 cổ tay, 2 hông, 2 đầu gối, 2 cổ chân | Chuẩn sẵn có của mô hình |
| 0,3 | Độ tin cậy tối thiểu (thang 0 đến 1); dưới 0,3 thì bỏ | Camera nhìn từ trên cao xuống, người ngồi hoặc nằm thường chỉ đạt 0,3 đến 0,5 nên không đặt cao hơn |
| IoU 0,5 | Hai hộp chồng nhau hơn 0,5 thì coi là cùng một người, bỏ bớt một hộp | Tránh đếm 1 người thành 2 |
| IoU 0,2 | Hộp ở khung mới chồng với hộp ở khung trước từ 0,2 trở lên thì giữ cùng số hiệu | Người di chuyển giữa hai khung nên hộp không trùng khít |
| 8 khung (khoảng 2 giây) | Mất dấu quá 8 khung thì xóa người đó; tư thế chọn theo đa số trong 8 khung gần nhất | Một khung sai không làm mất người hay đổi tư thế |
| 6 khung (khoảng 1,5 giây) | Ở vùng mới đủ 6 khung liên tiếp mới tính là đã đổi vùng | Người đứng ở mép vùng không làm vùng nhảy qua lại |
| 1 giây | Chu kỳ gửi tin state | Hub cập nhật đủ nhanh và phát hiện được khối AI bị dừng |

IoU (Intersection over Union) là tỉ số giữa phần chồng nhau và phần gộp lại của hai hộp: 0 là không chồng nhau, 1 là
trùng khít.

Chi tiết từng bước:

- Bước 1 - Phát hiện người: khung hình được đưa vào mô hình ước lượng tư thế, kết quả là hộp bao và 17 khớp của
  từng người. Những kết quả có độ tin cậy nhỏ hơn 0,3 bị loại bỏ.
- Bước 2 - Theo dõi: mỗi người được gán một số thứ tự. Số thứ tự này được giữ qua các khung hình bằng cách so
  sánh độ chồng lấp của hộp bao giữa hai khung hình liên tiếp.
- Bước 3 - Xác định tư thế: tư thế được chia thành 4 loại là đứng, ngồi, nằm và di chuyển. Tư thế di chuyển
  được xác định dựa vào tốc độ dịch chuyển của tâm hộp bao. Ba tư thế còn lại được xác định dựa vào vị trí các
  khớp. Kết quả được lấy theo đa số trong 8 khung hình gần nhất để tránh bị thay đổi liên tục. Tư thế vẫn được
  tính và gửi đi nhưng hiện không dùng trong luật điều khiển nào, và không hiển thị trên giao diện (ảnh camera chỉ
  vẽ hộp bao, số hiệu và khu vực; khung xương mặc định tắt, bật bằng tham số `--skeleton`).
- Bước 4 - Xác định khu vực: căn phòng được chia thành 4 khu vực bằng các đa giác do người dùng vẽ trên giao
  diện, gồm: `livingroom` (phòng khách), `sofa` (vùng ghế sofa), `door` (cửa chính), `other_exit` (lối sang khu
  khác). Với người đang đứng thì lấy điểm chân để xét, với người đang ngồi hoặc nằm thì lấy tâm hộp bao.
- Bước 5 - Gửi tin: mỗi giây khối AI gửi một tin trạng thái. Khi một người chuyển sang khu vực khác và ở khu
  vực mới đủ 6 khung hình thì khối AI gửi thêm một tin chuyển vùng.

## 2.6. Thiết kế khối xác định trạng thái hiện diện

Trạng thái hiện diện của căn phòng được mô tả bằng một máy trạng thái gồm 5 trạng thái:

**Bảng 2.5. Năm trạng thái hiện diện**

| Trạng thái | Ý nghĩa | Điều kiện |
|---|---|---|
| `Occupied` | Có người trong phòng | Có người ở vùng phòng khách hoặc vùng ghế sofa |
| `OtherArea` | Người ở khu khác | Không có người trong phòng và chưa có bằng chứng rời nhà |
| `ExitPending` | Đang chờ xác minh đi vắng | Có bằng chứng rời nhà, hết người, chưa đủ 30 giây |
| `AwayConfirmed` | Đã xác nhận đi vắng | Đủ 30 giây liên tục sau bằng chứng rời nhà |
| `Unknown` | Chưa rõ | Khối AI dừng, camera lỗi hoặc dữ liệu quá 10 giây chưa cập nhật |

Sơ đồ chuyển trạng thái:

![Hình 2.5. Sơ đồ chuyển trạng thái hiện diện](hinh/hinh-may-trang-thai.png)

**Hình 2.5. Sơ đồ chuyển trạng thái hiện diện**

**Hình này cho biết gì?** Căn phòng luôn ở đúng 1 trong 5 trạng thái, và hình chỉ ra khi nào thì chuyển từ trạng
thái này sang trạng thái khác. Mỗi khung bo tròn là một trạng thái; mỗi mũi tên là một lần chuyển, chữ trên mũi tên
là điều kiện để chuyển.

**Đọc hình thế nào?** Theo câu chuyện một người rời nhà:

1. Người đang ngồi trong phòng: **Occupied** (có người).
2. Người đi sang bếp, camera không còn thấy ai, cửa chính không mở: **OtherArea** (người ở khu khác trong nhà).
3. Nếu thay vào đó người đi ra cửa chính (cảm biến cửa báo mở, hoặc AI thấy người đi về phía cửa) rồi camera không
   còn thấy ai: **ExitPending** (đang chờ xác minh).
4. Không thấy ai liên tục 30 giây: **AwayConfirmed** (đã đi vắng). Nếu người quay lại trước 30 giây thì về lại
   Occupied.
5. Bất cứ lúc nào camera hay khối AI bị lỗi: **Unknown** (không đủ dữ liệu). Mũi tên nét đứt màu đỏ "mất dữ liệu"
   đại diện cho việc này.

**Vì sao làm như vậy?**

- Có bước chờ ExitPending vì nhiều khi người chỉ ra cửa lấy đồ rồi vào lại ngay; không nên báo "đi vắng" quá sớm.
- Tách OtherArea khỏi AwayConfirmed để người sang bếp hay phòng ngủ không bị coi là đã ra khỏi nhà.
- Có trạng thái Unknown để khi camera hỏng, hệ thống nói "không biết" thay vì kết luận sai là nhà vắng rồi bật còi.
  Đây là yêu cầu an toàn quan trọng nhất của khối này.

**Các con số trong hình**

| Con số | Ý nghĩa | Vì sao chọn |
|---|---|---|
| 10 giây (dữ liệu cũ) | Quá 10 giây không nhận được tin state từ khối AI thì chuyển sang Unknown | Khối AI gửi 1 tin mỗi giây, mất liền khoảng 10 tin chắc chắn là có lỗi |
| 10 giây (chờ khi hết người) | Camera bỏ sót người đang ngồi 1 đến 2 khung thì phòng vẫn được giữ Occupied thêm tối đa 10 giây; nếu có bằng chứng ra cửa thì không chờ | Tránh đổi trạng thái chỉ vì camera nhận sót thoáng qua |
| 30 giây (xác minh) | ExitPending kéo dài liên tục 30 giây mới thành AwayConfirmed | Đủ để người ra cửa rồi quay vào lấy đồ mà không bị cảnh báo nhầm |
| 60 giây (giữ AwayConfirmed) | Đang AwayConfirmed mà mất dữ liệu không quá 60 giây, khi có dữ liệu lại và vẫn không có người thì quay thẳng về AwayConfirmed | Không phải xác minh lại 30 giây chỉ vì mất tín hiệu ngắn |

Chi tiết từng lần chuyển trạng thái:

- Khi có người ở khu vực phòng khách hoặc vùng ghế sofa thì trạng thái là `Occupied`.
- Khi không còn người trong phòng và chưa có bằng chứng người rời khỏi nhà thì trạng thái là `OtherArea`.
- Bằng chứng người rời khỏi nhà gồm 2 trường hợp: khối AI báo có người đi ra theo hướng cửa chính, hoặc cảm
  biến MC-38 báo cửa mở. Khi có bằng chứng và trong hình không còn người thì trạng thái chuyển sang
  `ExitPending`.
- Sau 30 giây liên tục ở `ExitPending` thì chuyển sang `AwayConfirmed`. Nếu trong thời gian này có người xuất
  hiện lại thì quay về `Occupied`.
- Khi khối AI ngừng hoạt động, camera lỗi hoặc quá 10 giây không có dữ liệu mới thì trạng thái là `Unknown`.
  Ở trạng thái này hệ thống không kết luận nhà vắng.

Để hạn chế ảnh hưởng khi camera bỏ sót người trong một vài khung hình, hệ thống tạm giữ trạng thái `Occupied`
trong khoảng 10 giây sau khi không còn phát hiện người.

## 2.7. Thiết kế khối tự động điều khiển

Hub điều khiển 2 thiết bị tự động: đèn chính (`light`, ổ cắm P100) và quạt phòng khách (`fan`, kênh rơ-le 2). Hub không
tự điều khiển kênh rơ-le 1, 3, 4 và khóa cửa, trừ kênh 1 (quạt hút) được bật khi rò ga (mục 2.8). Kênh 4 do ESP32-S3 tự
bật theo cảm biến chuyển động. Hình 2.6 là lưu đồ xử lý chung của Hub: mỗi khi có tin MQTT mới hoặc đến nhịp 1 giây, Hub
cập nhật dữ liệu, tính lại trạng thái hiện diện, áp dụng các luật điều khiển và luật cảnh báo.

![Hình 2.6. Lưu đồ xử lý chung của Hub](hinh/hinh-luu-do-hub.png)

**Hình 2.6. Lưu đồ xử lý chung của Hub**

**Hình này cho biết gì?** Hub là "bộ não" của hệ thống. Hình cho thấy Hub làm những việc gì, theo thứ tự nào, mỗi
lần có dữ liệu mới.

**Đọc hình thế nào?**

1. Hub khởi động, kết nối tới MQTT broker và đăng ký nhận mọi tin có chủ đề bắt đầu bằng `home/` (ký hiệu `home/#`,
   dấu # nghĩa là "mọi thứ phía sau").
2. Hub chờ một trong hai sự kiện: có tin mới, hoặc đã trôi qua 1 giây.
3. Nếu có tin mới: kiểm tra tin có đúng định dạng không. Tin sai (thiếu trường, sai kiểu dữ liệu) bị bỏ và ghi lỗi;
   tin đúng được cập nhật vào dữ liệu hiện tại và lưu vào cơ sở dữ liệu. Nếu chỉ là nhịp 1 giây thì bỏ qua bước này.
4. Tính trạng thái hiện diện (Hình 2.5).
5. Chạy các luật điều khiển đèn, quạt phòng khách (Hình 2.7 và 2.8a); mỗi lệnh phải qua các lớp bảo vệ ở Bảng 2.6.
6. Chạy các luật cảnh báo (Hình 2.9).
7. Gửi các lệnh lên MQTT, rồi quay lại bước 2.

**Vì sao làm như vậy?**

- Mọi quyết định đi qua đúng một vòng lặp với thứ tự cố định, nên cùng một dữ liệu luôn cho cùng một kết quả, dễ
  kiểm thử.
- Cần nhịp 1 giây vì nhiều điều kiện là điều kiện thời gian, như "ngồi đủ 30 giây" hay "đi vắng đủ 2 phút". Các điều
  kiện này có thể trở thành đúng khi thời gian trôi qua mà không có tin mới nào.
- Tin sai bị bỏ ngay từ đầu để dữ liệu lỗi không ảnh hưởng tới các luật phía sau, và không làm Hub dừng.

Các luật tự động như sau (các ngưỡng và thời gian sửa được trên trang cài đặt):

**Đèn chính**

- Ban ngày: bật đèn khi trạng thái là `Occupied` và cường độ ánh sáng nhỏ hơn 50 lux. Tắt đèn khi đèn do chính
  hệ thống bật và cường độ ánh sáng giữ từ 400 lux trở lên liên tục 10 phút (trời đã đủ sáng). Đèn do người dùng
  bật bằng tay không bị tắt theo điều kiện này.
- Chế độ đêm (mặc định từ 22 giờ đến 6 giờ theo giờ của máy chạy Hub, chỉnh được theo giờ nguyên; đặt hai
  giá trị bằng nhau là tắt chế độ đêm): hệ thống không tự bật đèn chính. Nếu đèn đang bật và có người ở vùng ghế
  sofa thì đèn tự tắt.

Lưu đồ luật điều khiển đèn chính được thể hiện ở Hình 2.7.

![Hình 2.7. Lưu đồ luật điều khiển đèn chính](hinh/hinh-luu-do-den.png)

**Hình 2.7. Lưu đồ luật điều khiển đèn chính**

**Hình này cho biết gì?** Cách Hub quyết định bật hay tắt đèn chính (đèn cắm qua ổ P100). Hub đi qua lưu đồ này mỗi
lần đánh giá, tức ít nhất 1 lần mỗi giây.

**Đọc hình thế nào?** Câu hỏi đầu tiên là "đèn đang bật chưa?", sau đó tách làm hai nhánh:

1. **Nhánh trái, đèn đang tắt.** Đèn chỉ được bật khi trả lời "Có" cho cả 4 câu hỏi, theo thứ tự:
   - Phòng có người (Occupied)?
   - Không phải giờ đêm?
   - Phòng tối (dưới 50 lux)?
   - Lệnh bật qua được các lớp bảo vệ?

   Chỉ cần một câu "Không" là dừng, không làm gì.
2. **Nhánh phải, đèn đang bật.** Đèn bị tắt trong một trong hai trường hợp:
   - Đèn do hệ thống tự bật, và phòng đã sáng từ 400 lux trở lên liên tục 10 phút (trời đã sáng).
   - Đang giờ đêm và có người ngồi ở sofa.

   Ngoài hai trường hợp này, đèn giữ nguyên.

**Vì sao làm như vậy?**

- Các câu hỏi xếp từ quan trọng nhất (có người không) tới chi tiết nhất. Khi đèn không bật, lý do hiện cho người
  dùng luôn là lý do chính.
- Ban đêm không bật đèn chính vì gây chói; người dùng cần sáng thì bật bằng tay.
- Hệ thống chủ yếu tự bật, ít khi tự tắt. Tắt nhầm đèn khi người đang ở trong phòng khó chịu hơn nhiều so với để đèn
  sáng thêm một lúc.
- Chỉ tắt đèn "do hệ thống bật": đèn người dùng tự bật thì hệ thống không tắt theo điều kiện trời sáng.

**Các con số trong hình**

| Con số | Ý nghĩa | Vì sao chọn |
|---|---|---|
| E | Độ sáng của phòng, đơn vị lux, ước lượng từ ảnh camera (mục 1.3.3) | |
| 50 lux | Dưới mức này là "phòng tối", được phép bật đèn | Phòng buổi tối không bật đèn trần chỉ khoảng 5 đến 30 lux |
| 400 lux, 10 phút | Sáng từ 400 lux trở lên liên tục 10 phút thì coi là trời đã sáng, tắt đèn | Cảm biến đo cả ánh sáng của chính bóng đèn. Đèn bật thì phòng chỉ khoảng 100 đến 300 lux, chưa tới 400 lux, nên đèn không tự tắt ngay sau khi bật. 10 phút bỏ qua thay đổi thoáng qua như mây che hay người đi qua cảm biến |
| 22 giờ đến 6 giờ | Khung giờ đêm mặc định, theo giờ của máy chạy Hub | Giờ ngủ thông thường; chỉnh được trên trang cài đặt |
| Bảng 2.6 | Các lớp bảo vệ: 3 giây giữa hai lệnh tới cùng thiết bị; giữ trạng thái ít nhất 10 giây; nghỉ 60 giây giữa hai lệnh tự động; tối đa 6 lần đổi tự động mỗi giờ (vượt thì khóa 1 giờ); không tự động trong 30 giây đầu sau khi khởi động; nhường 30 phút sau mỗi lệnh tay | Thiết bị không bị bật tắt dồn dập dù luật hay dữ liệu có sai |

**Quạt phòng khách**

- Bật quạt khi: trạng thái là `Occupied` và có người ở vùng ghế sofa liên tục từ 30 giây trở lên.
- Tắt quạt khi vùng ghế sofa trống liên tục từ 2 phút. Khi camera mất dữ liệu (trạng thái `Unknown`) thì giữ
  nguyên trạng thái quạt.
- Luật này không xét tư thế và không xét nhiệt độ. Luật bật quạt cũ (người nằm nghỉ và nhiệt độ từ 28 °C trở lên) và
  việc để phần học thói quen quyết định bật quạt đã được bỏ.

**Quạt theo chuyển động (kênh rơ-le 4)**

- Luật này chạy ngay trên ESP32-S3, không qua Hub. Bật quạt khi cảm biến HC-SR505 thấy chuyển động, tắt khi đã 60 giây
  không còn chuyển động.
- Quạt do người dùng bật bằng tay thì chạy đến khi được tắt bằng tay. Người dùng tắt bằng tay thì trong 30 phút tiếp theo
  cảm biến không bật lại quạt.
- Tín hiệu của HC-SR505 không dùng để xác định hiện diện và không mở khóa cửa.

**Khóa cửa**

- Chỉ mở bằng nút "Mở khóa" trên trang web. ESP32-S3 cấp điện cho khóa 3 giây rồi tự ngắt và báo lại trạng thái.

Lưu đồ luật điều khiển quạt phòng khách và quạt theo chuyển động được thể hiện ở Hình 2.8.

![Hình 2.8. Lưu đồ luật điều khiển quạt phòng khách và quạt theo chuyển động](hinh/hinh-luu-do-quat.png)

**Hình 2.8. Lưu đồ luật điều khiển quạt phòng khách và quạt theo chuyển động**

**Hình này cho biết gì?** Hai lưu đồ: (a) khi nào bật, tắt quạt phòng khách; (b) khi nào bật, tắt quạt theo chuyển động. Cả hai
quạt nối qua rơ-le của ESP32-S3; lưu đồ (a) chạy trên Hub, lưu đồ (b) chạy trên ESP32-S3.

**Đọc hình (a), quạt phòng khách:**

1. Quạt đang tắt: nếu phòng có người và có người ngồi ở sofa liên tục đủ 30 giây thì bật quạt.
2. Quạt đang bật: nếu sofa trống liên tục đủ 2 phút thì tắt quạt.
3. Camera mất dữ liệu (Unknown) thì giữ nguyên quạt, vì không biết chắc sofa có trống hay không.

**Đọc hình (b), quạt theo chuyển động:**

1. Có chuyển động: nếu quạt đang tắt và người dùng không vừa tắt tay trong 30 phút thì bật quạt.
2. Không có chuyển động: nếu quạt do cảm biến bật và đã đủ 60 giây kể từ chuyển động cuối thì tắt quạt.
3. Các trường hợp còn lại giữ nguyên quạt.

**Vì sao làm như vậy?**

- Quạt gắn với vùng sofa vì đó là chỗ người ngồi lâu và cần quạt. Người chỉ đi ngang qua ghế thì không cần.
- Luật không dùng tư thế (ngồi, nằm) vì camera gắn trần dễ nhầm ngồi với nằm (Bảng 3.2). Dùng vùng sofa thì không
  phụ thuộc vào độ chính xác này.
- Quạt theo chuyển động do ESP32-S3 tự quyết định nên vẫn chạy khi mất camera, Hub hoặc Wi-Fi.
- Chỉ tắt quạt do cảm biến bật: quạt người dùng tự bật thì cảm biến không tắt.

**Các con số trong hình**

| Con số | Ý nghĩa | Vì sao chọn |
|---|---|---|
| 30 giây | Ngồi sofa liên tục 30 giây mới bật quạt | Người đi ngang qua ghế không làm quạt bật |
| 2 phút | Sofa trống liên tục 2 phút mới tắt quạt | Người đứng dậy lấy đồ rồi ngồi lại không làm quạt tắt bật liên tục |
| 60 giây | Không còn chuyển động đủ 60 giây mới tắt quạt theo chuyển động | Người đứng yên một lát không làm quạt tắt bật liên tục |
| 30 phút | Sau khi tắt tay, cảm biến không bật lại quạt | Bằng thời gian nhường lệnh tay của Hub |

Lệnh bật và tắt quạt phòng khách phải qua các lớp bảo vệ ở Bảng 2.6, giống đèn chính. Quạt theo chuyển động không qua
Hub nên không dùng bảng này; thời gian chờ 60 giây giữ cho rơ-le không đóng cắt dồn dập.

**Quy tắc chung**

- Các lệnh tắt tự động dùng chung các lớp bảo vệ với lệnh bật (Bảng 2.6): chờ khởi động, nhường lệnh tay, giới hạn
  số lần đổi mỗi giờ, khoảng nghỉ giữa hai lệnh.
- Khi người dùng bật hoặc tắt thiết bị bằng tay thì trong 30 phút tiếp theo hệ thống không tự động điều khiển
  thiết bị đó. Lệnh tay luôn được ưu tiên.
- Các thiết bị tự động (đèn, quạt phòng khách) chỉ bật tắt tay được khi đang ở chế độ Manual; kênh 1, 3,
  4 và khóa cửa bật tắt tay được cả khi ở chế độ Auto.

Ngoài các điều kiện tắt kể trên, hệ thống chỉ tự động bật thiết bị; việc tắt khác do người dùng thực hiện,
hoặc do khối cảnh báo nếu người dùng bật chức năng tự tắt khi đi vắng. Ngưỡng tắt đèn khi trời sáng được đặt cao hơn nhiều so
với ngưỡng bật vì cảm biến đo cả ánh sáng của chính bóng đèn: nếu hai ngưỡng gần nhau, đèn bật làm phòng sáng
lên, đèn tắt, phòng tối lại và đèn lại bật. Khoảng giữa hai ngưỡng đóng vai trò vùng đệm.

Để nhận biết thao tác trên nút của ổ cắm, Hub kiểm tra lịch sử lệnh gần nhất. Nếu ổ cắm báo đổi trạng thái
mà Hub không gửi lệnh tương ứng trong 10 giây trước đó, thay đổi được xem là thao tác bằng tay.

Ngoài ra để bảo vệ thiết bị, khối tự động điều khiển có thêm các giới hạn sau:

**Bảng 2.6. Các lớp bảo vệ khi điều khiển thiết bị**

| Lớp bảo vệ | Giá trị | Chống hiện tượng |
|---|---|---|
| Khoảng cách tối thiểu giữa hai lệnh tới cùng thiết bị | 3 giây, lệnh thừa được gộp | Dồn lệnh từ nhiều nguồn |
| Giữ trạng thái tối thiểu | 10 giây | Bật rồi tắt ngay |
| Khoảng nghỉ giữa hai lệnh tự động | 60 giây | Lệnh lặp |
| Giới hạn số lần đổi tự động | 6 lần/giờ, vượt thì khóa tự động 1 giờ | Vòng lặp lỗi |
| Không tự động khi mới khởi động | 30 giây đầu | Bật chồng khi thiết bị vốn đang bật |
| Bỏ lệnh trùng trạng thái | | Gửi thừa |

## 2.8. Thiết kế khối cảnh báo

Nguyên lý hoạt động: khi trạng thái là `AwayConfirmed` mà vẫn còn thiết bị đang bật, sau 2 phút Hub phát cảnh
báo lần đầu và gửi lệnh bật còi đến ESP32-S3. Sau đó cứ 5 phút Hub nhắc lại một lần. Cảnh báo được hủy khi xảy ra
một trong các trường hợp sau:

- Có người trở về.
- Thiết bị đã được tắt.
- Mất dữ liệu quá 60 giây.

Hệ thống có thiết kế chức năng tự động tắt thiết bị sau 10 phút, tuy nhiên chức năng này mặc định không bật.

**Cảnh báo rò ga**

Ngoài cảnh báo đi vắng, hệ thống có cảnh báo rò ga dựa trên cảm biến MQ-2 nối với ESP32-S3:

- ESP32-S3 đọc MQ-2 mỗi 2 giây và gửi giá trị ADC thô `raw` (0 đến 4095) lên chủ đề `home/sensor/esp1/gas`. Trong
  60 giây đầu sau khi cấp nguồn, sợi đốt của MQ-2 chưa nóng nên số đo cao giả, ESP32-S3 bỏ qua giai đoạn này.
- Khi `raw` lớn hơn hoặc bằng ngưỡng (mặc định 1800, chỉnh ở thẻ "Cảm biến" của trang cài đặt, được Hub gửi xuống
  ESP32-S3 qua `home/sensor/config`), Hub bật còi và bật quạt hút (kênh rơ-le 1, nguồn lệnh `alert`), ghi vào nhật ký
  quyết định và hiện chip đỏ "Phát hiện rò ga" trên giao diện.
- Cảnh báo chỉ hết khi `raw` xuống dưới 80% ngưỡng (trễ để tránh còi bật tắt liên tục quanh ngưỡng); khi đó Hub tắt
  còi và quạt hút.
- ESP32-S3 cũng tự bật còi và quạt hút ngay khi vượt ngưỡng, kể cả khi mất Wi-Fi hoặc mất Hub; việc tắt quạt hút
  khi hết ga do Hub thực hiện.
- Còi kêu khi có cảnh báo đi vắng hoặc có rò ga; hai nguồn này độc lập, nguồn này không làm tắt còi của nguồn kia.

Giá trị ngưỡng 1800 chưa được hiệu chuẩn bằng khí ga thật. Như đã nêu ở mục 2.3.2, quạt hút thông thường có thể phát tia
lửa nên cách xử lý này chỉ mang tính minh họa.

Lưu đồ của cảnh báo đi vắng và cảnh báo rò ga được thể hiện ở Hình 2.9.

![Hình 2.9. Lưu đồ cảnh báo đi vắng và cảnh báo rò ga](hinh/hinh-luu-do-canh-bao.png)

**Hình 2.9. Lưu đồ cảnh báo đi vắng và cảnh báo rò ga**

**Hình này cho biết gì?** Hai lưu đồ cảnh báo: (a) nhắc khi cả nhà đi vắng mà quên tắt đèn hoặc quạt; (b) báo động
khi có rò khí ga.

**Đọc hình (a), cảnh báo đi vắng:**

1. Trạng thái là AwayConfirmed (đã đi vắng) mà đèn hoặc quạt vẫn bật.
2. Chờ 2 phút. Nếu vẫn vậy thì phát cảnh báo lần đầu: bật còi và hiện cảnh báo trên web.
3. Chưa ai xử lý thì cứ 5 phút nhắc lại một lần.
4. Cảnh báo bị hủy và còi tắt khi: người trở về, thiết bị đã được tắt, hoặc mất dữ liệu camera quá 60 giây.

**Đọc hình (b), cảnh báo rò ga:** mỗi lần nhận số đo ga (raw):

1. Nếu chưa báo động: so với ngưỡng báo 1800. Từ 1800 trở lên thì bật còi, bật quạt hút và hiện cảnh báo trên web.
2. Nếu đang báo động: so với ngưỡng hết 1440. Xuống dưới 1440 thì tắt còi và quạt hút.

**Vì sao làm như vậy?**

- Cảnh báo đi vắng chờ 2 phút để không báo khi người vừa ra rồi quay vào ngay; chỉ nhắc lại 5 phút một lần thay vì
  kêu liên tục gây khó chịu.
- Hai cảnh báo dùng chung một còi nhưng được theo dõi riêng. Hủy cảnh báo này không làm tắt còi của cảnh báo kia.
- Cảnh báo ga dùng hai ngưỡng khác nhau (báo ở 1800, hết ở 1440). Nếu chỉ dùng một ngưỡng, số đo dao động quanh
  ngưỡng sẽ làm còi bật tắt liên tục.
- ESP32-S3 cũng tự so ngưỡng ga song song với Hub, nên vẫn báo động được khi mất Wi-Fi hoặc Hub bị dừng.

**Các con số trong hình**

| Con số | Ý nghĩa | Vì sao chọn |
|---|---|---|
| 2 phút | Đi vắng mà thiết bị vẫn bật đủ 2 phút thì cảnh báo lần đầu. Cộng với 30 giây xác minh (Hình 2.5), cảnh báo đến khoảng 2,5 phút sau khi người rời nhà | Đủ lâu để không báo nhầm, đủ sớm để người còn ở gần nhà |
| 5 phút | Chu kỳ nhắc lại | Không kêu liên tục |
| 60 giây | Mất dữ liệu camera dưới 60 giây thì giữ cảnh báo, tạm dừng đếm giờ; quá 60 giây thì hủy cảnh báo | Mất dữ liệu lâu thì hệ thống không còn chắc nhà đang vắng |
| raw, 0 đến 4095 | Số đo khí ga thô của MQ-2 (xem mục 2.1.3) | |
| 1800 | Ngưỡng báo động, ứng với điện áp khoảng 1800 / 4095 × 3,1 V ≈ 1,4 V ở chân AO | Giá trị mặc định, chỉnh được trên trang cài đặt; chưa hiệu chuẩn bằng khí thật |
| 1440 | Ngưỡng hết báo động, bằng 80% của 1800, ứng với khoảng 1,1 V | Khoảng cách giữa hai ngưỡng (gọi là độ trễ) giữ còi không bật tắt liên tục |
| Kênh 1 | Kênh rơ-le của quạt hút | |
| 2 giây | ESP32-S3 đo ga mỗi 2 giây và tự so ngưỡng | Phát hiện rò ga sớm, kể cả khi mất mạng |

## 2.9. Thiết kế cơ sở dữ liệu

Cơ sở dữ liệu dùng để lưu lịch sử hoạt động của hệ thống. Đồ án dùng SQLite, một cơ sở dữ liệu nhúng: thư viện
SQLite chạy ngay bên trong Hub và ghi toàn bộ dữ liệu vào một file duy nhất (`data/smarthome.db`), không cần cài
và chạy một máy chủ cơ sở dữ liệu riêng.

Lý do chọn SQLite:

- Hệ thống chạy cho một nhà, trên một máy tính, và chỉ có Hub ghi dữ liệu. Không cần nhiều máy cùng truy cập qua
  mạng như các hệ quản trị cơ sở dữ liệu dạng máy chủ.
- Triển khai đơn giản, tốn ít bộ nhớ: bớt được một container. Sao lưu chỉ cần chép một file.
- Hub không đọc lại cơ sở dữ liệu để ra quyết định (trạng thái đang chạy nằm trong bộ nhớ), cơ sở dữ liệu chỉ dùng
  để lưu lịch sử và xuất ra CSV phân tích (công cụ `tools/export_csv.py`).

Hub ghi dữ liệu qua một hàng đợi chạy nền (tối đa 10.000 bản ghi), nên việc xử lý tin MQTT không phải chờ ghi file.
Các bảng do Hub tự tạo khi khởi động từ các file `infra/sql/*.sql`. Thời gian được lưu dạng chuỗi ISO-8601 theo giờ
UTC, ví dụ `2026-12-03T10:00:00.0000000Z`, nên sắp xếp theo chuỗi cũng là sắp xếp theo thời gian. Giá trị đúng/sai
lưu là 1/0. Các bảng gồm:

**Bảng 2.7. Các bảng trong cơ sở dữ liệu**

| Tên bảng | Nội dung |
|---|---|
| `sensor_reading` | Nhiệt độ, độ ẩm, ánh sáng theo thời gian |
| `door_event` | Các lần cửa mở, đóng |
| `ai_event` | Sự kiện từ khối AI (trạng thái, chuyển vùng) |
| `occupancy_log` | Các lần đổi trạng thái hiện diện |
| `device_command_log` | Lệnh điều khiển thiết bị kèm nguồn (tự động, tay, cảnh báo) |
| `alert_log` | Lịch sử cảnh báo và phản hồi của người dùng |

## 2.10. Thiết kế giao diện

Giao diện của hệ thống gồm 2 trang:

- Trang chính: hiển thị hình ảnh camera (hộp bao, số hiệu và khu vực của từng người, không hiển thị tư thế),
  trạng thái hiện diện, danh sách thiết bị, nhật ký hoạt động và danh sách cảnh báo; khi rò ga có chip đỏ
  "Phát hiện rò ga". Trên trang này người dùng có thể chọn chế độ tự động (Auto) hoặc bằng tay (Manual) và bật tắt
  thiết bị.
- Trang cài đặt: chia thành các thẻ (tab) để vừa một màn hình: camera và mô hình nhận người (địa chỉ IP, tài
  khoản camera, luồng hình), đăng nhập ổ cắm, thông số bộ cảm biến (chu kỳ gửi, hiệu chỉnh số đo, ngưỡng khí ga
  MQ-2) và thông số tự động hóa (các ngưỡng, chế độ đêm, thời gian bật quạt khi ngồi ghế và thời gian tắt khi rời
  ghế, tự tắt khi đi vắng). Lưu là có tác dụng ngay. Thẻ dạy tư thế được ẩn khỏi giao diện vì tư thế không còn dùng
  để điều khiển, nhưng vẫn truy cập được qua địa chỉ `/setup?tab=teach`.

## 2.11. Kết luận chương 2

Chương 2 đã trình bày yêu cầu và thiết kế các khối của hệ thống. Các ngưỡng 50 lux, 1800 (khí ga) và các khoảng thời
gian 30 giây, 2 phút được chọn ban đầu theo kinh nghiệm và có thể điều chỉnh trên trang cài đặt của giao diện
mà không cần sửa mã nguồn. Việc xây dựng các
khối theo thiết kế được trình bày ở chương 3.

---

# CHƯƠNG 3. XÂY DỰNG HỆ THỐNG

Chương này trình bày quá trình xây dựng các khối của hệ thống theo thiết kế ở chương 2, cách triển khai hệ
thống và các khó khăn gặp phải trong quá trình thực hiện.

## 3.1. Môi trường và công cụ

**Bảng 3.1. Môi trường phát triển**

| Thành phần | Phiên bản |
|---|---|
| Hệ điều hành | Ubuntu 26.04 LTS |
| Máy tính | Intel Core i7-10610U, RAM 16 GB |
| .NET SDK | 10.0 |
| Python | 3.14 |
| ONNX Runtime | 1.32 |
| OpenCV | 4.14 |
| SQLite (thư viện Microsoft.Data.Sqlite) | 3 (thư viện 10.0) |
| Eclipse Mosquitto | 2 |
| Docker | 29 |
| PlatformIO (ESP32-S3, khung Arduino) | bo `esp32-s3-devkitc-1`, cấu hình flash 16 MB và PSRAM octal (N16R8) |

Mã nguồn của hệ thống được chia thành các thư mục: `ai` (khối AI), `src/SmartHomeAI.Core` (các thuật toán xác
định hiện diện, tự động điều khiển, cảnh báo), `src/SmartHomeAI.Hub` (Hub), `src/SmartHomeAI.Dashboard` (giao
diện), `firmware/esp32` (chương trình cho ESP32-S3), `sim` (chương trình mô phỏng), `tests` (kiểm thử).

## 3.2. Xây dựng chương trình cho ESP32-S3

Chương trình cho ESP32-S3 được viết bằng ngôn ngữ C++ trên PlatformIO. Lưu đồ thuật toán như sau:

![Hình 3.1. Lưu đồ thuật toán firmware ESP32-S3](hinh/hinh-luu-do-esp32.png)

**Hình 3.1. Lưu đồ thuật toán firmware ESP32-S3**

**Hình này cho biết gì?** Chương trình nạp trong ESP32-S3 làm gì từ lúc cấp điện, và vòng lặp chính của nó chạy ra sao.

**Đọc hình thế nào?**

1. **Khi vừa cấp điện:** đặt các chân rơ-le và còi về mức "tắt" trước tiên; khởi tạo cảm biến; kết nối Wi-Fi; lấy
   giờ chuẩn qua mạng (NTP).
2. **Vòng lặp chính, lặp mãi:**
   - Đến lượt đo ga (mỗi 2 giây) thì đọc MQ-2. Vượt ngưỡng thì tự bật còi và quạt hút, không chờ Hub.
   - Khóa cửa đã mở đủ 3 giây thì ngắt điện. Đọc HC-SR505 để bật hoặc tắt quạt kênh 4 (Hình 2.8b).
   - Kiểm tra kết nối MQTT. Nếu mất kết nối thì thử nối lại (mỗi 5 giây) rồi quay lại đầu vòng lặp.
   - Nếu có kết nối: làm theo lệnh từ Hub (bật tắt còi, rơ-le); khi cửa đóng hay mở thì gửi tin báo cửa; đến chu kỳ
     (mỗi 10 giây) thì đọc nhiệt độ, độ ẩm, ánh sáng rồi gửi lên.

**Vì sao làm như vậy?**

- Bước đo ga nằm trước bước kiểm tra MQTT, nên vẫn chạy khi mất mạng. Báo động rò ga không được phụ thuộc vào Hub.
- Vòng lặp không dùng lệnh chờ (delay) dài mà so thời gian của từng việc. Nhờ vậy trong lúc chờ đến chu kỳ đo, ESP32-S3
  vẫn phản hồi ngay lệnh từ Hub.
- Còi do Hub bật sẽ tự tắt khi mất kết nối, vì lúc đó không còn ai gửi được lệnh tắt. Còi do rò ga thì vẫn kêu.
- Đặt chân rơ-le và còi về mức tắt ngay khi khởi động để lúc cấp điện rơ-le và còi không bị kích nhầm.

**Các con số trong hình**

| Con số | Ý nghĩa | Vì sao chọn |
|---|---|---|
| 60 giây | Thời gian sấy nóng MQ-2 sau khi cấp điện; số đo trong khoảng này bị bỏ | Sợi đốt chưa nóng thì số đo cao giả |
| 2 giây | Chu kỳ đọc MQ-2 và gửi tin gas | Phát hiện rò ga sớm |
| 80% | Ngưỡng hết rò ga bằng 80% ngưỡng báo | Độ trễ, xem Hình 2.9 |
| 3 giây | Thời gian cấp điện cho khóa mỗi lần mở | Đủ để đẩy cửa, cuộn khóa không nóng |
| 30 giây | Thời gian bỏ qua HC-SR505 sau khi cấp điện | Cảm biến báo giả khi chưa ổn định |
| 5 giây | Khoảng cách giữa hai lần thử nối lại MQTT | Không thử dồn dập khi broker đang khởi động lại |
| 50 ms | Chân cửa phải giữ nguyên 50 mili giây (1 ms = 1/1000 giây) mới tính là cửa đổi trạng thái | Lúc đóng mở cửa, tiếp điểm bị rung (dội) tạo nhiều lần đổi giả |
| 10 giây | Chu kỳ đọc SHT30 và gửi tin env | Nhiệt độ, độ ẩm thay đổi chậm; chỉnh được từ 2 đến 3600 giây trên trang cài đặt |
| NTP | Giao thức lấy giờ chuẩn qua mạng | Mỗi tin gửi đi phải kèm thời gian (ts), nên phải có giờ trước khi gửi |

Chi tiết từng bước:

- ESP32-S3 khởi tạo các chân GPIO (đặt mức tắt cho 5 chân rơ-le trước khi chuyển sang chế độ xuất), đường I2C, kết
  nối Wi-Fi và lấy thời gian từ máy chủ NTP.
- Trong vòng lặp chính, ESP32-S3 kiểm tra kết nối MQTT. Nếu chưa kết nối thì tắt còi (trừ khi đang có rò ga) và thử kết nối lại sau mỗi
  5 giây.
- Khi đã kết nối, nếu nhận được lệnh điều khiển còi hoặc lệnh rơ-le từ Hub thì bật hoặc tắt theo lệnh. Mỗi
  khi rơ-le đổi trạng thái và mỗi khi nối lại MQTT, ESP32-S3 báo trạng thái các kênh lên `home/device/{id}/state`.
- ESP32-S3 đọc trạng thái chân GPIO6. Nếu trạng thái thay đổi và giữ ổn định trong 50 ms thì gửi tin trạng thái
  cửa.
- Sau mỗi 10 giây, ESP32-S3 đọc cảm biến SHT30 rồi gửi tin môi trường (nhiệt độ, độ ẩm). SHT30 không phản hồi thì
  không gửi tin. Tin không có trường `lux`; Hub điền độ sáng ước lượng từ camera (AI gửi kèm trong tin trạng thái,
  dùng nếu mới trong 30 giây): độ sáng trung bình của khung hình, hoặc 0 khi hình đen trắng vì camera đã bật hồng
  ngoại (cảm biến ánh sáng trong camera thấy tối).
- Sau 60 giây đầu (thời gian sấy nóng MQ-2), cứ 2 giây ESP32-S3 đọc MQ-2 trên GPIO4 và gửi tin khí ga. Khi giá trị
  đọc được lớn hơn hoặc bằng ngưỡng, ESP32-S3 tự bật còi và quạt hút (kênh rơ-le 1) ngay mà không chờ Hub; mức ngưỡng
  nhận từ Hub qua `home/sensor/config` (mặc định 1800). Cảnh báo chỉ hết khi giá trị xuống dưới 80% ngưỡng. Việc đo
  khí ga vẫn chạy khi mất mạng.
- Sau 30 giây đầu, ESP32-S3 đọc HC-SR505 trên GPIO7 ở mỗi vòng lặp: có chuyển động thì bật quạt kênh 4, đủ 60 giây không
  còn chuyển động thì tắt. Việc này cũng chạy khi mất mạng.
- Khi nhận lệnh mở khóa, ESP32-S3 đóng rơ-le của khóa và đặt một bộ định thời 3 giây để ngắt. Bộ định thời độc lập với
  vòng lặp chính nên khóa vẫn được ngắt đúng lúc khi vòng lặp đang bận nối lại MQTT.
- Khi vừa mất kết nối MQTT, ESP32-S3 tắt tất cả rơ-le; quạt hút và quạt kênh 4 vẫn có thể được bật lại theo cảm biến.

Hai cảm biến được đọc trực tiếp bằng thư viện Wire. Với SHT30, chương trình có kiểm tra mã CRC của dữ liệu,
nếu sai thì bỏ qua lần đo đó. Còi do lệnh của Hub được tắt khi mất kết nối MQTT để tránh trường hợp còi đang kêu mà Hub gặp sự
cố thì không có lệnh tắt; còi do rò ga thì vẫn kêu cho đến khi hết ga.

Phần chương trình đo môi trường và cửa đã biên dịch thành công. Do hạn chế về thời gian nên chương trình chưa được nạp và chạy thử trên
mạch thật; phần đọc MQ-2, HC-SR505, điều khiển rơ-le 4 kênh và khóa cửa mới bổ sung cũng chưa được thử trên mạch. Trong các lần thử nghiệm, dữ liệu cảm biến được lấy từ chương trình mô phỏng ESP32-S3.

## 3.3. Xây dựng khối AI

### 3.3.1. Đọc hình ảnh và chạy mô hình

Khối AI được viết bằng Python và đọc hình ảnh từ camera bằng thư viện OpenCV. Mỗi khung hình được thay đổi
kích thước, giữ tỷ lệ và thêm viền màu xám để có ảnh đầu vào 640×640. Ảnh sau đó được đưa vào mô hình thông
qua ONNX Runtime.

Để có thể thử nhiều mô hình khác nhau, chương trình được viết phần xử lý kết quả cho cả 3 loại mô hình. Loại
mô hình được nhận biết dựa vào kích thước đầu ra:

- Đầu ra là 1 mảng [1, 56, N]: mô hình YOLOv8-pose, cần thực hiện thêm bước loại bỏ hộp trùng.
- Đầu ra là 1 mảng [1, 300, 57]: mô hình YOLO26-pose.
- Đầu ra là 2 mảng: mô hình RTMO.

Các tệp mô hình được tải từ Hugging Face và kiểm tra mã SHA-256 trước khi sử dụng.

Lưu ý về phạm vi sử dụng: các mục 3.3.2 và 3.3.3 mô tả cách xác định tư thế. Sau khi đổi luật điều khiển, tư thế vẫn
được tính và gửi đi nhưng không còn dùng để ra quyết định và không hiển thị trên giao diện (không có chữ tư thế trên
nhãn người, không có cột "Tư thế", khung xương mặc định tắt, thẻ "Dạy tư thế" ẩn nhưng còn truy cập được qua
`/setup?tab=teach`). Các mục này được giữ lại như một phần đã thực hiện của đồ án.

### 3.3.2. Xác định tư thế theo vị trí các khớp

Ban đầu tư thế được xác định theo quy tắc sau:

- Nếu đường nối giữa vai và hông gần nằm ngang trên ảnh thì là nằm.
- Nếu hông ở gần ngang với đầu gối thì là ngồi.
- Các trường hợp còn lại là đứng.

### 3.3.3. Dạy tư thế theo mẫu

Khi chạy thử với camera gắn ở góc trần, quy tắc trên cho kết quả sai: người nằm bị nhận thành ngồi, người ngồi
xếp bằng có lúc bị nhận thành nằm. Nguyên nhân là do camera nhìn chéo từ trên xuống nên hình ảnh của người nằm
dọc theo hướng nhìn của camera giống với hình ảnh của người đang ngồi. Đã thử thay đổi các ngưỡng nhưng không
tách được hai tư thế này.

Để khắc phục, chức năng dạy tư thế theo mẫu được bổ sung. Các bước thực hiện như sau:

- Bước 1: trên trang cài đặt, người dùng bấm nút "Ghi Nằm" (hoặc "Ghi Ngồi", "Ghi Đứng"), sau đó có 5 giây để
  vào đúng tư thế.
- Bước 2: hệ thống ghi 8 mẫu, mỗi giây một mẫu. Mỗi mẫu gồm tọa độ của 17 khớp (34 giá trị). Các tọa độ này
  được trừ đi tọa độ tâm và chia cho khoảng cách lớn nhất để không phụ thuộc vào vị trí và kích thước của người
  trong ảnh.
- Bước 3: mỗi mẫu được lưu kèm một ảnh nhỏ. Người dùng xem lại các ảnh và xóa những mẫu bị sai.
- Bước 4: khi đã có ít nhất 2 tư thế, mỗi tư thế có ít nhất 5 mẫu thì hệ thống dùng thuật toán k-NN với k = 5
  để xác định tư thế thay cho quy tắc ở mục 3.3.2.

Cách làm này không cần huấn luyện lại mô hình ước lượng tư thế. Khi thay đổi vị trí camera hoặc mô hình, cần
kiểm tra lại và ghi mẫu phù hợp với điều kiện mới.

## 3.4. Xây dựng Hub

Hub được viết bằng C# trên nền ASP.NET Core. Hoạt động của Hub như sau:

- Hub kết nối đến MQTT broker và đăng ký nhận tất cả các tin có chủ đề bắt đầu bằng `home/`.
- Khi nhận được tin, Hub kiểm tra định dạng của tin. Tin sai định dạng bị bỏ qua.
- Dữ liệu được đưa vào khối xác định trạng thái hiện diện, khối tự động điều khiển và khối cảnh báo.
- Nếu có lệnh điều khiển thì Hub gửi lệnh lên MQTT broker.
- Các sự kiện được lưu vào cơ sở dữ liệu SQLite (file `data/smarthome.db`).

Mỗi quyết định của Hub đều được ghi lại kèm lý do, ví dụ "Quạt chưa bật: người chưa ở vùng sofa". Lý do này
được hiển thị trong phần nhật ký trên giao diện. Các sự kiện rò ga (bắt đầu và hết) cũng được ghi vào nhật ký.

Hub cung cấp các API cho giao diện: đọc trạng thái hiện tại, đọc nhật ký, đọc danh sách cảnh báo, đổi chế độ
Auto/Manual và điều khiển thiết bị.

## 3.5. Điều khiển ổ cắm Tapo P100

Ổ cắm Tapo P100 không hỗ trợ MQTT mà sử dụng giao thức riêng của hãng. Do đó cần có một chương trình trung gian
nhận lệnh từ Hub và điều khiển ổ cắm qua mạng nội bộ. Chương trình này được viết bằng Python, sử dụng thư viện
có sẵn.

Người dùng đăng nhập ổ cắm trên trang cài đặt bằng tài khoản TP-Link và địa chỉ IP của ổ cắm. Với firmware mới
của ổ cắm, người dùng cần bật mục Third-Party Compatibility trong ứng dụng Tapo; khi mục này tắt, ổ cắm dùng
giao thức TPAP và từ chối mọi phần mềm ngoài ứng dụng của hãng, khi bật thì ổ cắm chuyển sang giao thức KLAP
mà thư viện hỗ trợ. Các lỗi đăng nhập được phân loại (sai tài khoản, email sai chữ hoa/thường, bị khóa tạm,
hết thời gian chờ) để giao diện báo đúng nguyên nhân. Sau khi kết nối
thành công, thông tin đăng nhập được lưu lại trên máy để Hub tự kết nối lại khi khởi động lại. Nếu ổ cắm chưa
kết nối mạng thì Hub thử lại sau mỗi 60 giây. Nếu sai mật khẩu thì Hub không thử lại để tránh bị khóa tài khoản.

## 3.6. Xây dựng giao diện

Giao diện được xây dựng bằng Blazor. Sau mỗi 2 giây trang chính lấy dữ liệu từ Hub và cập nhật lại màn hình.
Hình ảnh camera do khối AI truyền lên, đã được vẽ sẵn hộp bao, số hiệu, khu vực của từng người và các vùng (không hiển thị tư thế; khung xương mặc định tắt). Khi có rò ga, trang chính hiện chip đỏ "Phát hiện rò ga".

*[Chèn ảnh chụp màn hình trang chính]*

**Hình 3.2. Giao diện trang chính**

*[Chèn ảnh chụp màn hình trang cài đặt]*

**Hình 3.3. Giao diện trang cài đặt**

Để vẽ các khu vực, người dùng bấm chọn từng đỉnh của đa giác trên ảnh camera. Ngoài ra có thể nhập số cạnh để
tạo sẵn một đa giác, sau đó kéo các đỉnh đến vị trí mong muốn.

## 3.7. Triển khai hệ thống

Hệ thống được đóng gói bằng Docker, gồm 3 container:

- `mosquitto`: MQTT broker.
- `hub`: bộ xử lý trung tâm (đặt múi giờ `Asia/Ho_Chi_Minh` để chế độ đêm tính theo giờ Việt Nam). File cơ sở dữ
  liệu SQLite nằm trong ổ dữ liệu (volume) `hubdata` của container này nên không mất khi cập nhật hay dựng lại container.
- `dashboard`: giao diện, khối AI và chương trình mô phỏng.

Để cài đặt trên máy tính mới chỉ cần cài Docker, tải mã nguồn và chạy lệnh `docker compose up -d --build`, sau
đó nhập thông tin camera và ổ cắm trên trang cài đặt. Các bước chi tiết được trình bày ở Phụ lục A.

Sau khi máy tính khởi động lại, các container tự chạy lại, khối AI tự bật lại và Hub tự đăng nhập lại ổ cắm.

## 3.8. Các khó khăn gặp phải và cách giải quyết

**Bảng 3.2. Khó khăn gặp phải và cách giải quyết**

| STT | Khó khăn | Cách giải quyết |
|---|---|---|
| 1 | Chưa có phần cứng khi bắt đầu viết phần mềm | Viết chương trình mô phỏng ESP32-S3, ổ cắm, camera gửi đúng loại tin như thật |
| 2 | Mật khẩu camera có ký tự `@` làm sai địa chỉ RTSP | Mã hóa thành `%40` |
| 3 | Người có thể bị mô hình bỏ sót khi độ tin cậy thấp | Hạ ngưỡng từ 0,45 xuống 0,3 và đổi sang mô hình lớn hơn (mục 4.4) |
| 4 | Camera gắn trần làm lẫn ngồi với nằm | Dạy tư thế theo mẫu (mục 3.3.3); về sau luật điều khiển không dùng tư thế nữa nên không còn phụ thuộc vào độ chính xác này |
| 5 | Địa chỉ IP camera thay đổi làm mất hình | Cho đổi IP ngay trên trang Cài đặt |
| 6 | Bật tắt thiết bị dồn dập khi dữ liệu nhiễu | Thêm các lớp bảo vệ (Bảng 2.6) |
| 7 | Sau khi khởi động lại phải bật AI và đăng nhập ổ cắm bằng tay | Lưu lại trạng thái và tự khôi phục |
| 8 | Vẽ vùng lệch làm quạt, đèn phản ứng sai chỗ | Cho vẽ lại vùng trực tiếp trên ảnh camera |
| 9 | Ổ cắm cập nhật firmware từ chối đăng nhập dù đúng mật khẩu | Bật Third-Party Compatibility trong ứng dụng Tapo; phân loại mã lỗi để báo đúng nguyên nhân |
| 10 | Mỗi lần chỉnh ngưỡng, thời gian phải sửa mã hoặc tệp cấu hình | Đưa các thông số lên trang cài đặt, áp dụng ngay và lưu lại |
| 11 | Chỉnh chu kỳ gửi, hiệu chỉnh cảm biến phải nạp lại firmware | Hub gửi cấu hình xuống ESP32-S3 qua MQTT (tin giữ lại) |
| 12 | Chân AO của MQ-2 cấp 5 V ra tới 5 V, vượt mức chịu của GPIO ESP32-S3 | Cấp nguồn 3,3 V cho MQ-2 để AO không vượt 3,3 V, dùng GPIO4 thuộc ADC1 |
| 13 | MQ-2 mới cấp nguồn đọc cao giả | Bỏ qua 60 giây đầu để sợi đốt nóng lên |
| 14 | Rò ga mà mất Wi-Fi hoặc Hub thì không có cảnh báo | ESP32-S3 tự bật còi và quạt hút khi vượt ngưỡng; Hub dùng trễ 80% ngưỡng để không bật tắt liên tục |
| 15 | Luật bật quạt theo tư thế nằm và nhiệt độ phụ thuộc vào việc nhận tư thế chính xác | Đổi sang luật theo vị trí, không xét tư thế và nhiệt độ (ngồi ở ghế đủ lâu thì bật, rời ghế thì tắt) |

## 3.9. Kết luận chương 3

Chương 3 đã trình bày quá trình xây dựng các khối của hệ thống. Khối AI, Hub, giao diện và phần điều khiển ổ
cắm đã hoạt động được với camera và ổ cắm thật. Chương trình cho ESP32-S3 (đo môi trường, cửa, khí ga, chuyển động, điều khiển còi,
rơ-le 4 kênh và khóa cửa) đã viết xong nhưng chưa chạy trên mạch thật.

---

# CHƯƠNG 4. KẾT QUẢ THỬ NGHIỆM VÀ ĐÁNH GIÁ

Chương này trình bày kết quả kiểm thử phần mềm, kết quả chạy với thiết bị thật và đánh giá hệ thống.

## 4.1. Kết quả kiểm thử đơn vị

Kiểm thử đơn vị dùng để kiểm tra từng phần của chương trình với dữ liệu đầu vào cho trước. Kết quả như sau:

**Bảng 4.1. Kết quả kiểm thử đơn vị (chạy lại ngày 30/12/2026)**

| Bộ kiểm thử | Nội dung | Số ca | Đạt |
|---|---|---|---|
| Core | Hiện diện, tự động hóa (đèn, quạt theo vùng ghế, chế độ đêm), cảnh báo, học thói quen | 70 | 70 |
| Hub | Phân tích tin MQTT, chống dồn lệnh, nhật ký quyết định, bộ nối P100, rò ga, rơ-le, khóa cửa | 79 | 79 |
| AI | Chuỗi xử lý, tư thế, vùng, giải mã mô hình, ghi mẫu tư thế | 24 | 24 |
| **Tổng** | | **173** | **173** |

Ngoài ra còn có 95 ca kiểm thử cho chương trình mô phỏng (chạy lại ngày 30/12/2026, đều đạt) và 62 ca kiểm thử toàn hệ thống theo kịch bản.

Lưu ý: Core và Hub đã chạy lại sau khi đổi luật điều khiển quạt, thêm chế độ đêm, cảm biến khí ga,
rơ-le 4 kênh và khóa cửa. Số ca kiểm thử toàn hệ thống ở trên đo trước thay đổi này; một số ca trong đó còn theo luật
quạt cũ (nằm sofa, trời nóng) và cần sửa, chạy lại trước khi nộp.

## 4.2. Kết quả kiểm thử theo kịch bản cơ bản

Từ yêu cầu của hệ thống, 12 kịch bản cơ bản được xây dựng, ký hiệu từ SC01 đến SC12. Cách thực hiện: chương
trình mô phỏng gửi các tin MQTT theo kịch bản đến Hub, sau đó so sánh lệnh điều khiển do Hub gửi ra với kết quả
mong muốn. Thời gian trong kịch bản được rút ngắn để giảm thời gian chờ.

**Bảng 4.2. Kết quả 12 kịch bản cơ bản (trên mô phỏng)**

| Mã | Kịch bản | Kỳ vọng | Kết quả |
|---|---|---|---|
| SC01 | Vào phòng khách, trời tối | Đèn tự bật | Đạt |
| SC02 | Vào phòng khách, trời sáng | Đèn giữ nguyên | Đạt |
| SC03 | Ngồi ở ghế sofa đủ lâu (30 giây); sau đó rời ghế (2 phút) | Quạt tự bật; rời ghế thì quạt tự tắt | Luật mới, chưa chạy lại trên mô phỏng (luật cũ "nằm nghỉ, trời nóng" từng đạt) |
| SC04 | Nằm nghỉ, trời mát, xét theo thói quen | Không còn áp dụng | Bỏ khỏi phạm vi: quạt không còn xét nhiệt độ và thói quen |
| SC05 | Rời ghế sofa sang khu khác | Không kết luận đi vắng | Đạt |
| SC06 | Ra cửa rồi quay lại | Hủy xác minh đi vắng | Đạt |
| SC07 | Ra ngoài, đèn quạt còn bật | Có cảnh báo | Đạt |
| SC08 | Hai người, một người ra ngoài | Không kết luận nhà vắng | Đạt |
| SC09 | Tắt quạt bằng tay | Hệ thống không tự bật lại ngay | Đạt |
| SC10 | Camera mất kết nối | Không suy ra nhà trống | Đạt |
| SC11 | Người trở về | Hủy cảnh báo đang có | Đạt |
| SC12 | Đổi thói quen | Cập nhật đề xuất ngưỡng | Chưa thực hiện |

Kịch bản SC12 chưa thực hiện được vì phần học thói quen chưa được đưa vào Hub. Kịch bản SC04 bị loại vì luật bật
quạt đã đổi sang theo vị trí ngồi ở ghế, không còn điều kiện nhiệt độ hay thói quen. Kịch bản SC03 được viết lại
theo luật mới; kết quả "Đạt" của luật cũ không còn áp dụng và kịch bản mới cần được chạy lại. Kết quả của SC01,
SC02 và SC05 đến SC11 là kết quả của các lần chạy trước ngày 21/11/2026; sau các chỉnh sửa mới chưa chạy lại toàn bộ.

Bốn kịch bản bổ sung cho các tính năng mới cần được xây dựng và chạy trên mô phỏng:

- Rò ga: số đo `raw` vượt ngưỡng thì còi và quạt hút (kênh 1) bật, hiện chip "Phát hiện rò ga"; `raw` xuống dưới
  80% ngưỡng thì còi và quạt hút tắt. Còi cảnh báo đi vắng không làm tắt còi rò ga và ngược lại.
- Chế độ đêm: trong khung đêm, đèn chính không tự bật; đèn đang bật mà có người ngồi ở ghế thì tự tắt.
- Quạt theo chuyển động (cần mạch thật): có chuyển động thì quạt kênh 4 bật, 60 giây không còn chuyển động thì tắt; vừa
  tắt tay thì không bật lại trong 30 phút.
- Khóa cửa: bấm "Mở khóa" thì khóa có điện 3 giây rồi tự ngắt, nhật ký ghi "Cửa đã mở khóa", "Cửa đã khóa lại".


## 4.3. Kết quả kiểm thử theo kịch bản thực tế

Để kiểm tra hệ thống trong các tình huống gần với thực tế hơn, 20 kịch bản dài được xây dựng thêm, ký hiệu từ
R01 đến R20. Các kịch bản này có thêm nhiễu và có nhiều sự kiện xảy ra xen kẽ.

**Bảng 4.3. Kết quả 20 kịch bản thực tế (trên mô phỏng, lần chạy 15/11/2026)**

| Mã | Tình huống | Kết quả |
|---|---|---|
| R01 | Sáng sớm vào phòng tối rồi mở rèm | Đạt: đèn bật đúng 1 lần |
| R02 | Tối về nhà, ngồi nghỉ | Đạt |
| R03 | Trưa nóng 30–33 °C, nằm xem TV rồi ngủ quên | Đạt: quạt bật 1 lần |
| R04 | Đêm ngủ, camera hồng ngoại nhiễu tư thế | Đạt: không báo vắng sai |
| R05 | Đi vệ sinh 2 phút | Đạt: không báo vắng |
| R06 | Ra cửa nhận hàng 1 phút | Đạt: không cảnh báo |
| R07 | Đi làm quên quạt, đèn rồi về sớm | Đạt: có cảnh báo, hủy khi về |
| R08 | Đi vắng cả ngày để đèn | Đạt: nhắc lại đều, không dồn |
| R09 | Có khách, một người ra về | Đạt: không báo vắng |
| R10 | Cả nhà ra ngoài cách nhau 10 giây | Đạt: xác nhận vắng, có cảnh báo |
| R11 | Khối AI ngừng 90 giây khi đang xem TV | Đạt: không cảnh báo sai |
| R12 | Camera bị che 140 giây | Đạt: chuyển `Unknown`, không báo vắng |
| R13 | Trời nóng nhưng người dùng tắt quạt bằng tay | Đạt: không tự bật lại |
| R14 | Bật đèn bằng tay giữa ban ngày | Đạt: không tự tắt |
| R15 | Nhiệt độ dao động quanh 28 °C | Đạt: quạt không bật tắt liên tục |
| R16 | Mưa chiều, nhiệt độ giảm từ 31 xuống 25 °C | Đạt: quạt bật 1 lần, không tự tắt |
| R17 | Mất điện, ổ cắm mất kết nối 3 phút | Đạt: không dồn lệnh khi có lại |
| R18 | Hub khởi động lại khi đang nằm nghỉ, trời nóng | Đạt: chờ hết 30 giây đầu mới tự động |
| R19 | Trẻ chạy nhảy liên tục giữa các vùng | Đạt: mỗi thiết bị không quá 2 lệnh |
| R20 | Một ngày dài: đêm, sáng, ngủ trưa, đi vắng, tối | Đạt: tổng 2 lệnh, 1 cảnh báo |

Cả 20 kịch bản đều đạt kết quả mong đợi trong lần chạy mô phỏng ngày 15/11/2026. Lần chạy này dùng luật quạt cũ
(người nằm nghỉ và nhiệt độ từ 28 °C trở lên), nên các kịch bản liên quan đến luật đó (R03, R13, R15, R16, R18 và
phần quạt của R20) mô tả hành vi của luật cũ và không còn đúng với luật hiện tại (ngồi ở ghế đủ lâu thì bật, rời
ghế thì tắt; không xét nhiệt độ). Kịch bản R04 nói về nhiễu tư thế của camera hồng ngoại, tư thế nay không dùng
để điều khiển. Các kịch bản này cần viết lại và chạy lại trước khi dùng làm kết quả của phiên bản hiện tại. Kết
quả này cũng cho thấy một số hạn chế cần tiếp tục xem xét:

- Trong cấu hình lúc chạy, hệ thống tự bật nhưng không tự tắt theo điều kiện phòng. Ở kịch bản R16, khi nhiệt
  độ giảm xuống 25 °C thì quạt vẫn chạy. Sau đó đã bổ sung điều kiện tắt đèn khi phòng đủ sáng (mục 2.7) và
  cho bật chức năng tự tắt khi đi vắng trên trang cài đặt. Với luật quạt hiện tại, quạt tự tắt khi vùng ghế sofa
  trống 2 phút, không còn xét nhiệt độ.
- Khi người rời khỏi phòng thì đèn vẫn sáng, hệ thống chỉ cảnh báo khi xác nhận cả nhà đã đi vắng.
- Ở kịch bản R06, nếu thời gian ra ngoài nhận hàng lâu hơn khoảng 2,5 phút thì hệ thống sẽ cảnh báo.
- Trường hợp cửa chính vừa mở và người đi vào lối sang khu khác, khuất khỏi camera thì hệ thống có thể kết
  luận nhầm là đi vắng. Trường hợp này chưa có kịch bản kiểm tra.

## 4.4. So sánh các mô hình nhận người trên camera thật

Bốn mô hình YOLOv8-pose với kích thước khác nhau được chạy thử trên camera Tapo C222. Mỗi mô hình được chạy với
40 khung hình, mỗi khung hình cách nhau 0,5 giây, trong hình có một người đang ngồi.

**Bảng 4.4. So sánh các mô hình trên camera thật (40 khung hình, máy i7-10610U, chạy CPU)**

| Mô hình | Thời gian/khung | Số khung thấy người (ngưỡng 0,3) | Số khung thấy người (ngưỡng 0,45) | Độ tin cậy trung bình |
|---|---|---|---|---|
| YOLOv8n-pose | khoảng 72 ms | 35/40 | 19/40 | 0,45 |
| YOLOv8s-pose | khoảng 170 ms | 40/40 | 23/40 | 0,46 |
| YOLOv8m-pose | khoảng 406 ms | 40/40 | 33/40 | 0,62 |
| YOLOv8l-pose | khoảng 780 ms | 40/40 | 39/40 | 0,73 |

Nhận xét:

- Trong lần thử này, việc giảm ngưỡng độ tin cậy từ 0,45 xuống 0,3 làm tăng số khung hình phát hiện được người.
  Với YOLOv8n-pose, số khung hình phát hiện tăng từ 19 lên 35 trên tổng số 40 khung hình.
- Trong các mô hình được thử, mô hình lớn hơn cho độ tin cậy trung bình cao hơn nhưng xử lý chậm hơn.
- Mô hình YOLOv8m-pose được chọn làm mặc định vì có độ tin cậy trung bình 0,62 và xử lý được khoảng 2,5 khung
  hình mỗi giây.

Các mô hình YOLO26-pose và RTMO được bổ sung sau, đã chạy được trên camera thật nhưng chưa được đo theo cách
trên nên chưa có số liệu so sánh.

## 4.5. Kết quả xác định tư thế

Mục này ghi lại kết quả thử nghiệm xác định tư thế đã thực hiện trước khi tư thế được ẩn khỏi giao diện và không còn
dùng để điều khiển. Giao diện hiện tại không hiển thị nhãn tư thế.

*[Chèn ảnh: người ngồi và người nằm trên camera thật, có hộp bao]*

**Hình 4.1. Kết quả nhận diện người trên camera thật**

Khi dùng quy tắc theo vị trí các khớp, với camera gắn trần hệ thống nhận sai tư thế nằm thành ngồi như đã nêu ở
mục 3.3.3.

Chức năng dạy tư thế theo mẫu được thử trên 6 ảnh thật, gồm 3 ảnh ngồi và 3 ảnh nằm. Cách thử: lần lượt lấy ra
1 ảnh, dùng 5 ảnh còn lại làm mẫu rồi xác định tư thế của ảnh đã lấy ra. Kết quả:

- Dùng khớp của mô hình YOLOv8m-pose: đúng 6/6 ảnh.
- Dùng khớp của mô hình RTMO-m: đúng 6/6 ảnh.
- Dùng khớp của mô hình YOLO26s-pose: đúng 5/6 ảnh.

Số ảnh thử còn ít nên chưa đánh giá được độ chính xác của chức năng này. Cần quay video ở nhiều vị trí, nhiều
thời điểm khác nhau và gán nhãn để đánh giá đầy đủ.

Do quy tắc theo khớp nhầm nằm thành ngồi và chức năng dạy mẫu mới thử trên 6 ảnh, tư thế chưa đủ tin cậy để
quyết định bật tắt thiết bị. Đồ án vì vậy chỉ dùng vị trí (khu vực) của người trong luật điều khiển; tư thế vẫn
được tính và gửi lên MQTT để phục vụ đánh giá và phát triển sau này.

## 4.6. Kết quả chạy với thiết bị thật

- Camera Tapo C222: hệ thống đọc được hình ảnh, hiển thị trên giao diện kèm hộp bao, số hiệu, khu vực của từng người và các vùng
  (khung xương mặc định tắt). Có thể đổi địa chỉ IP, tài khoản camera và đổi mô hình trên trang cài đặt.
- Ổ cắm Tapo P100: đăng nhập và bật tắt được từ giao diện. Khi bấm nút trực tiếp trên ổ cắm, Hub nhận biết được
  đây là thao tác bằng tay và ghi vào nhật ký.
- ESP32-S3 (kể cả cảm biến MQ-2, HC-SR505, mô-đun rơ-le 4 kênh và khóa cửa): chưa chạy với mạch thật; phần xử lý rò ga phía Hub mới được kiểm tra bằng kiểm thử phần mềm.
- Hệ thống chạy bằng Docker trên một máy tính. Sau khi khởi động lại, khối AI tự chạy lại.

## 4.7. Đánh giá hệ thống

**Bảng 4.5. Đối chiếu mục tiêu và kết quả**

| Mục tiêu | Kết quả | Mức độ |
|---|---|---|
| Phát hiện người, xác định khu vực (tư thế được tính nhưng không dùng điều khiển) | Chạy được trên camera thật; với camera gắn trần tư thế cần dạy mẫu; chưa đo độ chính xác | Đạt một phần |
| Thu thập môi trường, khí ga và điều khiển rơ-le bằng ESP32-S3 | Firmware đã viết, chưa chạy trên mạch | Đạt một phần |
| Bộ xử lý trung tâm suy luận hiện diện và ra quyết định | Đã xây dựng; các bộ Core, Hub và AI có 173 ca kiểm thử đạt | Đạt |
| Điều khiển ổ cắm thương mại qua mạng nội bộ | Chạy thật với Tapo P100 | Đạt |
| Giao diện theo dõi, điều khiển, cài đặt | Hoàn thành | Đạt |
| Bộ kịch bản kiểm thử | 11/12 kịch bản cơ bản và 20/20 kịch bản thực tế từng đạt trên mô phỏng với luật cũ; SC03, SC04 và các kịch bản về quạt (R03, R13, R15, R16, R18) cần viết lại và chạy lại theo luật mới | Đạt một phần |

Ưu điểm:

- Việc kết luận đi vắng dựa trên nhiều nguồn thông tin, khi mất dữ liệu thì không kết luận nhà vắng.
- Có các giới hạn để tránh bật tắt thiết bị liên tục, thao tác bằng tay của người dùng được ưu tiên.
- Mỗi quyết định của hệ thống đều có lý do hiển thị trên giao diện.
- Hệ thống chạy trong mạng nội bộ, không cần card đồ họa, sử dụng các thiết bị phổ thông.
- Có chương trình mô phỏng nên kiểm tra được phần mềm khi chưa có phần cứng.

Hạn chế:

- Chưa đo được độ chính xác nhận diện trên video thật có gán nhãn.
- Chương trình ESP32-S3 chưa được chạy trên mạch thật.
- Với một camera, hệ thống không biết được người đang ở phòng khác.
- Cấu hình mặc định chưa tự động tắt thiết bị theo điều kiện trong phòng; chức năng tắt sau cảnh báo được
  thiết kế nhưng mặc định không bật.
- Giao diện chưa có chức năng đăng nhập, nên ai vào được mạng nội bộ đều mở được khóa cửa.
- Hiện mới có một ổ cắm cho đèn chính; các quạt và khóa cửa nối qua rơ-le nhưng chưa được kiểm tra trên mạch thật.
- Cảnh báo rò ga dùng giá trị ADC thô, chưa hiệu chuẩn ra ppm và chưa thử với khí ga thật. Quạt hút thông thường có thể phát tia lửa khi có ga; lắp đặt thực tế cần quạt chống nổ hoặc van cắt ga.
- Phần học thói quen của người dùng chưa được đưa vào hệ thống và luật bật quạt hiện tại không dùng đến nó.

## 4.8. Kết luận chương 4

Qua kiểm thử, camera và ổ cắm đã hoạt động với hệ thống; các kịch bản điều khiển và cảnh báo được kiểm tra
chủ yếu trên mô phỏng. Kết quả nhận diện người và vị trí mới chỉ là bước đầu, cần thêm dữ liệu thực tế để đánh giá; phần cảm biến khí ga, cảm biến chuyển động, rơ-le 4 kênh và khóa cửa cần được thử trên mạch thật.

---

# KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN

## 1. Kết luận

Sau quá trình tìm hiểu, xây dựng và thử nghiệm, đồ án đạt được các kết quả sau:

- Tìm hiểu được giao thức MQTT, vi điều khiển ESP32-S3, các cảm biến và các mô hình ước lượng tư thế người.
- Thiết kế và xây dựng được hệ thống nhà thông minh gồm khối AI, bộ xử lý trung tâm, giao diện web và chương
  trình cho ESP32-S3.
- Hệ thống đã chạy được với camera Tapo C222 và ổ cắm Tapo P100 trong mạng nội bộ.
- Xây dựng và đánh giá được chức năng xác định tư thế, gồm quy tắc theo vị trí khớp và dạy tư thế theo mẫu cho
  camera gắn trần. Do độ tin cậy chưa đủ (mục 4.5), tư thế chưa được dùng trong luật điều khiển; các luật hiện
  dùng vị trí của người.
- Xây dựng được luật điều khiển đèn chính và quạt phòng khách theo vị trí, có chế độ đêm, quạt theo chuyển động, khóa cửa mở từ trang web, và cảnh báo rò ga bằng MQ-2 kèm quạt hút.
- Xây dựng được 173 ca kiểm thử đơn vị, 32 kịch bản kiểm thử và chương trình mô phỏng phần cứng.

Bên cạnh đó, đồ án vẫn còn các hạn chế đã nêu ở mục 4.7, trong đó hạn chế lớn nhất là chưa đo được độ chính xác
nhận diện trên dữ liệu thật và chưa chạy được mạch ESP32-S3.

## 2. Hướng phát triển

Trong thời gian tới, đề tài có thể được phát triển theo các hướng sau:

- Quay video có gán nhãn để đo độ chính xác nhận diện người và tư thế.
- Khi tư thế đạt độ tin cậy cần thiết, đưa tư thế vào luật điều khiển (ví dụ chỉnh quạt, đèn khi người nằm nghỉ).
- Hoàn thiện mạch ESP32-S3 (MQ-2, HC-SR505, rơ-le 4 kênh, khóa cửa), chạy thử trên mạch thật và hiệu chuẩn ngưỡng khí ga bằng khí ga thật.
- Thay quạt hút thường bằng quạt chống nổ hoặc dùng van cắt ga cho cảnh báo rò ga.
- Viết lại và chạy lại các kịch bản cho luật quạt mới, thêm kịch bản rò ga và chế độ đêm.
- Bổ sung chức năng tự động tắt thiết bị khi không còn người trong phòng.
- Đưa phần học thói quen của người dùng vào hệ thống.
- Bổ sung chức năng đăng nhập cho giao diện và mã hóa dữ liệu truyền qua MQTT.
- Bổ sung cảm biến hoặc camera cho các phòng khác.
- Gửi cảnh báo đến điện thoại của người dùng.
- Huấn luyện lại mô hình với ảnh chụp từ camera gắn trần để tăng độ chính xác.

---

# TÀI LIỆU THAM KHẢO

[1] OASIS, "MQTT Version 3.1.1," OASIS Standard, 2014. [Trực tuyến]. Địa chỉ: https://docs.oasis-open.org/mqtt/mqtt/v3.1.1/mqtt-v3.1.1.html

[2] G. Jocher, A. Chaurasia, J. Qiu, "Ultralytics YOLOv8," 2023. [Trực tuyến]. Địa chỉ: https://github.com/ultralytics/ultralytics

[3] T.-Y. Lin và cộng sự, "Microsoft COCO: Common Objects in Context," trong *European Conference on Computer Vision (ECCV)*, 2014.

[4] P. Lu và cộng sự, "RTMO: Towards High-Performance One-Stage Real-Time Multi-Person Pose Estimation," arXiv:2312.07526, 2023.

[5] N. Dalal, B. Triggs, "Histograms of Oriented Gradients for Human Detection," trong *IEEE Conference on Computer Vision and Pattern Recognition (CVPR)*, 2005.

[6] Espressif Systems, "ESP32-S3 Series Datasheet." [Trực tuyến]. Địa chỉ: https://www.espressif.com

[7] Sensirion, "Datasheet SHT3x-DIS: Humidity and Temperature Sensor."

[8] ROHM Semiconductor, "BH1750FVI: Digital 16bit Serial Output Type Ambient Light Sensor IC," Datasheet.

[9] Microsoft, "ASP.NET Core documentation." [Trực tuyến]. Địa chỉ: https://learn.microsoft.com/aspnet/core

[10] Eclipse Foundation, "Eclipse Mosquitto: An open source MQTT broker." [Trực tuyến]. Địa chỉ: https://mosquitto.org

[11] SQLite Consortium, "SQLite Documentation." [Trực tuyến]. Địa chỉ: https://www.sqlite.org/docs.html

[12] Microsoft, "ONNX Runtime." [Trực tuyến]. Địa chỉ: https://onnxruntime.ai

[13] T. Cover, P. Hart, "Nearest neighbor pattern classification," *IEEE Transactions on Information Theory*, tập 13, số 1, tr. 21–27, 1967.

[14] OpenCV, "OpenCV Documentation." [Trực tuyến]. Địa chỉ: https://docs.opencv.org

*(Ngày truy cập các tài liệu trực tuyến: tháng 11 năm 2026.)*

---

# PHỤ LỤC

## Phụ lục A. Hướng dẫn cài đặt và chạy hệ thống

```bash
# 1. Cài Docker
curl -fsSL https://get.docker.com | sh

# 2. Tải mã nguồn
git clone https://github.com/lethanhsonvsp/SmartHomeAI.git
cd SmartHomeAI

# 3. Chạy toàn bộ hệ thống
docker compose up -d --build
```

Sau đó mở trang cài đặt (`http://<IP máy>:5037/setup`) để nhập địa chỉ và tài khoản camera, đăng nhập ổ cắm và
chỉnh các thông số. Có thể đặt sẵn địa chỉ camera trong tệp `.env`
(`AI_SOURCE=rtsp://<tài khoản>:<mật khẩu>@<IP camera>:554/stream2`) thay vì nhập trên web.

Sau đó mở trình duyệt tại địa chỉ `http://localhost:5037`. Hướng dẫn chi tiết từng bước có trong tệp
`docs/huong-dan-thuc-hien.md` của mã nguồn.

## Phụ lục B. Cấu trúc thư mục mã nguồn

| Thư mục | Nội dung |
|---|---|
| `ai/` | Khối AI (Python): đọc camera, mô hình, tư thế (không dùng điều khiển), vùng |
| `src/SmartHomeAI.Core/` | Thuật toán hiện diện, tự động hóa, cảnh báo, thói quen |
| `src/SmartHomeAI.Hub/` | Hub: MQTT, API, ghi cơ sở dữ liệu, bộ nối P100 |
| `src/SmartHomeAI.Dashboard/` | Giao diện web |
| `firmware/esp32/` | Firmware ESP32-S3 |
| `sim/` | Chương trình mô phỏng và kịch bản |
| `tests/` | Kiểm thử đơn vị và kiểm thử đầu-cuối |
| `docs/` | Tài liệu, mô tả giao thức |
| `infra/` | Cấu hình Mosquitto, câu lệnh tạo bảng, dịch vụ systemd |

## Phụ lục C. Các tham số cấu hình chính

Các tham số dưới đây (trừ hạn dữ liệu và ngưỡng độ tin cậy) chỉnh được trên trang cài đặt, có tác dụng ngay và
được lưu lại sau khi khởi động lại.

| Tham số | Giá trị mặc định | Ý nghĩa |
|---|---|---|
| Ngưỡng tối | 50 lux | Dưới mức này thì coi là tối |
| Ngưỡng tắt đèn khi sáng | 400 lux trong 10 phút | Chỉ áp dụng cho đèn hệ thống tự bật; 0 là không dùng |
| Chế độ đêm | 22 giờ đến 6 giờ (giờ của máy chạy Hub) | Đèn chính không tự bật; hai giá trị bằng nhau là tắt |
| Ngồi ghế bao lâu thì bật quạt | 30 giây | Có người ở vùng ghế sofa liên tục đủ lâu mới bật quạt phòng khách |
| Rời ghế bao lâu thì tắt quạt | 2 phút | Vùng ghế sofa trống liên tục đủ lâu thì tắt quạt |
| Ngưỡng báo rò ga (MQ-2) | 1800 (ADC thô 0 đến 4095) | Từ mức này thì bật còi và quạt hút; hết khi dưới 80% ngưỡng; chỉnh ở thẻ "Cảm biến" |
| Thời gian xác minh đi vắng | 30 giây | Từ `ExitPending` sang `AwayConfirmed` |
| Hạn dữ liệu | 10 giây | Quá hạn thì chuyển `Unknown` |
| Cảnh báo lần đầu | 2 phút | Sau khi xác nhận đi vắng |
| Nhắc lại cảnh báo | 5 phút | |
| Tạm dừng tự động sau lệnh tay | 30 phút | |
| Tự tắt khi đi vắng | Tắt (nếu bật: sau 10 phút) | Chọn đèn, quạt được phép tự tắt |
| Chu kỳ gửi số đo của ESP32-S3 | 10 giây | Đổi được không cần nạp lại firmware |
| Ngưỡng độ tin cậy phát hiện người | 0,3 | |
