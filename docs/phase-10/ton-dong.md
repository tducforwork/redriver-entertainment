# Sổ tồn đọng sau Phase 10 (P10-T06)

**Cập nhật:** 22/12/2026 (Asia/Bangkok, UTC+07:00). Gom từ P10-T01 đến T05 và báo cáo Phase 9. Mỗi mục có nguồn, mức, đề xuất và nơi xử lý.
Không có mục nào trong sổ này là lỗi mã chưa biết: các lỗi tìm thấy trong Phase 10 đã sửa ngay (xem từng biên bản).

**Bốn nhóm:**

- **Chặn phát hành:** không đưa lên production khi chưa xong (môi trường, cấu hình, dữ liệu thật).
- **Phải sửa/kiểm trước công bố:** việc kỹ thuật hoặc kiểm tra mở website cho công chúng thì phải xong; có thể làm trên staging.
- **Sửa sau:** cải tiến, không ảnh hưởng nghiệm thu.
- **Chờ công ty:** chỉ công ty cung cấp hoặc quyết định được.

## 1. Chặn phát hành

| Mã    | Mục                                                                                                                                                                                  | Nguồn                                        | Đề xuất                                                                                                | Xử lý                  |
| ----- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | -------------------------------------------- | ------------------------------------------------------------------------------------------------------ | ---------------------- |
| TD-01 | Máy chủ staging/production (IIS, SQL Server, SMTP), tên miền, chứng chỉ HTTPS tự gia hạn, `Seo:PublicBaseUrl` thật. Hiện chỉ có LocalDB, HTTP localhost.                             | C7 "HTTPS", DL-09, DL-28                     | Dựng staging trước, triển khai gói RC, chạy lại `check-seo`, `check-redirects` với địa chỉ thật.       | Phase 11               |
| TD-02 | Bật nhận đơn và tư vấn: `Ticketing:AcceptBookings`, `Consult:AcceptSubmissions` đang `false`; chưa có người nhận (`Ticketing:Recipients:Orders`, `Consult:Recipients`) và SMTP thật. | Cấu hình, DL-06, DL-27                       | Đặt khóa ở môi trường (danh sách ở [ghi-chu-phat-hanh.md](../van-hanh/ghi-chu-phat-hanh.md)), gửi thử. | Phase 11               |
| TD-03 | Sao lưu và phục hồi trên hạ tầng thật; phương án quay lại bản trước đã diễn tập trên LocalDB, chưa trên máy chủ.                                                                     | C9, [diễn tập](dien-tap-sao-luu-phuc-hoi.md) | Diễn tập lại trên staging, chốt nơi lưu, thời hạn giữ, người chịu trách nhiệm.                         | Phase 11               |
| TD-04 | Nội dung mẫu: 4 ô chờ công ty ở Chính sách bảo mật và Điều khoản (`/vi,en/privacy/`, `/vi,en/terms/`) — `check-release-content` báo **Không đạt**; toàn bộ nội dung còn là bộ demo.  | C8, `check-release-content`                  | Công ty giao nội dung thật; chạy `clean-dev-data.mjs` (xem trước, rồi `--execute` khi được đồng ý).    | Chờ công ty → Phase 11 |

## 2. Phải sửa/kiểm trước công bố

| Mã    | Mục                                                                                                                                                                                                           | Nguồn            | Đề xuất                                                                                                                                 | Xử lý                   |
| ----- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------- | --------------------------------------------------------------------------------------------------------------------------------------- | ----------------------- |
| TD-05 | **Thiếu tiêu đề bảo mật toàn trang:** Content-Security-Policy, Strict-Transport-Security, X-Content-Type-Options, chống nhúng khung (`frame-ancestors`/X-Frame-Options), Referrer-Policy, Permissions-Policy. | P10-T04          | Thêm middleware có test (CSP phải cho phép Backoffice Umbraco, Google Maps nếu dùng, font tự lưu); thử trên staging trước khi bật HSTS. | Phase 11                |
| TD-06 | Bật nén động và cache tĩnh ở IIS (HTML nén ở IIS, không nén ở ứng dụng vì BREACH — ruling trong nhật ký T03).                                                                                                 | P10-T03          | Cấu hình `urlCompression`/`staticContent` trong `web.config` mẫu; đo lại.                                                               | Phase 11                |
| TD-07 | Đo lại Lighthouse mobile và INP trên staging với ảnh thật (số hiện nay là development, ảnh demo, mô phỏng 4G).                                                                                                | P10-T03          | Chạy `run-lighthouse.mjs` với địa chỉ staging (công cụ hiện chỉ cho localhost — thêm cờ cho phép staging có chủ đích).                  | Phase 11                |
| TD-08 | Hero Trang chủ tự đổi cảnh mỗi 6 giây và nút hotline lắc vòng lặp chạy quá 5 giây không có nút tạm dừng (WCAG 2.2.2, mức A). Kế hoạch mục 1.4 ghi "animation luôn chạy" nên chưa đổi.                         | P10-T02          | Chủ sản phẩm chọn: thêm nút tạm dừng, hoặc tôn trọng `prefers-reduced-motion` cho hai chuyển động này. Hero video đã tôn trọng.         | Chủ sản phẩm → Phase 11 |
| TD-09 | Backoffice: tạo/sửa/xuất bản sự kiện, tin, album, không gian; mục Tư vấn (xem, đổi trạng thái). **Chưa kiểm tra** (cần tài khoản và ghi vào database).                                                        | P10-T01 (C3, C6) | Làm theo [danh-sach-thu-tay.md](danh-sach-thu-tay.md) mục C khi được đồng ý ghi dữ liệu; hoặc trên staging.                             | Người dùng / Phase 11   |
| TD-10 | `/quan-ly-ve` theo quyền (không đăng nhập, quyền xem, quyền quản lý): đổi trạng thái và xử lý đơn. **Chưa kiểm tra** ở mức vai trò (đã kiểm chưa đăng nhập không xem được).                                   | P10-T01 (C5)     | Như TD-09, cần tài khoản các vai trò (DL-27).                                                                                           | Người dùng / Phase 11   |
| TD-11 | Email thật tới hộp thư khách và nhân viên (dev chỉ xếp hàng `rrEmailOutbox`).                                                                                                                                 | P10-T01 (C5)     | Thử trên staging với SMTP thật và hộp thư công ty.                                                                                      | Phase 11                |
| TD-12 | Safari macOS/iPhone thật, vuốt ảnh trong lightbox trên điện thoại thật, NVDA/VoiceOver, duyệt mắt nền tối. **Chưa kiểm tra** (không có thiết bị).                                                             | P10-T02          | [danh-sach-thu-tay.md](danh-sach-thu-tay.md) mục A, B.                                                                                  | Người dùng / công ty    |
| TD-13 | Production: `robots.txt` cho phép, `PublicBaseUrl` thật trong canonical, hreflang, sitemap (chỉ có test đơn vị).                                                                                              | P09, P10-T01     | Chạy `check-seo` với tên miền thật khi có (DL-09).                                                                                      | Phase 11                |

