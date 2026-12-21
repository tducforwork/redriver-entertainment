# Biên bản kiểm tra Phase 7 — Liên hệ và form tư vấn

Ngày thử: 21/12/2026 (Asia/Bangkok, UTC+07:00). Máy dev, database `RedRiverEntDev` (LocalDB), ứng dụng build Debug nhánh
`phase-7`. Mọi dữ liệu thử có tên bắt đầu bằng "MẪU" hoặc dùng địa chỉ `@example.com`. Máy chủ SMTP là một chương trình
giả nghe cổng 2525 (nằm ngoài repo, chỉ ghi người nhận, người trả lời và độ dài tiêu đề, không ghi nội dung thư).
Không gửi email thật. Không có dữ liệu khách thật.

## 1. Kết quả chạy toàn bộ

| Lệnh                                      | Kết quả                                                                     |
| ----------------------------------------- | --------------------------------------------------------------------------- |
| `dotnet test`                             | Đạt: Core 196/196, Ticketing 1/1                                            |
| `npm run check`                           | Đạt (format, Razor, kiểm tra script, uSync, theo dõi, thiết kế, TypeScript) |
| `node --test scripts/*.test.mjs`          | Đạt: 101/101                                                                |
| `node scripts/check-tracking.mjs`         | Đạt: 12 phase, 74 task, 28 hoàn thành                                       |
| `npm run check:ts` (có cả Backoffice)     | Đạt                                                                         |
| `npm run build:assets` (có cả Backoffice) | Đạt, có `consult.js`, `recipients.js`, `umbraco-package.json`               |

Chưa có project test dùng database: các ca có database, SMTP, hai tiến trình chỉ thử tay như dưới đây.

## 2. Ma trận thử form và endpoint

Dùng trình duyệt trong ứng dụng, `curl` và script Node (`POST /api/contact`, có mã chống giả mạo thật lấy từ trang).

| Ca                                       | Cách thử                                                 | Kết quả thật                                                                      |
| ---------------------------------------- | -------------------------------------------------------- | --------------------------------------------------------------------------------- |
| Chỉ email                                | Trình duyệt và API                                       | 201, lưu, thư tới hộp thư của nhu cầu (`hall` → hộp thư riêng)                    |
| Chỉ điện thoại                           | API và gửi không script                                  | 201, lưu, thư tới hộp thư chung, không có `Reply-To`                              |
| Thiếu cả email và điện thoại             | API và trình duyệt                                       | 400 `email: required`, `phone: required`; danh sách lỗi cạnh form                 |
| Email sai, điện thoại ngắn               | API                                                      | 400 `email: format`, `phone: short`                                               |
| Nội dung ngắn, thiếu tên, nhu cầu lạ     | API                                                      | 400 `message: short`, `name: required`, `need: format`                            |
| Thiếu đồng ý                             | API                                                      | 400 `consent: required`                                                           |
| Lỗi từng trường, tiếng Việt              | Trình duyệt, form trống                                  | Đạt: năm dòng tóm tắt có tên trường, focus về hộp thông báo, ô lỗi `aria-invalid` |
| Lỗi từng trường, tiếng Anh               | API và nhãn trang `/en/contact/`                         | Đạt: nhãn và thông báo tiếng Anh; mã lỗi giống tiếng Việt                         |
| Dữ liệu giữ nguyên khi lỗi               | Gửi không script thiếu trường                            | Đạt: trang dựng lại với giá trị đã nhập                                           |
| Gửi lặp: nhấn hai lần rất nhanh          | Trình duyệt (hai lần `click` và một lần `requestSubmit`) | Đạt: đúng 1 dòng trong database                                                   |
| Gửi lặp: cùng `key`                      | API                                                      | 201 cả hai lần; 1 dòng, 1 thư                                                     |
| Gửi lặp: `key` mới, cùng nội dung        | API (trong 10 phút)                                      | 201; không thêm dòng (gộp theo mã băm nội dung)                                   |
| Tải lại sau khi gửi không script         | `curl`                                                   | POST 302; lần GET đầu có thông báo thành công, lần GET sau không còn              |
| Trường mồi `rrExtra` có chữ              | API                                                      | 201 với khách; lưu trạng thái Spam, không có thư                                  |
| Vượt 10 lượt                             | API, 14 lượt liên tiếp                                   | 3 lượt đầu 201 (còn dư từ ca trước), các lượt sau 429; lỗi sai cũng tính vào hạn  |
| Thân hơn 64 KB                           | API                                                      | 413 `request`                                                                     |
| Thiếu hoặc sai mã chống giả mạo          | API                                                      | 400 `token`                                                                       |
| Công tắc `AcceptSubmissions=false`       | Tiến trình riêng, API và trang                           | API 503 `closed`; trang không có form, có thông báo và khối thông tin (VI, EN)    |
| Gửi có script, thành công                | Trình duyệt                                              | Đạt: xóa form, đổi mã gửi, hiện thông báo, focus về thông báo                     |
| Không script                             | `curl` (POST form thường)                                | Đạt: 302 về trang, thông báo thành công một lần; lỗi 400 trả trang kèm lỗi        |
| `?need=hall&topic=<mã thật>`             | Trình duyệt                                              | Nhu cầu chọn sẵn, chủ đề điền tên "Hội trường lớn"                                |
| `?need=zzz`, `?topic=<script>`, topic lạ | `curl`                                                   | Bỏ giá trị lạ; không có `<script>` hay thẻ lạ trong HTML                          |
| Bản đồ khi nhấn                          | Mã                                                       | Chưa có địa điểm có bản đồ nhúng trong nội dung mẫu: nút ẩn, không có iframe      |
| Màn hình hẹp 360 px                      | Trình duyệt, đổi cỡ                                      | Không tràn ngang; thứ tự Tab đúng (mồi bị bỏ qua)                                 |
| Bàn phím                                 | Trình duyệt, kiểm tra thứ tự Tab                         | Đạt về thứ tự và nhãn; chưa thử trình đọc màn hình (Phase 10)                     |

