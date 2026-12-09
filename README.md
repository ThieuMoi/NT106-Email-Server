# Hướng dẫn sử dụng Gmail SMTP Sender để gửi Email

Tài liệu này hướng dẫn từng bước cách chuẩn bị tài khoản Gmail, điền thông tin trên giao diện `MainForm` và gửi email thành công bằng ứng dụng **Gmail SMTP Sender**.

---

## 1. Chuẩn bị: Tạo Gmail App Password

Google không cho phép đăng nhập SMTP bằng mật khẩu Gmail thông thường. Bạn cần tạo **App Password** (16 ký tự):

1. Đăng nhập tài khoản Google của bạn và bật **Xác minh 2 bước (2-Step Verification)** tại [myaccount.google.com/security](https://myaccount.google.com/security).
2. Truy cập trang tạo mật khẩu ứng dụng: [myaccount.google.com/apppasswords](https://myaccount.google.com/apppasswords).
3. Nhập tên ứng dụng (ví dụ: `GmailSender` hoặc `NT106 Mail`) rồi nhấn **Create**.
4. Sao chép chuỗi **16 ký tự** được tạo ra (có thể giữ hoặc bỏ dấu cách đều được, ứng dụng tự động loại bỏ khoảng trắng khi gửi).

---

## 2. Chạy ứng dụng

Mở terminal tại thư mục dự án và chạy:

```powershell
dotnet run
```

Hoặc mở file `GmailSender.csproj` trong Visual Studio và nhấn **Start (F5)**.

---

## 3. Các bước gửi Email trên giao diện

Trên cửa sổ **Gmail SMTP Sender - NT106**, điền lần lượt các thông tin sau:

1. **From**: Nhập địa chỉ Gmail dùng để gửi (ví dụ: `tenban@gmail.com`).
2. **App Password**: Dán chuỗi 16 ký tự App Password đã tạo ở Bước 1 (ký tự được ẩn bằng dấu `*`).
3. **To**: Nhập địa chỉ email người nhận.
   - Nếu gửi cho **nhiều người**, ngăn cách các địa chỉ bằng dấu phẩy `,` hoặc dấu chấm phẩy `;` (ví dụ: `a@gmail.com, b@gmail.com`).
4. **Subject**: Nhập tiêu đề email *(bắt buộc)*. Hỗ trợ đầy đủ tiếng Việt có dấu (UTF-8).
5. **Body**: Nhập nội dung email (hỗ trợ nhiều dòng, nhấn `Enter` để xuống dòng và tiếng Việt có dấu).
6. **Đính kèm** *(không bắt buộc)*:
   - Nhấn **Chọn tệp đính kèm** để chọn một hoặc nhiều tệp từ máy tính.
   - Muốn bỏ tệp nào, chọn tệp đó trong danh sách rồi nhấn **Xóa tệp**.
7. Nhấn **Gửi Email**:
   - Trong lúc gửi, trạng thái ở góc dưới bên trái hiển thị `"Đang gửi..."` và các ô nhập tạm thời bị khóa để tránh bấm nhầm.
   - Khi gửi thành công, trạng thái đổi thành `"Gửi email thành công!"` và hiện hộp thoại xác nhận.

> **Mẹo**: Nhấn **Xóa nội dung (Clear)** để xóa nhanh `To`, `Subject`, `Body` và danh sách tệp đính kèm khi muốn soạn thư mới (giữ nguyên `From` và `App Password`).

---

## 4. Thông số kết nối SMTP đang dùng

Ứng dụng gửi thư qua `EmailService` với cấu hình:
- **Máy chủ SMTP**: `smtp.gmail.com`
- **Cổng (Port)**: `587` (`EnableSsl = true` / STARTTLS)
- **Mã hóa nội dung**: `UTF-8` cho tiêu đề, nội dung và tên tệp đính kèm
- **Timeout**: `30 giây` (`30_000 ms`)

---

## 5. Xử lý một số lỗi thường gặp

| Thông báo lỗi | Nguyên nhân | Cách khắc phục |
|---|---|---|
| *Xác thực Gmail thất bại...* (lỗi SMTP `535`) | Sai email `From`, dùng mật khẩu Gmail thường thay vì App Password, hoặc chưa bật xác minh 2 bước | Kiểm tra lại email `From` và tạo lại App Password 16 ký tự tại `myaccount.google.com/apppasswords` |
| *Địa chỉ email người gửi/nhận không hợp lệ* | Email sai cú pháp hoặc dư ký tự lạ | Kiểm tra lại định dạng email, đảm bảo các email trong ô `To` cách nhau bằng `,` hoặc `;` |
| *Không tìm thấy tệp đính kèm* | Tệp đã bị xóa hoặc di chuyển sau khi chọn | Nhấn **Xóa tệp** và chọn lại tệp đính kèm |
| *Lỗi gửi email qua SMTP* / Timeout | Mất kết nối mạng hoặc tường lửa/mạng chặn cổng `587` | Kiểm tra kết nối Internet và đảm bảo cổng `587` không bị chặn |
