# Thiết kế Phase 8 — Module đặt vé bản khung

**Ngày:** 21/12/2026. **Trạng thái:** người dùng duyệt thiết kế tóm tắt 21/12/2026 ("ok"); spec chờ duyệt. **Task:**
P08-T01 đến P08-T07.
**Căn cứ:** [kế hoạch website](../../../KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md) mục 3.5, 4.6, 4.7 và 4.11,
[kế hoạch Phase 8](../../../KE-HOACH-TRIEN-KHAI.md#phase-8), [thiết kế Phase 7](2026-12-21-phase-7-lien-he-tu-van-design.md),
[thiết kế Phase 4](2026-12-19-phase-4-giao-dien-chung-design.md) (khối vé).

## 1. Mục đích

Khách giữ chỗ vé ngay trên trang sự kiện; đơn lưu trước, email gửi sau; nhân viên xử lý đơn ở `/quan-ly-ve`. Không bao giờ
bán vượt số vé đã cấu hình, kể cả khi nhiều người đặt cùng lúc. Bản khung làm nền cho bộ demo ở Phase 9 và cho nghiệp vụ
thật khi công ty giao hạng vé, giá, chính sách (DL-19, DL-20).

**Không làm (theo mục 4.7):** thanh toán trực tuyến, chọn ghế và sơ đồ chỗ, giữ chỗ có thời hạn tự hết, vé điện tử/QR, soát
vé, tài khoản khách, mã giảm giá, hoàn tiền tự động. Yêu cầu mới thuộc nhóm này ghi thành thay đổi phạm vi trước khi làm.
Cũng không làm nội dung chữ thật (chính sách hủy/đổi, hướng dẫn thanh toán thật) — Phase 9.

**Phải tránh:** bán vượt; tin giá hoặc số lượng từ trình duyệt; mất đơn khi SMTP lỗi; lộ đơn qua URL đoán được; để Biên
tập viên xem đơn; ghi tên, email, điện thoại, ghi chú khách vào log; `Ticketing` kéo Umbraco vào (test
`DependencyTests` bắt).

## 2. Cách làm đã xét

| Cách                                                               | Được                                                      | Mất                                                   |
| ------------------------------------------------------------------ | --------------------------------------------------------- | ----------------------------------------------------- |
| A. `Ticketing` dùng EF Core, schema `ticketing`, `DbContext` riêng | Đúng kế hoạch; tách khỏi Umbraco; test được trên SQL thật | Thêm EF Core và bộ migration thứ hai bên cạnh Umbraco |
| B. NPoco qua `IScope` như Phase 7                                  | Không thêm công nghệ                                      | `Ticketing` phải tham chiếu Umbraco — trái ràng buộc  |
| C. ADO.NET thuần                                                   | Nhẹ                                                       | Tự viết migration và ánh xạ; dễ sai khi mở rộng       |

**Đã chọn cách A** (người dùng duyệt 21/12/2026). Khu quản lý thử Area MVC trước, dự phòng mục Backoffice (mục 8).

## 3. Dữ liệu và migration (P08-T02)

Schema `ticketing`, `TicketingDbContext` trong project `Ticketing`. Chuỗi kết nối dùng chung database Umbraco
(`umbracoDbDSN`) — không database thứ hai. Bảng theo mục 4.7 kế hoạch website, bổ sung các điểm sau (**lựa chọn của người
thực hiện**, trừ khi ghi khác):

| Bảng            | Bổ sung so với mục 4.7                                                                                                                                                                                |
| --------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `TicketEvents`  | `ContentKey` duy nhất; `SalesEnabled` (bật/tắt bán); `OpenFromUtc`, `CloseAtUtc` (null = không giới hạn); `MaxPerBooking` (mặc định 10); `PaymentNoteVi/En`                                           |
| `TicketTiers`   | Giá VND số nguyên không âm (0 là vé miễn phí); `Capacity` ≥ 0; `SortOrder`; `IsActive`; khóa `rowversion`                                                                                             |
| `Bookings`      | `Code` duy nhất; `SubmissionKey` duy nhất (chống gửi trùng); `AccessToken` (ngẫu nhiên, chỉ để mở trang xác nhận); `Culture` `vi`/`en`; `PaymentMethod`, `PaymentReference` null (dự phòng); `Status` |
| `BookingItems`  | Đơn giá và tên hạng **tại thời điểm đặt** (sao chép để sửa hạng sau không đổi đơn cũ)                                                                                                                 |
| `BookingEvents` | Mỗi đổi trạng thái một dòng; tên người thao tác là tên tài khoản Backoffice, không phải email khách                                                                                                   |

- Trạng thái đơn: `New`, `Contacted`, `Paid`, `Cancelled`. Chuyển hợp lệ: `New→Contacted`, `New→Paid`, `Contacted→Paid`,
  và `New|Contacted|Paid→Cancelled` (đơn đã thanh toán muốn hủy phải có ghi chú). `Cancelled` là cuối; muốn đặt lại phải tạo
  đơn mới vì vé có thể đã bán cho người khác.
- Bảng hàng đợi email `rrEmailOutbox` (Phase 7) **dùng lại**, ánh xạ vào `TicketingDbContext` nhưng **loại khỏi
  migration của Ticketing** (bảng do Umbraco migration `rre-consult-1` tạo). Nhờ vậy đơn và email xếp hàng nằm trong cùng
  một giao dịch EF. `Kind` = `booking-customer` hoặc `booking-staff`.
- Migration chạy khi khởi động (sau khi Umbraco ở `RuntimeLevel.Run`, để `rrEmailOutbox` đã tồn tại) và có script SQL
  idempotent cho deploy (`dotnet ef migrations script --idempotent`), ghi ở `docs/van-hanh/quy-trinh-schema.md`.
- `Ticketing` được tham chiếu `Core` (không có gói nào, không Umbraco) để dùng `OutboxMessage` và quy tắc thuần. Kiểm tra
  `DependencyTests` vẫn qua.

## 4. Dịch vụ giữ chỗ (P08-T03)

Hàm thuần (ở `Ticketing`, nhận giờ làm tham số, có unit test) quyết định trạng thái bán; `BookingService` làm việc với
database.

**Trạng thái bán hiệu lực** (cho một sự kiện, tại thời điểm `now`):

| Điều kiện                                                                   | Trạng thái | Khối vé trên trang                                   |
| --------------------------------------------------------------------------- | ---------- | ---------------------------------------------------- |
| Sự kiện đã kết thúc                                                         | Đã diễn ra | Không còn khối vé (như hiện nay)                     |
| Chưa có cấu hình bán, hoặc `SalesEnabled` tắt, hoặc không có hạng đang dùng | Chưa mở    | Nút Liên hệ như Phase 5 (không đổi hành vi hiện tại) |
| Trước `OpenFromUtc`                                                         | Sắp mở bán | Bảng hạng vé và giá, ngày mở bán; nút tắt            |
| Sau `CloseAtUtc`, hoặc sự kiện đã bắt đầu                                   | Đã đóng    | Ghi "Đã đóng đặt chỗ"; nút Liên hệ                   |
| Trong thời gian bán và tổng vé còn của mọi hạng đang dùng = 0               | Hết vé     | Bảng ghi "Hết vé"; nút Liên hệ                       |
| Trong thời gian bán, còn vé                                                 | Đang mở    | Bảng hạng vé và nút "Đặt vé" mở form                 |

Chỉ áp dụng khi chế độ vé của node sự kiện là "Đặt chỗ trên website" (chế độ khác giữ như Phase 4–5). Node chưa xuất bản
hoặc đã gỡ: không hiện trang, không nhận đơn.

**Tạo đơn** (một giao dịch, mức cô lập `ReadCommitted` cộng khóa tường minh):

1. Kiểm tra dữ liệu: số lượng nguyên dương, tổng ≤ `MaxPerBooking`, hạng thuộc đúng sự kiện và đang dùng, trường khách hợp
   lệ. **Giá và tên hạng lấy từ database, bỏ qua mọi giá trị từ trình duyệt.**
2. Nếu `SubmissionKey` đã có đơn: trả lại chính đơn đó (chống gửi lặp), không tạo thêm.
3. Khóa các hạng vé liên quan (`UPDLOCK`, theo thứ tự Id tăng dần để tránh deadlock), đếm vé đã giữ (đơn chưa hủy), từ chối
   toàn bộ đơn nếu hạng nào không đủ — kết quả nêu hạng nào hết, không giữ một phần.
4. Kiểm tra thời gian bán và trạng thái sự kiện **trong cùng giao dịch** (không tin lần kiểm tra khi hiển thị trang).
5. Sinh mã đơn `RRE-` + 6 ký tự từ bảng chữ không dễ nhầm (không `0 O 1 I`), ngẫu nhiên bằng bộ sinh số an toàn; trùng mã
   thì thử lại tối đa 5 lần. Sinh `AccessToken` ngẫu nhiên 128 bit.
6. Ghi `Bookings`, `BookingItems`, dòng lịch sử đầu tiên và hai thư vào `rrEmailOutbox` (khách, nhân viên).
7. Kết quả là `Created(code, token)`, `Duplicate(code, token)`, hoặc lỗi có mã: `closed`, `not-open`, `sold-out`
   (kèm hạng), `too-many`, `invalid`.

Test đặt đồng thời trên SQL Server thật (LocalDB): hạng 10 vé, 50 yêu cầu song song mỗi yêu cầu 1–3 vé; tổng vé giữ ≤ 10 và
không yêu cầu nào lỗi ngoài `sold-out`.

## 5. Form và trang xác nhận (P08-T04)

- Trang sự kiện: khối vé đọc cấu hình qua `ITicketCatalog` (interface ở `Ticketing`, cài ở `Ticketing`; Web gọi). Số vé còn
  hiển thị là con số tại thời điểm tải trang; kiểm tra thật ở bước tạo đơn. Hiện "Còn vé / Hết vé", **không hiện số lượng
  còn lại chính xác** (tránh lộ công suất; **lựa chọn của người thực hiện**, đổi được nếu người dùng muốn).
- Nhãn trên danh sách sự kiện: dùng lớp `ticket-badge--open`, `--soon`, `--soldout` đã có trong bộ mẫu Phase 1.
- Form (theo mục 3.5): hạng và số lượng (bộ chọn 0..tối đa cho từng hạng), họ tên, điện thoại, email (cả ba bắt buộc), ghi
  chú ≤ 1000, đồng ý có liên kết Chính sách bảo mật. Tổng tạm tính cập nhật bằng script; khi tắt script, máy chủ vẫn tính và
  trang xác nhận ghi tổng chính xác.
- Ẩn: `key` (Guid mới mỗi lần mở trang), `culture`, trường mồi `trap`. Chống giả mạo (antiforgery), kích thước thân ≤ 64 KB,
  giới hạn tần suất theo IP (dùng lại bộ giới hạn của tư vấn nhưng **bộ đếm riêng**, mặc định 10 lượt / 10 phút), công tắc
  `Ticketing:AcceptBookings` mặc định **tắt**, bật ở `appsettings.Development.json`.
- Trường mồi có giá trị: trả về như thành công, không lưu, không email, không báo cho bên gửi. (Khác tư vấn: đơn vé không có
  trạng thái Spam, nên không lưu.)
- Endpoint: `POST /{vi|en}/events/{slug}/booking`. Máy chủ tra node sự kiện theo slug và ngôn ngữ trong URL, kiểm tra đã
  xuất bản, chế độ vé, giờ bắt đầu, rồi gọi `BookingService` với `ContentKey`. Trả JSON cho script (`201`, `400` lỗi theo
  trường, `409` hết vé, `410` đã đóng, `413`, `429`, `503`); form HTML thường nhận cùng URL, lỗi thì hiện lại trang sự kiện
  giữ giá trị đã nhập, thành công thì chuyển hướng `303`.
- Trang xác nhận: `GET /{vi|en}/booking/{code}?t={token}`. Sai mã hoặc sai token đều trả **404 cùng một nội dung**
  (không phân biệt "không có đơn" với "sai token"), đặt `noindex`, `Cache-Control: no-store`, `Referrer-Policy:
no-referrer`. Hiển thị mã, hạng, số lượng, tổng, hướng dẫn thanh toán (theo ngôn ngữ đơn), liên hệ hỗ trợ.
- Nhãn chữ mới ghi ở Dictionary (`Ticket.*`, `Booking.*`) hai ngôn ngữ, thêm vào uSync như Phase 7. Chữ thật cho hướng dẫn
  thanh toán để trống mặc định; trang xác nhận khi đó ghi "Nhân viên sẽ liên hệ xác nhận" (không bịa số tài khoản).

## 6. Email (P08-T05)

Qua hàng đợi dùng chung của Phase 7 (worker, thử lại 1, 5, 30 phút, tối đa 4 lần gửi).

- **Khách** (ngôn ngữ đơn): mã đơn, sự kiện, hạng và số lượng, tổng, hướng dẫn thanh toán, liên kết trang xác nhận (có
  token), lưu ý chưa phải vé điện tử. Gửi từ hộp thư hệ thống.
- **Người phụ trách** (tiếng Việt): mã đơn, sự kiện, tóm tắt, liên kết mở `/quan-ly-ve`, `Reply-To` là email khách (đã
  kiểm tra). Người nhận lấy từ `Ticketing:Recipients:Orders` (danh sách, phân tách bằng dấu chấm phẩy); trống thì không
  gửi thư nội bộ và khu quản lý hiện cảnh báo "Chưa cấu hình người nhận đơn" (như tư vấn). DL-06 chưa giao nên mặc định
  trống ở môi trường thật.
- Nội dung khách mã hóa trong HTML; họ tên, email, ghi chú một dòng được làm sạch xuống dòng (chống chèn tiêu đề).
- Không ghi nội dung thư vào log. Lỗi SMTP không mất đơn; khu quản lý hiện cột trạng thái email của đơn và cho gửi lại.

## 7. Khu quản lý `/quan-ly-ve` (P08-T06)

Giao diện Razor đơn giản dùng CSS nền của dự án, `noindex`, `no-store`, loại khỏi sitemap và `robots.txt`.

| Màn hình          | Nội dung                                                                                                                    | Quyền                  |
| ----------------- | --------------------------------------------------------------------------------------------------------------------------- | ---------------------- |
| Danh sách sự kiện | Sự kiện có cấu hình bán và sự kiện chế độ "Đặt chỗ trên website" chưa cấu hình; liên kết sang node Umbraco                  | Quản lý, Xem           |
| Cấu hình bán vé   | Bật/tắt, mở/đóng bán, tối đa/đơn, hướng dẫn thanh toán VI/EN; hạng vé thêm, sửa, ngừng dùng                                 | Chỉ Quản lý            |
| Danh sách đơn     | Lọc sự kiện, trạng thái, ngày; tìm theo mã, điện thoại, email; 20 dòng/trang                                                | Quản lý, Xem           |
| Chi tiết đơn      | Toàn bộ trường, lịch sử, đổi trạng thái kèm ghi chú, gửi lại email lỗi                                                      | Xem: đọc; Quản lý: đổi |
| Xuất CSV          | Theo bộ lọc hiện tại, UTF-8 có BOM, ô bắt đầu bằng `= + - @` hoặc tab được thêm `'` phía trước (chống chèn công thức Excel) | Quản lý, Xem           |
| Thống kê nhanh    | Theo sự kiện: số đơn, số vé, doanh thu tạm tính theo từng trạng thái                                                        | Quản lý, Xem           |

- Quy tắc hạng vé: không xóa hạng đã có đơn (chỉ ngừng dùng); không giảm `Capacity` dưới số vé đang giữ; đổi giá chỉ áp
  cho đơn mới.
- Mọi hành động ghi dùng antiforgery và kiểm tra quyền ở máy chủ, không chỉ ẩn nút. Mỗi đổi trạng thái ghi `BookingEvents`
  trong cùng giao dịch với đổi đơn.
- Log chỉ ghi id đơn, người thao tác (tên tài khoản), hành động.

## 8. Xác thực khu quản lý (P08-T01)

Làm **trước tiên**, vì kết quả quyết định cách làm P08-T06. Thử Area MVC `/quan-ly-ve` (Razor) dùng đăng nhập Backoffice
Umbraco 17 và đọc nhóm quyền của người dùng hiện tại (`rrTicketManager`, `rrTicketViewer`, quản trị). Hai nhóm vé đã tạo ở
Phase 3 và không có khu vực Backoffice.

Tiêu chí "ổn định": (1) người chưa đăng nhập bị chuyển tới đăng nhập Backoffice rồi quay lại đúng trang; (2) người đăng
nhập thuộc nhóm đúng vào được, Biên tập viên/Người duyệt/Tiếp nhận tư vấn nhận 403; (3) đăng xuất Backoffice thì mất quyền;
(4) phiên hết hạn xử lý đúng; (5) không cần sửa mã lõi hay kéo gói ngoài. Ghi biên bản `docs/phase-8/thu-xac-thuc.md` và
quyết định vào nhật ký.

- **Phương án A (mong muốn):** Area MVC như trên.
- **Phương án B (dự phòng):** mục "Đặt vé" trong Backoffice như mục "Tư vấn" (web component, API Management sau chính sách
  quyền), thêm khu vực và cho hai nhóm vé khu vực này. Dịch vụ, dữ liệu và email giữ nguyên; chỉ lớp giao diện quản lý đổi.
  Nếu chọn B, nhóm vé có thêm khu vực — cập nhật migration nhóm quyền và `EditorialRolesTests`.

Spec mô tả phương án A; nếu P08-T01 chọn B thì mục 7 vẫn đúng về chức năng, và plan P08-T06 có nhánh B.

## 9. Kiểm thử (P08-T07)

- Unit test (`Ticketing.Tests`, hàm thuần): trạng thái bán theo giờ và tồn, chuyển trạng thái đơn, mã đơn (bảng chữ, độ
  dài), kiểm tra form, tính tổng, làm sạch CSV, giải ngôn ngữ.
- Test tích hợp trên LocalDB (database tạm, xóa sau test): hết vé, 50 yêu cầu đồng thời, ngoài giờ bán, sau khi sự kiện bắt
  đầu, gửi lặp cùng `key`, giá/hạng giả từ trình duyệt, hạng của sự kiện khác, hạng ngừng dùng, đơn lưu cùng giao dịch với
  email, hủy đơn trả vé về, giảm `Capacity` dưới số đã giữ bị từ chối. Không có LocalDB thì test báo bỏ qua có lý do rõ,
  và báo cáo phase ghi test chưa chạy.
- Trình duyệt, máy phát triển: bốn trạng thái khối vé hai ngôn ngữ, đặt thành công, hết vé khi ai đó đặt trước, tắt script,
  trường mồi, vượt tần suất, SMTP sai (đơn vẫn lưu, quản lý thấy lỗi, gửi lại được), đoán mã đơn hoặc sai token (404),
  sự kiện chưa xuất bản, màn hình hẹp, bàn phím.
- Quyền: Biên tập viên, Người duyệt, Tiếp nhận tư vấn bị từ chối `/quan-ly-ve`; Xem đơn vé không đổi được trạng thái, giá,
  số lượng (kiểm tra cả khi gọi thẳng POST).
- Biên bản và ảnh ở `docs/phase-8/`. Dữ liệu thử ghi "MẪU"/"SAMPLE"; dọn sau khi người dùng đồng ý, như Phase 7.

## 10. Ràng buộc

- Nhánh `phase-8`, tách từ `phase-7` (chưa đẩy, chưa gộp). Không sửa redriverco, không dùng chung database.
- Không thêm loại trang CMS. Thiếu trường node sự kiện thì dừng và hỏi.
- Thêm EF Core vào `Directory.Packages.props` đúng phiên bản Umbraco đang kéo, ghi vào nhật ký; cập nhật `packages.lock.json`.
- Mã trạng thái, mã đơn, khóa cấu hình `Ticketing:*` là hợp đồng ổn định cho Phase 9 (bộ demo) và Phase 11.
- Format theo mục 4.11; `dotnet test` và `npm run check` trước mỗi commit có mã.
- Ghi đè database dev ngoài dữ liệu thử, hoặc gửi email thật, phải được người dùng đồng ý trong chat ngay trước khi chạy.

## 11. Việc người thực hiện tự quyết

Tên lớp và file, bố cục form trong phạm vi bộ mẫu Phase 1, nội dung email, số đơn mẫu để thử lọc và phân trang, chỉ mục
SQL phụ, cách chia `BookingService`.

## 12. Điểm cần người dùng xem khi duyệt

1. Trang công khai chỉ hiện "Còn vé / Hết vé", không hiện số còn lại (mục 5).
2. Đơn đã hủy không đặt lại được; muốn đặt lại phải tạo đơn mới (mục 3).
3. Không có hạn giữ chỗ tự hết; nhân viên hủy tay đơn không thanh toán (đúng mục 4.7, ngoài phạm vi).
4. Email nội bộ gửi tới `Ticketing:Recipients:Orders`; trống thì không gửi và quản lý cảnh báo (mục 6).
5. Trường mồi trả thành công nhưng không lưu đơn (mục 5).
6. Nếu thử xác thực không ổn, chuyển sang mục "Đặt vé" trong Backoffice (mục 8).
