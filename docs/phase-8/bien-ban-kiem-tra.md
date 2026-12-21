# Biên bản kiểm tra Phase 8 — Module đặt vé bản khung

Ngày thử: 21/12/2026 (Asia/Bangkok, UTC+07:00). Máy dev, database `RedRiverEntDev` (LocalDB), nhánh `phase-8`.
Dữ liệu thử ghi "MẪU"/"SAMPLE", đã được người dùng đồng ý và đã xóa sạch bằng SQL sau khi thử. Không gửi email thật:
thư thử đi qua SMTP giả cục bộ cổng 2525, tiến trình dừng sau khi thử. Không ghi dữ liệu khách, token hay mật khẩu vào biên bản.

## 1. Kiểm tra tự động

| Kiểm tra                             | Kết quả                                                        |
| ------------------------------------ | -------------------------------------------------------------- |
| `dotnet test -c Release` (Core)      | 213 đạt, 0 bỏ qua                                              |
| `dotnet test -c Release` (Ticketing) | 160 đạt, 0 bỏ qua (LocalDB có sẵn nên test tích hợp chạy thật) |
| Build Release                        | 0 cảnh báo, 0 lỗi                                              |
| `scripts/format.ps1 -Check`, Razor   | Đạt; `check-razor-format` 57 file đạt                          |
| `scripts/check-tracking.mjs`         | Đạt                                                            |
| `scripts/verify-development.ps1`     | Đạt (health, noindex, Backoffice, trang công khai)             |

Bảng spec mục 9 và test tương ứng: hết vé (`Sold_out_event_rejects_with_sold_out`), 50 yêu cầu đồng thời và hai hạng ngược
thứ tự (`ConcurrencyTests`), ngoài giờ bán và sau khi sự kiện bắt đầu (`Rejects_outside_the_sales_window...`), giá/hạng giả,
hạng sự kiện khác, hạng ngừng dùng, gửi lặp cùng key (`BookingServiceTests`), đơn lưu cùng giao dịch với email, hủy đơn trả
vé, không giảm sức chứa dưới số đang giữ (`BookingAdminTests`), mã truy cập sai (`BookingLookupTests`).

## 2. Trình duyệt và API, hai ngôn ngữ

| Kịch bản                            | Kết quả                                                                                         |
| ----------------------------------- | ----------------------------------------------------------------------------------------------- |
| Bốn trạng thái khối vé (VI và EN)   | Đạt: đang mở (có form), sắp mở, đã đóng, hết vé (không form); đổi trạng thái bằng SQL           |
| Đặt vé không script (form thường)   | Đạt: 303 tới trang xác nhận; gửi lặp cùng key trả cùng đơn                                      |
| Đặt vé có script (JSON)             | Đạt: 201 kèm địa chỉ trang xác nhận                                                             |
| Trường mồi                          | Đạt: 201 giả, không lưu đơn                                                                     |
| Số vé sai, quá mức, hạng hết        | Đạt: 400 kèm lỗi theo trường; 409 khi hết vé                                                    |
| Vượt tần suất (10 lượt / 10 phút)   | Đạt: lượt thứ 11 trở đi 429                                                                     |
| Đoán mã đơn, thiếu hoặc sai token   | Đạt: 404 như nhau                                                                               |
| SMTP chưa cấu hình rồi bật SMTP giả | Đạt: đơn vẫn lưu, thư thử lại; khi SMTP sẵn sàng 4/4 thư tới SMTP giả, trạng thái Sent          |
| Màn hình 375 px                     | Đạt: không cuộn ngang, thứ tự Tab hợp lý (số lượng, họ tên, điện thoại, email, ghi chú, đồng ý) |

## 3. Phân quyền khu `/quan-ly-ve` (ba tài khoản MẪU, qua API và cookie)

| Người dùng     | Trang đọc và CSV  | POST cấu hình, hạng, trạng thái | POST thiếu antiforgery |
| -------------- | ----------------- | ------------------------------- | ---------------------- |
| Chưa đăng nhập | 302 tới đăng nhập | —                               | —                      |
| Biên tập viên  | 403               | 403                             | 403                    |
| Xem đơn vé     | 200               | 403 (gọi thẳng POST)            | 403                    |
| Quản lý vé     | 200               | 302 thành công                  | 400                    |

Khu quản lý: tạo hạng, giảm sức chứa dưới số đang giữ (bị từ chối), xóa hạng có đơn (bị từ chối), đổi trạng thái
Contacted → Paid → Cancelled (hủy cần ghi chú), đổi sai phiên bản (`stale`), id không có (404), xuất CSV (BOM UTF-8, đúng
bộ lọc), header `no-store`, `noindex`, `no-referrer`.

## 3b. Rà code (code-review mức vừa, trọng tâm bán vượt, bỏ qua quyền, rò rỉ, CSV, antiforgery, tần suất)

Không có lỗi quan trọng. Lỗi nhỏ chưa sửa:

- Ngày giờ nhập sai định dạng ở cấu hình bán vé bị đọc thành trống (không giới hạn thời gian) thay vì báo lỗi.
- Xuất CSV cắt ở 5000 dòng không cảnh báo.
- Mỗi yêu cầu khu quản lý tra quyền hai lần.
- Giới hạn tần suất theo IP kết nối; sau proxy cần `ForwardedHeaders` (Phase 11).

## 4. Dọn dữ liệu thử

Đã xóa trong giao dịch có kiểm tra: 0 đơn, 0 dòng vé, 0 lịch sử, 0 hạng, 0 cấu hình bán, 0 thư `booking-%`; 3 tài khoản MẪU
(kèm token và nhóm) xóa bằng SQL, còn 11 tài khoản cũ không đụng tới.

## 5. Chưa kiểm tra

- Ảnh chụp màn hình không lưu vào repo (chỉ xem trực tiếp trong phiên).
- Trình đọc màn hình, điện thoại thật (Phase 10); email thật qua SMTP máy chủ và IP thật sau proxy (Phase 11).
- Thử cạnh tranh nhiều trình duyệt cùng lúc: đã có test tích hợp 50 yêu cầu đồng thời thay thế.
