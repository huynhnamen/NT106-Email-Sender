# NT106 - Ứng dụng gửi Email qua Gmail SMTP (C# WinForms)

Ứng dụng gửi Email có giao diện sử dụng **C# WinForms (.NET)** kết hợp thư viện **MailKit** & **MimeKit**, hỗ trợ đầy đủ tiếng Việt có dấu (UTF-8 / RFC 2047), đính kèm nhiều tệp tin (MIME multipart/mixed) và hiển thị nhật ký giao thức SMTP (ProtocolLogger).

## Yêu cầu môi trường
- Windows 10/11
- .NET 8.0 SDK (hoặc mới hơn) / Visual Studio 2022
- Gói NuGet: MailKit

## Hướng dẫn chạy
1. Mở file .sln bằng Visual Studio.
2. Restore gói NuGet MailKit (nếu chưa có) và nhấn **F5** để chạy.
3. Tạo **App Password** tại https://myaccount.google.com/apppasswords (không dùng mật khẩu đăng nhập Google thông thường).
4. Nhập Gmail gửi, App Password (16 ký tự), email người nhận, tiêu đề/nội dung tiếng Việt, chọn tệp đính kèm và bấm **Gửi Email**.
