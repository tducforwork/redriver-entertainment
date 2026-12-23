# Ghi chú phát hành

Người cập nhật làm các việc tay của **mọi bản tính từ lần cập nhật trước** sau khi triển khai xong. Bản mới ghi lên trên cùng.
Quy trình triển khai chi tiết ở [deploy.md](deploy.md); tài liệu này ghi **gì thay đổi** và **việc tay** của mỗi bản.
Mẫu và cách viết theo `docs/van-hanh/ghi-chu-phat-hanh.md` của redriverco (đọc tham khảo, không chạy script của redriverco).

Việc tay chung cho **lần cài đầu** lên máy chủ mới:

- Đặt các khóa cấu hình trong bảng ở mục [Khóa cấu hình](#khóa-cấu-hình) (SMTP, người nhận, địa chỉ công khai, bật nhận đơn và tư vấn).
- Đăng nhập `/umbraco` bằng tài khoản quản trị tạo ở lần cài đầu, đổi mật khẩu, tạo tài khoản theo vai trò (quản trị, biên tập, quản lý vé,
  xem đơn vé) theo danh sách người vận hành của công ty (DL-27).
- Mở Trang chủ, Liên hệ, một trang sự kiện; gửi thử một yêu cầu tư vấn và một đơn đặt chỗ, kiểm tra thư tới hộp thư công ty.
- Sao lưu database và Media ngay sau khi cài xong (xem [sao-luu-phuc-hoi.md](sao-luu-phuc-hoi.md)).

## 22/12/2026 — Bản ứng viên `rc-1` (chưa đánh tag, chưa lên máy chủ)

Mã nguồn: nhánh `phase-10`, kiểm tra ở commit ghi trong [biên bản nghiệm thu](../phase-10/bien-ban-nghiem-thu.md). Gói kỹ thuật dựng ngoài Git ở
`artifacts/phase-10/rc/` (bản `dotnet publish -c Release`, script schema, danh sách uSync, danh sách khóa cấu hình).

**Có gì:** toàn bộ website Red River Entertainment bản kỹ thuật (hai ngôn ngữ `/vi`, `/en`; Sự kiện, Tin tức, Thư viện ảnh, Không gian & Dịch vụ;
đặt chỗ và quản lý vé ở `/quan-ly-ve`; yêu cầu tư vấn; chuyển URL cũ; SEO) với **bộ nội dung demo**. Phase 10 bổ sung nén và cache tài nguyên tĩnh,
ảnh `srcset`, sửa tương phản và bố cục theo WCAG 2.2 AA, logo chính thức.

**Chưa sẵn sàng phát hành thật** (xem [sổ tồn đọng](../phase-10/ton-dong.md)): nội dung thật chưa vào, 4 ô chờ công ty ở Chính sách và Điều khoản, chưa có
máy chủ/HTTPS/SMTP thật, thiếu tiêu đề bảo mật toàn trang (TD-05).

### Database

- Website **tự migrate** khi khởi động (Umbraco và schema `ticketing`). Cần sao lưu database trước khi khởi động bản mới.
- Cần áp tay trước: dùng `ticketing-schema.sql` trong gói RC (idempotent, chạy lại an toàn, không đụng `rrEmailOutbox`). **Không** xóa schema
  `ticketing` ở môi trường đã có đơn.
- uSync: ở Staging và Production `ImportAtStartup` và `ExportOnSave` đều tắt. Cấu trúc CMS vào bằng Backoffice > Settings > uSync > **Import** có
  kiểm soát ([quy-trinh-schema.md](quy-trinh-schema.md) mục 4). Cài mới hoàn toàn: danh sách file `uSync/v17` (353 tệp) nằm trong gói.

### Khóa cấu hình

Chỉ tên khóa, **không ghi giá trị** ở bất kỳ file nào trong Git. Đặt bằng biến môi trường (`__` thay `:`) hoặc `appsettings.<Môi trường>.json` trên máy chủ.

| Nhóm       | Khóa                                                                                                                     |
| ---------- | ------------------------------------------------------------------------------------------------------------------------ |
| Môi trường | `ASPNETCORE_ENVIRONMENT` (`Staging` hoặc `Production`)                                                                   |
| Database   | `ConnectionStrings:umbracoDbDSN`, `ConnectionStrings:umbracoDbDSN_ProviderName`                                          |
| SMTP       | `Umbraco:CMS:Global:Smtp:Host`, `Port`, `SecureSocketOptions`, `From`, `Username`, `Password`                            |
| Địa chỉ    | `Umbraco:CMS:WebRouting:UmbracoApplicationUrl`, `Seo:PublicBaseUrl`, `Ticketing:PublicBaseUrl`, `Ticketing:StaffBaseUrl` |
| Đặt vé     | `Ticketing:AcceptBookings` (mặc định `false`), `Ticketing:Recipients:Orders`                                             |
| Tư vấn     | `Consult:AcceptSubmissions` (mặc định `false`), `Consult:Recipients:General`, `Consult:Recipients:Needs:<nhu-cau>`       |
| Tùy chọn   | `Ticketing` và `Consult`: `PermitLimit`, `WindowMinutes`; `Consult:WorkerSeconds`; `Ticketing:MaxBodyBytes`              |

**SMTP và người nhận tư vấn nhập trong Backoffice** (mục Tư vấn, tab “Gửi thư (SMTP)” và “Người nhận”), không cần khởi động
lại; đã lưu ở đó thì thay cho khóa SMTP trong bảng. Mật khẩu SMTP được mã hóa bằng khóa ở `umbraco/Data/RedRiver/MailKeys`,
gắn với máy chủ: tài khoản chạy site cần quyền ghi `umbraco/Data`, và chuyển máy thì nhập lại mật khẩu. Người nhận đơn đặt
chỗ (`Ticketing:Recipients:Orders`) vẫn là khóa cấu hình.

**Mã phân tích nhập trong Backoffice:** Nội dung → Cấu hình website → tab “Mã phân tích”, rồi **Lưu và xuất bản**. Có ô cho mã
GA4 (`G-…`), mã Google Tag Manager (`GTM-…`) và một ô dán đoạn mã khác vào thẻ head. Chỉ quản trị viên sửa được, vì mã chạy
trên mọi trang. GA4 đã gắn trong Google Tag Manager thì để trống ô GA4, tránh đếm trùng. Không gửi số liệu ở máy phát triển,
trang xem trước và trang xác nhận đơn (địa chỉ có mã truy cập). **Trước khi bật phải sửa Chính sách bảo mật** (`/vi/privacy/`,
`/en/privacy/`): trang đang ghi website không dùng công cụ phân tích của bên thứ ba.

Mặc định `AcceptBookings` và `AcceptSubmissions` là `false` để bản chưa cấu hình xong **không nhận** dữ liệu khách. Khi
`AcceptBookings` tắt mà `AcceptSubmissions` bật, trang sự kiện hiện form liên hệ thay khối vé; tắt cả hai thì chỉ có nút
sang trang Liên hệ.

### Việc tay khi lên bản này

1. Sao lưu database và Media; chép bản lưu ra khỏi máy chủ; `RESTORE VERIFYONLY`.
2. Triển khai gói `publish` vào thư mục site (không đè `wwwroot/media`, `umbraco/Data`, `web.config` của máy chủ). Cần ASP.NET Core Hosting Bundle 10.
3. Đặt khóa cấu hình ở trên; khởi động site; kiểm `/vi/` và `/en/` trả 200.
4. Bật nén động và cache tĩnh ở IIS (TD-06) và tiêu đề bảo mật (TD-05) **trước khi công bố**.
5. Nhập SMTP và người nhận trong Backoffice, bấm “Gửi thư thử”; sau đó gửi thử một tư vấn và một đơn; kiểm thư tới đúng hộp thư; xử lý đơn ở `/quan-ly-ve`.
6. Chạy `check-seo` và `check-redirects` với địa chỉ thật (cần mở rộng công cụ cho staging, TD-07).

### Quay lại bản trước

Triển khai lại gói mã trước. Nếu bản mới đã áp migration và bản mã cũ không chạy được với database mới: khôi phục database từ bản lưu bước 1
(mất dữ liệu phát sinh sau bản lưu: đơn, tư vấn) — quyết định cùng người phụ trách. Chi tiết ở [sao-luu-phuc-hoi.md](sao-luu-phuc-hoi.md).
