# Hướng dẫn cho AI làm việc với dự án Red River Entertainment

@AGENTS.md

## Việc vận hành thường gặp

Tài liệu vận hành (`docs/van-hanh/dung-local.md`, `deploy.md`, `ghi-chu-phat-hanh.md`) được viết dần từ Phase 2 và Phase
11, theo mẫu dự án redriverco. Khi chưa có, xem bản tương ứng ở `C:\asp\redriver-website\docs\van-hanh` để tham khảo,
không chạy script của redriverco cho dự án này.

Quy tắc khi vận hành:

- Script có chế độ xem trước thì chạy xem trước, báo kết quả cho người dùng rồi mới chạy thật.
- Thao tác ghi đè database, ảnh hoặc dữ liệu đơn vé phải được người dùng đồng ý trong chat ngay trước khi chạy.
- Không in, không ghi vào file trong repo hay nhật ký: token, mật khẩu SQL, SMTP, `web.config` của máy chủ, dữ liệu khách.
