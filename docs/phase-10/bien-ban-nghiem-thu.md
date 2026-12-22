# Biên bản nghiệm thu bản kỹ thuật — Phase 10 (P10-T06)

**Lập:** 22/12/2026 (Asia/Bangkok, UTC+07:00). **Mã nguồn kiểm:** nhánh `phase-10`, commit `da711e0` (cộng tài liệu T06). **Môi trường kiểm:** website
development bản Release, LocalDB, bộ nội dung **demo**. Đối chiếu từng gạch đầu dòng mục 5.4
[kế hoạch website](../../KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md); chi tiết từng ca ở [ma-tran-chuc-nang.md](ma-tran-chuc-nang.md).

Quy ước: **Đạt** (có bằng chứng chạy), **Không đạt**, **Chờ công ty** (cần nội dung/quyết định của công ty), **Chưa kiểm tra** (cần thiết bị, tài khoản,
môi trường thật hoặc ghi dữ liệu). Không dòng nào ghi Đạt chỉ vì đã có mã.

## Đối chiếu mục 5.4

| #   | Tiêu chuẩn                                                          | Kết quả                                                              | Bằng chứng và ghi chú                                                                                                                                                                                                          |
| --- | ------------------------------------------------------------------- | -------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 1   | Mọi file tạo/sửa đã format, kiểm tra định dạng đạt                  | **Đạt**                                                              | `npm run check` (format C#, Razor, Prettier, SQL, PowerShell; lint Razor 57 file) thoát 0; `dotnet format --verify-no-changes` đạt; `check-tracking` 12 phase, 74 task.                                                        |
| 2a  | Header, footer, hệ thống giao diện nhất quán với redriverco         | **Đạt**                                                              | `check-design`, xem 14 trang ở 6 kích thước ([responsive](kiem-tra-responsive-trinh-duyet.md)); logo chính thức đã thay.                                                                                                       |
| 2b  | Biến thể nền tối được duyệt                                         | **Chờ công ty** (duyệt) / Chưa kiểm tra (mắt)                        | Tương phản nền tối đạt axe-core và đo điểm ảnh; **chưa có người duyệt** ([danh-sach-thu-tay.md](danh-sach-thu-tay.md) A6).                                                                                                     |
| 3a  | Đủ trang và chức năng bằng hai ngôn ngữ, chuyển ngôn ngữ đúng trang | **Đạt**                                                              | 78 URL trong danh sách của `pages.spec` trả 200, một `<h1>`, không lỗi JS; 6 cặp chuyển ngôn ngữ đúng trang (`pages.spec`, `language.spec`); 4 trình duyệt.                                                                    |
| 3b  | Nhân viên cập nhật qua Backoffice mà không sửa mã                   | **Chưa kiểm tra**                                                    | Cần tài khoản và ghi database ([TD-09](ton-dong.md)).                                                                                                                                                                          |
| 4   | Sự kiện tự chuyển "Đã tổ chức"; đếm ngược không hiện khi đã qua     | **Đạt**                                                              | Test đơn vị Core (298); `access.spec`, `lists.spec`; sửa nhãn thẻ sự kiện ở T01 có test Ticketing (162).                                                                                                                       |
| 5a  | Đặt chỗ không bán vượt khi đặt đồng thời                            | **Đạt**                                                              | Test tích hợp Ticketing (đặt đồng thời).                                                                                                                                                                                       |
| 5b  | Đơn được lưu, gửi email                                             | **Đạt** (lưu, xếp hàng) / **Chưa kiểm tra** (thư thật)               | `booking.spec` (ghi dữ liệu thử, chỉ Chromium); thư xếp hàng ở `rrEmailOutbox`, SMTP dev không có máy chủ ([TD-11](ton-dong.md)).                                                                                              |
| 5c  | Xử lý được ở `/quan-ly-ve`                                          | **Chưa kiểm tra** (theo vai trò)                                     | Đã kiểm chưa đăng nhập không xem được; quyền xem/quản lý cần tài khoản ([TD-10](ton-dong.md)).                                                                                                                                 |
| 6   | Yêu cầu tư vấn được lưu, thông báo, theo dõi                        | **Đạt** (lưu, thông báo) / **Chưa kiểm tra** (theo dõi ở Backoffice) | `consult.spec` (hợp lệ, thiếu trường, spam, không JS, giới hạn tốc độ); theo dõi ở Backoffice thuộc [TD-09](ton-dong.md).                                                                                                      |
| 7a  | URL cũ chuyển hướng đúng                                            | **Đạt**                                                              | `check-redirects`: 19 dòng, 57 lượt, 0 lỗi; 404 có `<h1>` hai ngôn ngữ; `check-seo` 56 URL 0 lỗi.                                                                                                                              |
| 7b  | HTTPS hợp lệ và tự gia hạn                                          | **Chưa kiểm tra**                                                    | Chưa có tên miền/máy chủ (DL-09, DL-28) — [TD-01](ton-dong.md), Phase 11.                                                                                                                                                      |
| 8a  | Không còn liên kết lỗi                                              | **Đạt**                                                              | Quét sitemap 56 trang (`check-release-content`, `check-seo`).                                                                                                                                                                  |
| 8b  | **Không còn nội dung mẫu hoặc dữ liệu chưa xác nhận**               | **Không đạt** — Chờ công ty                                          | `check-release-content`: 4 trang còn ô chờ công ty (`/vi,en/privacy/`, `/vi,en/terms/`); mọi nội dung còn là demo ([TD-04](ton-dong.md)). Bản kỹ thuật chưa đủ điều kiện công bố.                                              |
| 9a  | Có sao lưu                                                          | **Đạt** (development)                                                | [Diễn tập sao lưu và phục hồi](dien-tap-sao-luu-phuc-hoi.md): chạy lại khi có đơn, 10 bảng khớp, Media 21 tệp, 10/10 mẫu SHA-256. Chưa diễn tập trên hạ tầng thật ([TD-03](ton-dong.md)).                                      |
| 9b  | Hướng dẫn vận hành                                                  | **Đạt** (dev) / Phase 11 (máy chủ)                                   | [dung-local](../van-hanh/dung-local.md), [chay-kiem-thu](../van-hanh/chay-kiem-thu.md), [sao-luu-phuc-hoi](../van-hanh/sao-luu-phuc-hoi.md), [quy-trinh-schema](../van-hanh/quy-trinh-schema.md); `deploy.md` viết ở Phase 11. |
| 9c  | Phương án quay lại bản trước                                        | **Đạt** (tài liệu) / Chưa diễn tập trên máy chủ                      | [ghi-chu-phat-hanh.md](../van-hanh/ghi-chu-phat-hanh.md) mục "Quay lại bản trước".                                                                                                                                             |

## Kiểm tra phi chức năng (ngoài 5.4, theo kế hoạch Phase 10)

| Nội dung                 | Kết quả             | Bằng chứng                                                                                                                                                           |
| ------------------------ | ------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Responsive, trình duyệt  | Đạt (4 trình duyệt) | [Biên bản](kiem-tra-responsive-trinh-duyet.md): 122 ca đạt. Safari/iPhone thật: Chưa kiểm tra.                                                                       |
| Truy cập WCAG 2.2 AA     | Đạt (tự động)       | [Biên bản](kiem-tra-truy-cap.md): axe 56 URL × 2 viewport 0 vi phạm. 2.2.2 chờ quyết định ([TD-08](ton-dong.md)); trình đọc màn hình Chưa kiểm tra.                  |
| Hiệu năng                | Đạt (development)   | [Biên bản](kiem-tra-hieu-nang.md): Lighthouse mobile 12/12 trang (Perf 97–100, LCP ≤ 2,4 s, CLS ≤ 0,0012), INP ≤ 104 ms. Đo lại trên staging ([TD-07](ton-dong.md)). |
| Chất lượng mã, migration | Đạt                 | [Biên bản](kiem-tra-chat-luong-ma-migration.md): 3 kịch bản (trống, có dữ liệu, script EF), chạy lại khi có đơn.                                                     |

## Bản kỹ thuật gói RC

Gói dựng ngoài Git ở `artifacts/phase-10/rc/` từ commit `da711e0`: `redriver-entertainment-rc.zip` (bản `dotnet publish -c Release`, 168,1 MB nén, không có
`appsettings.Development.json`, không có media, quét không thấy chuỗi mật khẩu), `ticketing-schema.sql` (idempotent), `usync-v17-danh-sach.txt` (353 tệp),
`khoa-cau-hinh.md` (chỉ tên khóa). Chạy thử bản publish: `/vi/`, `/en/`, trang sự kiện, `/vi/contact/`, `sitemap.xml`, `robots.txt` đều 200.
Băm SHA-256 ghi trong [nhật ký](../../NHAT-KY-TRIEN-KHAI.md). Tag `rc-1` tạo ngày 22/12/2026 theo yêu cầu người dùng, trên commit `dd0cace`, đã đẩy lên `origin`.

## Kết luận kỹ thuật

- **Đạt ở mức kỹ thuật** trên môi trường development với nội dung demo: mọi chức năng chạy được ở dev đều Đạt; không có lỗi mã chưa xử lý được biết.
- **Chưa đủ điều kiện công bố:** 1 dòng **Không đạt** (nội dung mẫu, chờ công ty) và 6 dòng còn phần **Chưa kiểm tra** hoặc **Chờ công ty** (Backoffice, `/quan-ly-ve` theo vai trò, email thật, tư vấn theo dõi ở Backoffice, HTTPS, duyệt nền tối).
- Tồn đọng và nơi xử lý: [ton-dong.md](ton-dong.md) (4 mục chặn phát hành, 9 mục phải xử lý trước công bố).

## Duyệt của người dùng

**Phần dưới để trống cho người dùng điền; AI không điền.**

| Mục cần quyết                                                                             | Quyết định (Đồng ý / Không / Ghi chú) |
| ----------------------------------------------------------------------------------------- | ------------------------------------- |
| Nghiệm thu **bản kỹ thuật** (dev, nội dung demo) hay chờ nội dung thật rồi nghiệm thu lại |                                       |
| Tạo tag `rc-1` trên commit nào (và đẩy lên GitHub hay chỉ giữ cục bộ)                     |                                       |
| Tồn đọng nào chuyển sang Phase 11 (mặc định: TD-01 đến TD-07, TD-11, TD-13)               |                                       |
| Quyết định WCAG 2.2.2 (TD-08): nút tạm dừng, tôn trọng giảm chuyển động, hay giữ nguyên   |                                       |
| Người duyệt                                                                               | Họ tên, ngày:                         |
