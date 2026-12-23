# Sao lưu và phục hồi

**Task:** P10-T05. **Cập nhật:** 22/12/2026. Quy trình đã diễn tập trên LocalDB (development); **chưa diễn tập trên hạ tầng
thật** (Phase 11). Nơi lưu, thời hạn giữ và người chịu trách nhiệm là **chờ công ty**.

## 1. Cần sao lưu gì

| Thứ                         | Nơi                                                                                    | Ghi chú                                                                            |
| --------------------------- | -------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------- |
| Database (Umbraco + đặt vé) | SQL Server; schema `dbo` (Umbraco, tư vấn, hàng đợi thư) và `ticketing` (đơn, hạng vé) | Một database duy nhất; **đơn vé và dữ liệu khách nằm ở đây**                       |
| Media                       | `wwwroot/media` (hoặc đường dẫn cấu hình cho Media)                                    | Ảnh, tệp người dùng tải lên; không nằm trong Git                                   |
| Cấu hình và bí mật          | Biến môi trường / cấu hình máy chủ                                                     | Lưu theo quy trình quản lý bí mật của công ty, không lưu cạnh bản sao lưu database |
| Mã và uSync                 | Git, thư mục `uSync/v17` trong bản phát hành                                           | Đã có trong Git; không cần sao lưu riêng                                           |

## 2. Quy trình

**Trước khi nâng cấp hoặc triển khai:** sao lưu database và Media, kiểm tra bản lưu, rồi mới triển khai.

1. `BACKUP DATABASE [<tên>] TO DISK = N'<đường dẫn>' WITH CHECKSUM, INIT` (dùng `COPY_ONLY` nếu muốn không ảnh hưởng chuỗi
   sao lưu đang chạy; **`COMPRESSION` không dùng được trên bản Express/LocalDB**, dùng được trên bản Standard trở lên).
2. `RESTORE VERIFYONLY FROM DISK = N'<đường dẫn>' WITH CHECKSUM` để kiểm bản lưu.
3. Nén Media: `Compress-Archive -Path '<thư mục media>\*' -DestinationPath '<media.zip>'`. Lưu **cùng thời điểm** với bản lưu
   database để ảnh khớp với nút Media trong database.
4. Chép bản lưu sang nơi khác máy chủ (nơi lưu do công ty chọn).

**Phục hồi:**

1. Dừng website (hoặc đặt trang bảo trì) để không ghi thêm đơn.
2. `RESTORE DATABASE ... FROM DISK = ... WITH MOVE ..., REPLACE`; với diễn tập, phục hồi sang **tên khác** để không ghi đè
   database đang chạy.
3. Giải nén Media về đúng thư mục; kiểm số tệp.
4. Khởi động website trỏ vào database phục hồi; kiểm `/vi/`, đăng nhập Backoffice, `/quan-ly-ve`, một đơn mẫu.
5. Phục hồi sang máy khác: nhập lại mật khẩu SMTP ở mục Tư vấn, tab “Gửi thư (SMTP)” (khóa mã hóa gắn với máy cũ).
6. Migration Umbraco và đặt vé tự chạy khi khởi động và không đổi dữ liệu đã có (đã kiểm ở
   [P10-T04](../phase-10/kiem-tra-chat-luong-ma-migration.md)).

**Quay lại bản trước (rollback) sau triển khai lỗi:** triển khai lại bản mã trước; nếu migration đã chạy và bản mã cũ không
tương thích với schema mới, phục hồi bản sao lưu database trước khi triển khai. Đơn nhận được **sau** thời điểm sao lưu sẽ
mất khi phục hồi: trước khi phục hồi, xuất danh sách đơn mới từ `/quan-ly-ve` hoặc từ bản sao database hỏng.

## 3. Công cụ diễn tập

`node scripts/rehearse-backup.mjs` (xem trước theo mặc định, `--execute` để chạy thật): chỉ phục hồi vào database
`RedRiverEntDev_Restore`, từ chối mọi tên khác, xóa bản phục hồi và tệp tạm khi xong, không in dữ liệu khách. Chỉ chạy ở máy
phát triển với LocalDB.

## 4. Chờ công ty quyết định

- Nơi lưu bản sao lưu (ổ khác, chia sẻ mạng, dịch vụ đám mây) và mã hóa.
- Tần suất (đề xuất: database hằng ngày, thêm bản lưu nhật ký giao dịch nếu bản SQL Server hỗ trợ; Media hằng tuần và trước
  mỗi lần triển khai) và thời hạn giữ.
- Người chịu trách nhiệm sao lưu và người được phép phục hồi.
- Mục tiêu thời gian phục hồi (RTO) và mức mất dữ liệu chấp nhận được (RPO).
