# Thiết kế Phase 7 — Liên hệ và form tư vấn

**Ngày:** 21/12/2026. **Trạng thái:** người dùng duyệt thiết kế tóm tắt 21/12/2026; spec chờ duyệt. **Task:** P07-T01 đến
P07-T06.
**Căn cứ:** [kế hoạch website](../../../KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md) mục 3.8, 4.1, 4.8 và 4.11,
[kế hoạch Phase 7](../../../KE-HOACH-TRIEN-KHAI.md#phase-7), [thiết kế Phase 6](2026-12-19-phase-6-noi-dung-dong-design.md).
Nguồn sao chép: redriverco (`C:\asp\redriver-website`) commit `9a80ed4`, thư mục `RedRiver.Core/Consult`,
`RedRiver.Web/Consult`, `RedRiver.Web/Backoffice/consult`, `RedRiver.Web/Migrations/ConsultMigrations.cs` và
`Frontend/ts/contact.ts`.

## 1. Mục đích

Khách thuê hội trường, thuê phòng VIP, tổ chức sự kiện, hợp tác biểu diễn hoặc cần hỗ trợ đơn gửi được yêu cầu từ trang
Liên hệ. Yêu cầu luôn được lưu trước; email gửi sau và lỗi email không làm mất yêu cầu. Nhân viên xem và xử lý trong
mục "Tư vấn" của Backoffice; biên tập viên không thấy mục này.

**Không làm:** màn hình cấu hình SMTP trong Backoffice (xem mục 6); email marketing; trả lời khách từ Backoffice; đặt vé và
email đơn vé (Phase 8, chỉ dùng chung hàng đợi); nội dung chữ thật của trang Liên hệ (Phase 9); thay đổi form khi có
yêu cầu đặt vé mới.

**Phải tránh:** mất yêu cầu khi SMTP lỗi; bắt buộc có cả email lẫn điện thoại; tin giá trị "nhu cầu" hay chủ đề từ URL;
lộ email, điện thoại, nội dung khách trong log; người không thuộc nhóm tư vấn đọc được dữ liệu qua API Backoffice; form
chỉ chạy khi có script khi không cần thiết.

## 2. Cách làm đã xét

| Cách                                                        | Được                                   | Mất                                            |
| ----------------------------------------------------------- | -------------------------------------- | ---------------------------------------------- |
| A. Sao chép module tư vấn redriverco có chọn lọc, rồi chỉnh | Đã chạy thật, có test, cùng Umbraco 17 | Phải đổi namespace, "Lĩnh vực" thành "Nhu cầu" |
| B. Viết mới                                                 | Vừa khít dự án                         | Tốn công, dễ lặp lại lỗi bên kia đã sửa        |

**Đã chọn cách A** (người dùng duyệt 21/12/2026). Ghi file và commit nguồn trong nhật ký. Không sửa redriverco, không
dùng chung database.

## 3. Trang Liên hệ (P07-T01)

URL `/contact` (đã có `contactPage`, view và nhãn `Contact.*` từ Phase 3). Markup theo `docs/phase-1/prototype/src/pages/lien-he.html`,
bỏ ghi chú duyệt và thuộc tính `data-vi`/`data-en`.

- Banner, tiêu đề, đoạn mời gửi yêu cầu (`invitation`), thông tin liên hệ lấy từ `siteSettings` (địa chỉ, hotline, email
  chung, giờ làm việc) và danh sách địa điểm (`locations`).
- Form theo mục 4. Chủ đề điền sẵn qua `?topic=<mã>`; mã hợp lệ lấy từ trang không gian hoặc sự kiện công khai (khóa
  `Key` hoặc `urlSegment`), tên hiển thị lấy ở máy chủ theo ngôn ngữ. Mã không biết thì bỏ qua, không tin nguyên văn.
- Nút "Liên hệ" trên trang không gian và sự kiện (đã có từ Phase 4–5) trỏ tới `/contact?topic=...&need=...`.
  `need` chỉ được dùng để chọn sẵn, giá trị cuối vẫn kiểm tra ở máy chủ.
- Bản đồ: khung có nút "Xem bản đồ"; chỉ khi nhấn mới gắn iframe (script `map.ts` có sẵn). Không script thì hiện liên kết
  mở bản đồ ở tab mới.

## 4. Form và endpoint (P07-T02, T03)

### 4.1. Trường

| Trường           | Bắt buộc      | Ghi chú                                                                                |
| ---------------- | ------------- | -------------------------------------------------------------------------------------- |
| Họ tên           | Có            | Tối đa 100 ký tự                                                                       |
| Tổ chức          | Không         | Tối đa 150                                                                             |
| Email            | Một trong hai | Phải hợp lệ nếu có; cần ít nhất email hoặc điện thoại                                  |
| Điện thoại       | Một trong hai | 8–15 chữ số, cho phép `+`, khoảng trắng, `.`, `-`, `()`                                |
| Nhu cầu          | Có            | Một trong sáu mã: `hall`, `vip`, `full-service`, `artist`, `ticket-support`, `general` |
| Chủ đề           | Không         | Tối đa 150; thường được điền sẵn                                                       |
| Ngày dự kiến     | Không         | Ngày `yyyy-MM-dd`, không sớm hơn hôm nay (Asia/Bangkok), không quá 5 năm               |
| Số khách dự kiến | Không         | Số nguyên 1–100000                                                                     |
| Nội dung         | Có            | 10–2000 ký tự                                                                          |
| Đồng ý           | Có            | Hộp chọn, có liên kết Chính sách bảo mật                                               |

Ẩn: ngôn ngữ (`vi`/`en`, lấy từ trang, kiểm tra), trang nguồn (đường dẫn trong site, bỏ chuỗi truy vấn), mã chống gửi trùng
(`key`, Guid sinh khi mở trang), trường mồi (`trap`, trống).

Mã nhu cầu và nhãn hai ngôn ngữ là danh sách cố định ở `Core` (không phải nội dung CMS); nhãn lấy từ Dictionary
`Contact.Need.*` (thêm khóa mới, chưa có thì thêm vào uSync).

### 4.2. Xử lý một lượt gửi

Thứ tự như redriverco `ConsultIntake`: công tắc nhận yêu cầu → giới hạn tần suất → giới hạn kích thước (64 KB) và kiểu form
→ chống giả mạo (antiforgery) → kiểm tra dữ liệu → lưu và xếp hàng email (trường mồi xử lý ngay trong bước kiểm tra).

- `POST /api/contact` trả JSON cho script (`201` với `{ ok: true }`, `400` kèm lỗi theo trường `required|long|short|format|range` hoặc mã `token` khi thiếu mã chống giả mạo,
  `413`, `429`, `503`); form HTML thường cũng gửi được tới `ContactSurfaceController` khi tắt script và quay lại
  trang với lỗi hoặc xác nhận.
- Công tắc `Consult:AcceptSubmissions` mặc định **tắt**; bật rõ ràng ở từng môi trường.
- Giới hạn tần suất theo IP: 10 lượt / 10 phút (cấu hình). Đặt sau reverse proxy phải dùng địa chỉ thật đã cấu hình.
- Trường mồi có giá trị: trả thành công như bình thường, lưu với trạng thái Spam và không gửi email. Không báo cho bên
  gửi biết mình bị bắt.
- Mã chống gửi trùng: cùng `key` thì trả thành công, không tạo bản ghi thứ hai (chỉ mục duy nhất ở bảng). Cùng nội dung từ
  `key` khác trong 10 phút (băm nội dung) cũng bị gộp.
- Làm sạch: bỏ ký tự điều khiển, chuẩn hóa xuống dòng, gộp xuống dòng trong trường một dòng thành khoảng trắng (chống
  chèn tiêu đề email), không từ chối.
- Log chỉ ghi id yêu cầu, mã kết quả, loại lỗi. Không ghi tên, email, điện thoại, nội dung.

## 5. Bảng, migration và hàng đợi email (P07-T04)

Tạo bằng Umbraco package migration trong `EntertainmentMigrationPlan` (bước mới, `To<...>("rre-consult-1")`), một bước
chạy một lần trên mỗi database; bảng đã có thì giữ nguyên.

- `rrConsultRequest`: id, thời điểm nhận (UTC), họ tên, tổ chức, email, điện thoại, mã nhu cầu, chủ đề, ngày dự kiến, số
  khách dự kiến, nội dung, ngôn ngữ, trang nguồn, `key` (duy nhất), băm nội dung, trạng thái (`New`, `InProgress`,
  `Done`, `Spam`), ghi chú nội bộ, người đổi cuối và thời điểm đổi.
- `rrEmailOutbox` (**dùng chung**, không gắn với tư vấn): id, loại (`consult` hay loại khác Phase 8 thêm), mã tham chiếu,
  người nhận, địa chỉ phản hồi, tiêu đề, nội dung chữ và HTML, trạng thái (`Pending`, `Sending`, `Sent`, `Failed`), số
  lần thử, lần thử kế tiếp, khóa nhận việc và hạn khóa, mã lỗi (không có nội dung thư), thời điểm tạo và gửi.
  Việc lưu yêu cầu và xếp email vào hàng đợi nằm trong **cùng một giao dịch**.
- Hàng đợi, thử lại và gửi nằm ở `RedRiver.Entertainment.Core` (hàm thuần, nhận giờ làm tham số) và `Web` (worker nền,
  SMTP). Project `Ticketing` **không** tham chiếu Umbraco; Phase 8 dùng lại qua một interface ở `Core`.
- Worker: nhận việc có khóa, hạn khóa chống hai tiến trình gửi trùng; chỉ chạy khi Umbraco ở `RuntimeLevel.Run`; lỗi không
  làm dừng website. Lần gửi đầu và **ba lần thử lại** cách 1, 5, 30 phút; hết lượt thì `Failed`.
- Email gửi tới người nhận theo nhu cầu; địa chỉ người gửi là hộp thư của hệ thống, email khách chỉ làm `Reply-To` sau khi
  kiểm tra hợp lệ. Email báo nội bộ có đường dẫn mở Backoffice. Không gửi email xác nhận cho khách (kế hoạch: khách "vẫn
  nhận xác nhận" nghĩa là trang xác nhận, không phải email) — **lựa chọn của người thực hiện**, ghi để duyệt.
- Người nhận: hộp thư của nhu cầu nếu có, không thì hộp thư chung (không gộp hai danh sách). Không có hộp thư chung thì
  không gửi và Backoffice hiện cảnh báo.

## 6. Cấu hình SMTP và người nhận

> **Thay đổi 23/12/2026, người dùng yêu cầu:** SMTP nhập được trong Backoffice, mục Tư vấn, tab “Gửi thư (SMTP)”, chỉ quản
> trị viên. Lưu ở bảng `rrMailSettings`, mật khẩu mã hóa, API không trả mật khẩu. Chưa lưu thì vẫn dùng cấu hình máy chủ. Hai
> gạch đầu dòng dưới đây là quyết định cũ; phần người nhận vẫn đúng.

- SMTP (máy chủ, cổng, tài khoản, mật khẩu, người gửi) nằm ở cấu hình máy chủ (`Umbraco:CMS:Global:Smtp`), không lưu trong
  database, không nhập qua Backoffice, không ghi vào repo. Đây là khác biệt cố ý so với redriverco (có màn hình
  `MailSettings`). **Lựa chọn của người thực hiện**: người dùng có thể yêu cầu thêm màn hình này.
- Người nhận theo nhu cầu (P07-T05) lưu ở một dòng trong bảng `rrConsultSettings` (JSON), sửa trong Backoffice ở tab
  "Người nhận"; mặc định lấy hộp thư chung từ `Consult:Recipients:General` khi bảng chưa có dòng. Địa chỉ không hợp lệ bị
  từ chối khi lưu, kèm danh sách mục sai.

## 7. Quản lý Tư vấn trong Backoffice (P07-T05)

- Khu vực (section) riêng "Tư vấn", mã `rrConsult`, khai báo bằng `umbraco-package.json` như redriverco, giao diện web
  component chép từ `Backoffice/consult`. API Management đặt sau chính sách `RrConsultAccess`: chỉ người dùng Backoffice
  có khu vực này được gọi.
- Danh sách: lọc theo trạng thái, nhu cầu, khoảng ngày nhận, tìm theo tên/email/điện thoại; phân trang; cột cảnh báo
  email lỗi.
- Chi tiết: toàn bộ trường, trạng thái email, đổi trạng thái (Mới → Đang xử lý → Đã hoàn tất, hoặc Spam), ghi chú nội
  bộ, thử gửi lại email lỗi thủ công.
- Nhóm quyền "Tiếp nhận tư vấn" (`rrConsult`) chỉ có khu vực Tư vấn; nhóm quản trị thêm khu vực này. Nhóm Biên tập viên,
  Người duyệt, Quản lý vé, Xem đơn vé **không** có. Tạo bằng migration, giống `CreateEditorialUserGroups`.
- Xuất dữ liệu: không có ở phase này. Xóa yêu cầu: không có (đổi trạng thái Spam thay vì xóa).

## 8. Kiểm thử (P07-T06)

- Unit test ở `Core`: kiểm tra từng trường (thiếu cả email và điện thoại, chỉ email, chỉ điện thoại, định dạng sai,
  quá dài, ngày quá khứ, số khách ngoài khoảng, nhu cầu lạ, chèn dòng), chọn người nhận, lịch thử lại, chống gửi trùng,
  băm nội dung, lọc danh sách, giải chủ đề.
- Test tích hợp (khi hạ tầng test cho phép) trên database tạm: lưu và xếp hàng cùng giao dịch, `key` trùng, worker thử lại
  ba lần rồi `Failed`, SMTP lỗi không mất yêu cầu, hai worker không gửi trùng.
- Trên trình duyệt, máy phát triển: gửi chỉ email, chỉ điện thoại, dữ liệu sai (lỗi từng trường, giữ giá trị đã nhập),
  gửi lặp (nhấn hai lần, tải lại), trường mồi, vượt giới hạn tần suất, SMTP sai (yêu cầu vẫn lưu, Backoffice báo lỗi, thử
  lại được), tắt script, hai ngôn ngữ, màn hình hẹp, bàn phím. SMTP thử bằng máy chủ giả cục bộ, không dùng SMTP thật.
- Kiểm tra quyền: người dùng Biên tập viên và Người duyệt gọi API Tư vấn bị từ chối (403) và không thấy khu vực.
- Lưu biên bản và ảnh ở `docs/phase-7/`. Không ghi dữ liệu khách thật hay bí mật vào biên bản; dữ liệu thử ghi
  "MẪU"/"SAMPLE".

## 9. Ràng buộc

- Nhánh `phase-7`, tách từ `phase-6` (chưa đẩy, chưa gộp). Không sửa redriverco.
- Không thêm loại trang CMS mới. `contactPage` đã có; thiếu trường thì dừng và hỏi.
- Mã nhu cầu, trạng thái và khóa cấu hình là hợp đồng ổn định: Phase 8 và Phase 9 dùng lại.
- Format theo mục 4.11; `dotnet test` và `npm run check` trước mỗi commit có mã.
- Thao tác ghi đè database dev hoặc gửi email thật phải được người dùng đồng ý trong chat ngay trước khi chạy.

## 10. Việc người thực hiện tự quyết

Tên lớp và file, chia file CSS, cách bố trí form trong phạm vi bộ mẫu Phase 1, nội dung email nội bộ, số bản ghi mẫu để thử
lọc và phân trang.

## 11. Điểm cần người dùng xem khi duyệt

1. Không có màn hình SMTP trong Backoffice (mục 6).
2. Không gửi email xác nhận cho khách (mục 5).
3. Người nhận theo nhu cầu sửa trong Backoffice, lưu ở bảng riêng (mục 6).
4. Ngày dự kiến không được ở quá khứ; số khách tối đa 100000.