## 3. Hàng đợi email và worker

| Ca                           | Cách thử                                                              | Kết quả thật                                                         |
| ---------------------------- | --------------------------------------------------------------------- | -------------------------------------------------------------------- |
| Gửi thành công qua worker    | Gửi một yêu cầu, chờ worker                                           | Thư `Sent`, một lượt; người nhận đúng; `Reply-To` là email khách     |
| SMTP tắt rồi bật             | Dừng SMTP giả, gửi yêu cầu, bật lại                                   | Lượt 1: `SocketException`, hẹn lại sau 1 phút; lượt 2 sau đó: `Sent` |
| Hai worker cùng chạy         | Hai tiến trình (cổng 5181 và 5182), gửi 8 yêu cầu có email khác nhau  | 8 thư, mỗi người trả lời đúng 1 thư; không gửi trùng                 |
| Gửi lại ở Backoffice         | API `resend`                                                          | 200, thư về hàng chờ rồi được gửi                                    |
| Lưu yêu cầu khi email lỗi    | Cùng ca SMTP tắt                                                      | Yêu cầu đã lưu trước, khách vẫn nhận 201                             |
| Log không chứa dữ liệu khách | Tìm tên, email, điện thoại, nội dung thử trong log Umbraco và console | Không có. Chỉ có id, mã kết quả, tên loại lỗi                        |

## 4. Quyền Backoffice (mục "Tư vấn")

Thử bằng Management API với ba tài khoản MẪU (đã hỏi người dùng trước khi tạo).

| Tài khoản (nhóm)               | Khu vực thấy được | `GET requests`, `GET recipients` | Ghi chú                                                                                                       |
| ------------------------------ | ----------------- | -------------------------------- | ------------------------------------------------------------------------------------------------------------- |
| Biên tập viên (`rrEditor`)     | Nội dung, Media   | 403                              | Không thấy khu vực Tư vấn                                                                                     |
| Người duyệt (`rrReviewer`)     | Nội dung, Media   | 403                              | Không thấy khu vực Tư vấn                                                                                     |
| Tiếp nhận tư vấn (`rrConsult`) | Chỉ Tư vấn        | 200                              | Lọc theo nhu cầu, xem chi tiết, đổi trạng thái kèm ghi chú, gửi lại, lưu người nhận đều 200; cây tài liệu 403 |

Thêm: lưu người nhận có địa chỉ sai trả 400 kèm danh sách địa chỉ sai, không lưu gì; `DELETE` yêu cầu trả 404 (không có
đường dẫn); đổi trạng thái sai trả 400; yêu cầu không có trả 404. Tài khoản quản trị xem được toàn bộ.

Migration `rre-consult-2` đã chạy ở dev: nhóm `rrConsult` có đúng khu vực Tư vấn và không có nút gốc nội dung, media; nhóm
quản trị có thêm khu vực Tư vấn.

**Chưa kiểm tra:** giao diện Backoffice trên trình duyệt (danh sách, chi tiết, tab Người nhận): cần đăng nhập quản trị,
mật khẩu không nhập vào trình duyệt. Đã kiểm tra bản build tồn tại, được phục vụ (200) và kiểu TypeScript đạt.
Việc này gộp vào kiểm tra Backoffice ở Phase 10.

## 5. Phát hiện khi thử

- Trang Liên hệ khi công tắc tắt không hiện thông báo (chỉ hiện sau một lượt gửi). Đã sửa: luôn hiện thông báo khi không
  có form.
- Thông báo "gọi hotline" chưa kèm số vì nội dung mẫu chưa có số hotline: cần nội dung thật.

## 6. Dữ liệu thử còn lại ở dev

Database `RedRiverEntDev`: 20 yêu cầu MẪU (1 Spam), 19 thư (17 đã gửi), ba tài khoản MẪU đã vô hiệu hóa
(`mau.bientap@…`, `mau.nguoiduyet@…`, `mau.tuvan@…`; Umbraco không cho xóa tài khoản đã đăng nhập, chỉ vô hiệu hóa).
Cấu hình người nhận mẫu `@example.com` đã lưu qua Backoffice và trùng với `appsettings.Development.json`. Chưa dọn: chờ
người dùng đồng ý (xóa dữ liệu thử ở dev).

## 7. Chưa kiểm tra

- Gửi email thật qua SMTP của máy chủ: chưa có cấu hình SMTP thật (Phase 11).
- Giao diện Backoffice trên trình duyệt: xem mục 4.
- Trình đọc màn hình, điện thoại thật, ma trận kích thước: Phase 10.
- Bản đồ nhúng với địa điểm thật: chưa có dữ liệu địa điểm.
