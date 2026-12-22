# Kiểm tra responsive và trình duyệt — Phase 10 (P10-T02)

**Ngày chạy:** 22/12/2026 (Asia/Bangkok, UTC+07:00). **Công cụ:** `tests/e2e/responsive.spec.mjs` (Playwright 1.66), website bản Release
`http://localhost:5180`, bộ demo. Chỉ đọc, không gửi form. Ảnh chụp từng trang × kích thước ở `artifacts/phase-10/screens/` (322 ảnh, ngoài Git).
Cách chạy lại: [chay-kiem-thu.md](../van-hanh/chay-kiem-thu.md).

## Phạm vi

- **Kích thước:** 360×740, 390×844, 768×1024, 1024×768, 1440×900, 1920×1080; thêm **640×400** (tương đương zoom 200% ở màn hình 1280 px) và
  **320×640** (mốc reflow của WCAG 1.4.10).
- **Trang (14):** Trang chủ `/vi/`, `/en/`; danh sách sự kiện; chi tiết sự kiện `new-year-gala` (cũng là ô đặt chỗ) ở `/vi`, `/en`; tin tức (danh sách
  và bài); thư viện ảnh (danh sách và album); Không gian & Dịch vụ (danh sách và chi tiết); Liên hệ `/vi`, `/en`; tin tức `/en`.
- **Trình duyệt:** Chromium (Chrome), Edge (`msedge`), Firefox, WebKit (nhân Safari). Edge chỉ chạy 2 kích thước (360, 1440) vì cùng nhân Chromium.
- **Mỗi kích thước kiểm 4 điều:** (1) mọi trang không cuộn ngang (`scrollWidth ≤ clientWidth`); (2) menu mở/đóng được (ngăn kéo ở điện thoại và máy tính
  bảng, thanh ngang ở máy tính) và Escape đóng; (3) lightbox mở được, ảnh nằm trong màn hình, Escape đóng; (4) form tư vấn và ô số vé hiển thị đủ,
  không tràn khỏi khung nhìn, nút gửi tới được.

## Kết quả

| Trình duyệt | Đạt     | Bỏ qua (có chủ đích)          | Lỗi |
| ----------- | ------- | ----------------------------- | --- |
| Chromium    | 32      | 0                             | 0   |
| Edge        | 26      | 6 (kích thước ngoài 360/1440) | 0   |
| Firefox     | 32      | 0                             | 0   |
| WebKit      | 32      | 0                             | 0   |
| **Tổng**    | **122** | 6                             | 0   |

Chạy 2 lượt: lượt đầu (trước khi sửa) đạt 32 + 90 ca; lượt sau khi sửa CSS và header đạt lại 122 ca, cộng 16 ca `pages language lists access` trên Chromium
không hồi quy.

## Lỗi tìm thấy và đã sửa

| #   | Phát hiện                                                                                                                                                                                      | Cách sửa                                                                                                                               |
| --- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------- |
| 1   | Trang **Liên hệ, bài tin, xác nhận đơn, 404** không có banner nhưng header vẫn trong suốt và nằm đè lên nội dung: breadcrumb và tiêu đề bị che 24–60 px (14 URL × mọi kích thước).             | `Views/layout.cshtml`: các trang không có banner dùng header trắng, dính đầu trang như trang trong.                                    |
| 2   | Chữ nhỏ trên ảnh hero ở **điện thoại** (ngày giờ 4,25:1, địa điểm 3,50:1, nhãn đếm ngược 3,65:1, breadcrumb sự kiện 4,26:1) dưới 4,5:1; axe-core không đo được chữ trên ảnh nên phải đo riêng. | `banner.css`, `hero.css`: thêm lớp phủ tối đều ở ≤ 47,99rem; đo lại điểm ảnh sau lớp phủ đạt ≥ 4,5:1 (chữ lớn ≥ 3:1) ở 390 và 1440 px. |
| 3   | Ô đồng ý của form tư vấn 22×22 px, dưới 24×24 (WCAG 2.5.8).                                                                                                                                    | `contact.css`: 24×24 px.                                                                                                               |

## Giới hạn của lần kiểm này

- WebKit của Playwright **không phải Safari**: cùng nhân dựng hình nhưng khác chuỗi tính năng, thanh địa chỉ iOS, bàn phím ảo. Safari macOS/iOS thật
  nằm trong [danh-sach-thu-tay.md](danh-sach-thu-tay.md) (chưa kiểm).
- Zoom 200% được mô phỏng bằng viewport 640 px, không phải thao tác phóng to của trình duyệt (cho cùng kết quả bố cục, nhưng không kiểm cỡ chữ tối thiểu
  của hệ điều hành).
- Dữ liệu là bộ demo; ảnh và độ dài chữ thật có thể làm tràn dòng ở nơi demo chưa gặp.
- Nền tối (`is-dark`) kiểm qua axe-core và đo tương phản, chưa duyệt bằng mắt toàn bộ trang.
