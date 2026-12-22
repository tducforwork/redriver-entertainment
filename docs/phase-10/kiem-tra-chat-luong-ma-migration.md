# Kiểm tra chất lượng mã và migration (P10-T04)

**Ngày:** 22/12/2026 (Asia/Bangkok, UTC+07:00). **Môi trường:** máy phát triển, LocalDB `MSSQLLocalDB` (SQL Server 2025 Express),
.NET SDK 10.0.404, Node 24, website bản Release. **Nhánh:** `phase-10`.
**Công cụ:** [check-migration.mjs](../../scripts/check-migration.mjs) (xem trước theo mặc định; chỉ ghi vào
`RedRiverEntMigEmpty`, `RedRiverEntMigData`; người dùng đồng ý chạy thật trong chat 22/12/2026).

## 1. Chất lượng mã

| Nội dung                     | Lệnh                                                    | Kết quả | Bằng chứng                                                                                                                                                |
| ---------------------------- | ------------------------------------------------------- | ------- | --------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Build Release                | `dotnet build -c Release`                               | Đạt     | 0 cảnh báo, 0 lỗi                                                                                                                                         |
| Test C#                      | `dotnet test -c Release`                                | Đạt     | Core 279, Ticketing 160 (bằng mốc Phase 9)                                                                                                                |
| Test script                  | `node --test scripts/*.test.mjs`                        | Đạt     | 150 mốc Phase 9; nay thêm test-target (3) và check-migration (6)                                                                                          |
| Kiểm tra tổng                | `npm run check`                                         | Đạt     | định dạng, Razor, uSync, theo dõi, thiết kế, TS                                                                                                           |
| Định dạng C#                 | `dotnet format --verify-no-changes`                     | Đạt     | thoát mã 0                                                                                                                                                |
| Gói NuGet có lỗ hổng         | `dotnet list package --vulnerable --include-transitive` | Đạt     | 5 dự án: không có gói bị báo                                                                                                                              |
| Gói npm có lỗ hổng (runtime) | `npm audit --omit=dev`                                  | Đạt     | 0 lỗ hổng                                                                                                                                                 |
| Quét bí mật trong Git        | `git grep` mẫu mật khẩu/khóa/chuỗi kết nối/khóa riêng   | Đạt     | không có giá trị bí mật; 5 dòng khớp chỉ là tên biến (`CancellationToken`, `AccessToken`); không có chuỗi kết nối trong `appsettings*.json` được theo dõi |

**Tiêu đề bảo mật (rà cấu hình hiện có):** mã chỉ đặt `X-Robots-Tag` (môi trường không phải Production), và
`Referrer-Policy: no-referrer` ở khu quản lý vé và trang xác nhận đơn. **Chưa có** tiêu đề toàn trang: `Content-Security-Policy`,
`Strict-Transport-Security`, `X-Content-Type-Options`, chống nhúng khung. Ghi vào sổ tồn đọng, mức _Phải sửa trước công bố_
(có thể đặt ở `web.config` của IIS khi triển khai, Phase 11).

## 2. Migration trên database tạm

Chuỗi kết nối truyền qua biến môi trường của tiến trình website, không ghi ra tệp hay log. Mọi database tạm và tệp tạm đã
bị xóa sau khi chạy (kiểm tra: `sys.databases` không còn tên `RedRiverEntMig*`, cổng 5192 không còn nghe).

| Kịch bản                                         | Việc kiểm                                                                           | Kết quả |
| ------------------------------------------------ | ----------------------------------------------------------------------------------- | ------- |
| **empty:** database trống                        | Khởi động website, Umbraco tự cài, uSync Settings nhập lần đầu                      | Đạt     |
|                                                  | Schema `ticketing` có 6 bảng; `__EFMigrationsHistory` có `InitialTicketing`         | Đạt     |
|                                                  | Có `rrConsultRequest`, `rrEmailOutbox`; bốn nhóm quyền `rr*` (4/4); hai ngôn ngữ    | Đạt     |
|                                                  | `/umbraco` trả HTTP 200                                                             | Đạt     |
| **data:** bản sao `RedRiverEntDev`               | `BACKUP ... COPY_ONLY, CHECKSUM` (chỉ đọc) rồi `RESTORE` thành `RedRiverEntMigData` | Đạt     |
|                                                  | Khởi động website lần 1 và lần 2: số dòng 10 bảng không đổi; `/vi/` HTTP 200        | Đạt     |
|                                                  | Áp script EF idempotent lên bản này: số dòng không đổi                              | Đạt     |
| **script:** script EF idempotent, database trống | Áp lần 1 và lần 2: 6 bảng `ticketing`; không tạo `dbo.rrEmailOutbox`                | Đạt     |

Số dòng bản sao trước khi khởi động (chỉ số lượng): `umbracoNode` 186, `umbracoContentVersion` 169, `umbracoUser` 11,
`ticketing.TicketEvents` 3, `ticketing.TicketTiers` 5, `rrConsultRequest` 0, `rrEmailOutbox` 0, `ticketing.Bookings` 0,
`BookingItems` 0, `BookingEvents` 0.

## 3. Lỗi gặp khi chạy và cách xử lý (ghi để chạy lại không vấp)

- `COMPRESSION` không hỗ trợ trên LocalDB Express → bỏ tùy chọn (ảnh hưởng cả diễn tập sao lưu ở Task 3).
- `RESTORE ... WITH MOVE` vào thư mục tạm của Windows và dùng dấu `/` bị lỗi 5105 → đặt tệp dữ liệu ở thư mục dữ liệu mặc
  định của LocalDB (`SERVERPROPERTY('InstanceDefaultDataPath')`) và dùng dấu `\`.
- **Lần chạy đầu của kịch bản data báo "Đạt" sai:** truy vấn kiểm tra bảng thiếu `SET NOCOUNT ON` nên không đọc được số
  dòng nào (`{}`), phép so sánh rỗng luôn đúng. Đã sửa, thêm `requireCounts` (từ chối kết quả rỗng) có test, rồi chạy lại.

## 4. Chưa kiểm tra / giới hạn

- Lần chạy đầu dev chưa có đơn vé. **Đã chạy lại kịch bản `data` ngày 22/12/2026** sau khi e2e (T01) tạo đơn thử (người dùng đồng ý
  trong chat): trước khi khởi động `umbracoNode` 186, `umbracoContentVersion` 169, `umbracoUser` 11, `rrConsultRequest` 2, `rrEmailOutbox` 3,
  `TicketEvents` 3, `TicketTiers` 5, `Bookings` 1, `BookingItems` 1, `BookingEvents` 1; hai lần khởi động và áp script EF idempotent đều
  giữ nguyên số dòng, `/vi/` HTTP 200. Kết quả: **Đạt** (có đơn vé).
- `/vi/` chỉ kiểm không lỗi 5xx và HTTP 200, chưa so nội dung trang giữa hai lần khởi động.
- LocalDB Express, một máy: chưa kiểm trên SQL Server thật của staging/production (Phase 11).
