# Ổ cắm Tapo P100 qua LAN

Hub điều khiển ổ cắm trực tiếp trong mạng LAN, không qua đám mây của hãng. Một ổ cắm ứng với một ID
(`light` mặc định, hoặc `fan`). Muốn điều khiển cả đèn lẫn quạt riêng thì cần hai ổ cắm.

## Đăng nhập (cách dùng hằng ngày)

1. Thêm ổ cắm vào app Tapo như bình thường, xem IP của ổ cắm trong app.
2. Trong app Tapo: **Tôi → Tapo Lab → Third-Party Compatibility**, bật lên. Firmware từ năm 2025 chặn mọi
   phần mềm ngoài app nếu mục này tắt.
3. Dashboard → **Cài đặt** → tab **Ổ cắm**: nhập email tài khoản, mật khẩu, IP ổ cắm, bấm **Đăng nhập**.
   Email phân biệt chữ hoa/thường, gõ đúng như trong app (thường là chữ thường hết).

Đăng nhập thành công thì Hub lưu thông tin vào `data/tapo.json` (quyền 600, Git bỏ qua) và tự kết nối lại
sau mỗi lần khởi động. **Đăng xuất** xóa tệp này. Ai có quyền đọc tệp trên máy đều đọc được mật khẩu: giữ an
toàn tài khoản máy và các bản sao lưu.

Đăng nhập sẽ tự tắt ổ cắm mô phỏng, vì ổ giả và ổ thật dùng chung ID.

## Khi đăng nhập lỗi

| Câu báo trên trang Cài đặt (mã) | Nguyên nhân thường gặp | Cách xử lý |
|---|---|---|
| Ổ cắm từ chối đăng nhập (`auth_credentials`) | Firmware TPAP chưa bật Third-Party Compatibility; hoặc sai tài khoản | Bật mục ở bước 2; tài khoản đăng nhập app bằng Google/Apple không có mật khẩu TP-Link, phải đặt mật khẩu trước |
| Email hoặc mật khẩu không khớp (`auth_hash`) | Giao thức KLAP: mã băm email + mật khẩu không khớp. Hay gặp nhất là email gõ chữ hoa | Gõ lại email đúng từng ký tự, kiểm tra mật khẩu |
| Ổ cắm khóa tạm (`auth_locked`) | Đăng nhập sai nhiều lần | Chờ vài phút rồi thử lại |
| Hết thời gian chờ (`timeout`) | Sai IP, khác mạng, ổ cắm mất điện | Kiểm tra IP và mạng. Ổ cắm từng đăng nhập được thì Hub tự thử lại mỗi 60 giây |
| Không giao tiếp được (`device_error`) | Lỗi khác của thư viện | Chạy lệnh kiểm tra bên dưới để xem lỗi gốc |

Hub không tự thử lại khi sai tài khoản, để ổ cắm không bị khóa.

**Ghi chú về giao thức.** Cùng một ổ cắm có thể đổi giao thức theo firmware và cài đặt: khi Third-Party
Compatibility tắt, ổ cắm dùng TPAP và từ chối mọi đăng nhập ngoài app; khi bật, ổ cắm dùng KLAP. Xem ổ cắm
đang dùng giao thức nào (không cần mật khẩu):

```sh
.venv/bin/python -c "import asyncio; from kasa import Discover; print(asyncio.run(Discover.discover_single('<IP ổ cắm>')).config.connection_type)"
```

## Kiểm tra từ terminal

Chạy ở thư mục gốc, mật khẩu được nhập ẩn. Mặc định chỉ đọc trạng thái:

```sh
.venv/bin/python test_p100.py --host <IP ổ cắm>
.venv/bin/python test_p100.py --host <IP ổ cắm> --control on   # bắt nhập YES để xác nhận
```

Kết quả JSON trên stdout. Với lỗi lạ, dòng `tapo_p100: ...` trên stderr là lỗi gốc của thư viện, đã che email
và mật khẩu. Hub không ghi dòng này vào log. Không chạy nhiều chương trình đăng nhập cùng lúc vào một ổ cắm.

## Cấu trúc

- `src/tapo_p100/service.py`: `TapoP100Service(host, username, password, timeout)` dùng thư viện `tapo`
  0.13.0, có `get_status()`, `turn_on()`, `turn_off()`. Đổi lỗi thư viện thành mã ngắn ở bảng trên. Mỗi phiên
  đăng nhập một lần, lỗi thì không tự đăng nhập lại.
- `src/tapo_p100/bridge.py`: tiến trình Python Hub gọi qua stdin/stdout. Tài khoản truyền qua biến môi trường,
  không qua dòng lệnh.
- `src/SmartHomeAI.Hub/TapoP100Adapter.cs`: nhận `home/device/{id}/set`, gửi lệnh qua bridge, công bố trạng
  thái thật lên `home/device/{id}/state`. Lỗi thì không công bố trạng thái giả. Chỉ cho các mã lỗi đã biết đi
  tới log và giao diện.
- API Hub: `GET /api/tapo` (`idle|connecting|connected|error`), `POST /api/tapo/login`, `POST /api/tapo/logout`.

Cấu hình tùy chọn của Hub: `TapoP100:DeviceId` (`light`/`fan`), `TapoP100:SavePath`, `TapoP100:TimeoutSeconds`,
`TapoP100:Python`, `TapoP100:Root` khi chạy ngoài cây dự án. Cách cũ cấp tài khoản qua biến môi trường
(`TapoP100__Enabled=true`, `TAPO_USERNAME`, `TAPO_PASSWORD`, hoặc `tools/run-p100-dashboard.sh`) vẫn chạy,
nhưng không cần nữa khi đã đăng nhập trên web.

Nguồn: [thư viện tapo](https://github.com/mihai-dinculescu/tapo),
[changelog](https://docs.rs/crate/tapo/latest/source/CHANGELOG.md).
