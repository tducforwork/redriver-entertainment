# Ma trận quyền và quy trình duyệt — kết quả thử

**Ngày thử:** 19/12/2026 (Asia/Bangkok, UTC+07:00). **Task:** P03-T05. **Căn cứ:** kế hoạch website mục 4.6,
[thiết kế Phase 3](../superpowers/specs/2026-12-19-phase-3-mo-hinh-noi-dung-design.md) mục 6. Thử trên database phát
triển local, gọi qua Management API bằng bốn tài khoản thử (mật khẩu ngẫu nhiên, không lưu; đã khóa sau khi thử).

## 1. Nhóm quyền

| Vai trò       | Nhóm              | Khu vực         | Quyền tài liệu                                                |
| ------------- | ----------------- | --------------- | ------------------------------------------------------------- |
| Quản trị viên | `admin` (có sẵn)  | Tất cả          | Tất cả                                                        |
| Người duyệt   | `rrReviewer`      | Nội dung, Media | Sửa, xuất bản, gỡ, xóa, di chuyển, sắp xếp, đăng ký thông báo |
| Biên tập viên | `rrEditor`        | Nội dung, Media | Đọc, tạo, sửa nháp, khôi phục phiên bản                       |
| Quản lý vé    | `rrTicketManager` | Không           | Không (dùng cho `/quan-ly-ve` ở Phase 8)                      |
| Xem đơn vé    | `rrTicketViewer`  | Không           | Không (dùng cho `/quan-ly-ve` ở Phase 8)                      |

- Định nghĩa ở `src/RedRiver.Entertainment.Core/Security/EditorialRoles.cs`, có test.
- Tạo bằng package migration `EntertainmentMigrationPlan`; nhóm đã có thì không bị ghi đè.
- Không dùng các nhóm mặc định `editor`, `writer` của Umbraco cho tài khoản thật.
- “Cấu hình website” chỉ đọc với Biên tập viên và Người duyệt, đặt bằng quyền theo node (`lockSettings` trong
  `scripts/seed-noi-dung.mjs`). Trên Staging/Production phải đặt tay, xem [quy trình schema](../van-hanh/quy-trinh-schema.md).

## 2. Kết quả thử (mã HTTP)

| Thao tác             | Biên tập viên | Người duyệt | Quản lý vé | Xem đơn vé |
| -------------------- | ------------- | ----------- | ---------- | ---------- |
| Đọc trang            | 200           | 200         | 403        | 403        |
| Lưu nháp             | 200           | 200         | 403        | 403        |
| Sửa Cấu hình website | 403           | 403         | 403        | 403        |
| Xuất bản             | 403           | 200         | 403        | 403        |
| Gỡ xuất bản          | 403           | 200         | 403        | 403        |
| Chuyển vào thùng rác | 403           | 200         | 403        | 403        |
| Đọc Media            | 200           | 200         | 403        | 403        |
| Đọc người dùng       | 403           | 403         | 403        | 403        |
| Đọc Data Type        | 403           | 403         | 403        | 403        |

Cả bốn tài khoản đăng nhập được; hai nhóm vé không vào được khu vực nào.

## 2b. Luật chặn thêm sau rà soát

Quyền theo nhóm của Umbraco không diễn đạt được hai điều dưới đây, nên có thêm
`src/RedRiver.Entertainment.Web/Content/ProtectionGuard.cs`:

| Thử                                                     | Kết quả            |
| ------------------------------------------------------- | ------------------ |
| Tạo Trang chủ hoặc Cấu hình website thứ hai (cả ba vai) | 400                |
| Biên tập viên di chuyển, bỏ media vào thùng rác         | 400, kèm thông báo |
| Người duyệt bỏ media vào thùng rác                      | 200                |

- Chỉ Quản trị viên sửa được “Cấu hình website”, kể cả trên máy chủ chưa đặt quyền theo node.
- **Giới hạn của Umbraco:** biên tập viên vẫn thay được file của một media đang dùng và thấy ngay trên website.

## 3. Thông báo duyệt

Email ghi ra thư mục thử (`Smtp:DeliveryMethod = SpecifiedPickupDirectory`, đặt bằng biến môi trường cho riêng lần chạy);
SMTP thật thuộc Phase 7.

- Người duyệt đăng ký “update” ở mục Tin tức; biên tập viên lưu một bài bên trong: 1 email gửi tới người duyệt.
- Umbraco cần `WebRouting:UmbracoApplicationUrl` ở mỗi môi trường để gửi được thông báo.

## 4. Chưa kiểm tra

- Chưa xem bằng mắt các nút trong Backoffice; chưa thử xem trước bản nháp (chưa có template, Phase 4).
- Tab “Gửi thư (SMTP)” trong mục Tư vấn: chỉ nhóm quản trị; nhóm Tiếp nhận tư vấn bị từ chối (403), đã kiểm 23/12/2026.
- “Biên tập viên không thấy dữ liệu tư vấn, đơn vé” kiểm đủ ở Phase 7, 8 khi có dữ liệu.