## 3. Sửa sau

| Mã    | Mục                                                                                                                    | Nguồn   | Đề xuất                                                                 | Xử lý           |
| ----- | ---------------------------------------------------------------------------------------------------------------------- | ------- | ----------------------------------------------------------------------- | --------------- |
| TD-14 | Font TTF nên đổi WOFF2 (nhỏ hơn); hiện đã nén Brotli và cache 30 ngày.                                                 | P10-T03 | Đổi khi sửa hệ thống font; đo lại LCP.                                  | Sau             |
| TD-15 | Ảnh chia sẻ dự phòng là logo, chưa có ảnh 1200×630.                                                                    | P09     | Thêm ảnh khi có ảnh thật (DL-23).                                       | Sau             |
| TD-16 | Canonical của trang phân trang về trang không tham số.                                                                 | P09     | Cân nhắc canonical riêng theo trang nếu cần SEO.                        | Sau             |
| TD-17 | Dữ liệu thử còn trong database dev (2 đơn, 11 yêu cầu tư vấn, 7 thư trong hàng đợi, toàn dữ liệu giả `@example.test`). | P10-T01 | `clean-dev-data.mjs` xem trước rồi `--execute` khi được đồng ý.         | Người dùng      |
| TD-18 | Ca e2e ghi dữ liệu chạm giới hạn tốc độ nếu chạy lại trong 10 phút.                                                    | P10-T01 | Đã ghi ở [chay-kiem-thu.md](../van-hanh/chay-kiem-thu.md); chờ 10 phút. | Đã tài liệu hóa |
| TD-19 | Axe-core chỉ chạy trên Chromium; Firefox/WebKit chỉ kiểm bố cục.                                                       | P10-T02 | Thêm axe vào CI nếu có.                                                 | Sau             |

## 4. Chờ công ty

Các mục đã nằm trong [danh sách dữ liệu chờ](../phase-0/chuyen-url-va-du-lieu-cho.md); sổ này chỉ trỏ tới.

| Nhóm                              | Mã dữ liệu chờ                    | Cần để                                                  |
| --------------------------------- | --------------------------------- | ------------------------------------------------------- |
| Thương hiệu, pháp nhân, liên hệ   | DL-01, 03, 04, 05, 06, 07, 08, 29 | Chân trang, liên hệ, SEO, chính sách                    |
| Tên miền, hạ tầng, người vận hành | DL-09, 27, 28                     | Phase 11 (staging, production, tài khoản)               |
| Không gian, dịch vụ, thiết bị     | DL-10 đến 15                      | Nội dung thật các trang Không gian & Dịch vụ            |
| Sự kiện, vé                       | DL-16 đến 19                      | Sự kiện thật, hạng vé, giá, cách thu tiền               |
| Chính sách                        | DL-20, 21                         | Gỡ 4 ô chờ ở Chính sách và Điều khoản (TD-04)           |
| Đối tác, ảnh, video, bài cũ       | DL-22, 23, 24, 25                 | Đối tác công bố, quyền ảnh, ảnh mới, bỏ/viết lại bài cũ |
| Bản dịch                          | DL-26                             | Hiệu đính tiếng Anh                                     |
| Duyệt giao diện                   | (không có mã)                     | Duyệt biến thể nền tối (mục 5.4 gạch 2)                 |

**Thay đổi phạm vi chưa làm (ghi ở AGENTS.md):** sơ đồ ghế, thanh toán trực tuyến, vé QR là yêu cầu mới, phải ghi thay đổi phạm vi trước khi làm.
