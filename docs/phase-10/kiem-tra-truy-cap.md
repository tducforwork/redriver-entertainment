# Kiểm tra truy cập (WCAG 2.2 AA) — Phase 10 (P10-T02)

**Ngày chạy:** 22/12/2026 (Asia/Bangkok, UTC+07:00). **Công cụ:** `scripts/check-a11y.mjs` (axe-core 4.14, thẻ `wcag2a`, `wcag2aa`, `wcag21aa`,
`wcag22aa`, +4 test), `tests/e2e/a11y.spec.mjs` (Chromium). Website bản Release `http://localhost:5180`.

## Phương pháp

| Lớp kiểm                        | Cách làm                                                                                                                                                                                           | Kết quả         |
| ------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------- |
| Quét tĩnh toàn bộ sitemap       | `check-a11y.mjs`: 56 URL × 2 viewport (1280×800, 390×844). Chặn khi có vi phạm `critical` hoặc `serious`; còn lại (`moderate`, `minor`) vào mục khác.                                              | 0 chặn, 0 khác  |
| Trạng thái tương tác            | `a11y.spec.mjs`: menu di động đang mở; lightbox đang mở; form tư vấn đang hiện lỗi; ô đặt chỗ sau khi bấm gửi thiếu thông tin; ba trang tiếng Anh.                                                 | 5/5 đạt         |
| Chữ trên ảnh (1.4.3)            | axe-core đánh dấu "chưa xác định" cho chữ nằm trên ảnh nền, nên đo riêng: ẩn chữ, chụp nền sau từng dòng chữ, tính tỉ lệ tương phản từng điểm ảnh, lấy phân vị thứ 5. 6 trang hero × 390, 1440 px. | 2/2 đạt sau sửa |
| Bàn phím (2.1.1, 2.4.7, 2.4.11) | Tab qua mọi điểm dừng của 4 trang (tối đa 120 bước): mỗi điểm phải có dấu hiệu focus (outline hoặc bóng) và không bị phần tử khác che tại tâm điểm. Hai độ rộng 390, 1440 px.                      | 2/2 đạt sau sửa |
| Vùng chạm (2.5.8)               | Mọi liên kết, nút, ô nhập hiển thị trên 4 trang phải ≥ 24×24 px, trừ liên kết nằm giữa đoạn văn và ô bẫy spam ẩn (`aria-hidden`).                                                                  | 2/2 đạt sau sửa |
| Reflow (1.4.10), zoom 200%      | `responsive.spec.mjs` ở 320 px và 640 px: không cuộn ngang trên 14 trang, mọi chức năng còn dùng được. Xem [kiem-tra-responsive-trinh-duyet.md](kiem-tra-responsive-trinh-duyet.md).               | Đạt             |

## Lỗi tìm thấy và đã sửa

| #   | Phát hiện                                                                                                                                       | Tiêu chí | Cách sửa                                                                             |
| --- | ----------------------------------------------------------------------------------------------------------------------------------------------- | -------- | ------------------------------------------------------------------------------------ |
| 1   | Liên kết "Về thư viện ảnh" trên 3 trang album (nền tối) tương phản 1,12:1; 12 vi phạm `serious` ở quét đầu (3 album × 2 ngôn ngữ × 2 viewport). | 1.4.3    | `dark.css`: `.is-dark .more a` dùng `--text`, hover `--accent`. Quét lại: 0 vi phạm. |
| 2   | Chữ nhỏ trên hero điện thoại dưới 4,5:1.                                                                                                        | 1.4.3    | Lớp phủ tối đều ở điện thoại (`banner.css`, `hero.css`).                             |
| 3   | Header trong suốt che breadcrumb và tiêu đề ở trang không có banner.                                                                            | 2.4.11   | `layout.cshtml`: header trắng cho các trang này.                                     |
| 4   | Ô đồng ý của form tư vấn 22×22 px.                                                                                                              | 2.5.8    | `contact.css`: 24×24 px.                                                             |

## Chuyển sang sổ tồn đọng (chưa sửa, có lý do)

| Mục                                                                                                                                                                                                                                                                      | Tiêu chí     | Vì sao chưa sửa                                                                                                                                                                                             |
| ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ------------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Cập nhật 22/12/2026:** hero đã có nút tạm dừng (`slides.spec.mjs`), chỉ còn nút hotline. Ghi ban đầu: Hero Trang chủ tự đổi cảnh nền mỗi 6 giây (`home.ts`), không có nút tạm dừng; nút hotline lắc vòng lặp mỗi 4 giây. Cả hai tự chạy quá 5 giây cùng nội dung khác. | 2.2.2 (A)    | Kế hoạch website mục 1.4 ghi "animation luôn chạy", nên `prefers-reduced-motion` cũng không tắt chúng (video hero đã tôn trọng). Cần chủ sản phẩm quyết: thêm nút tạm dừng hoặc tôn trọng giảm chuyển động. |
| Chữ nền tối (`is-dark`) chỉ kiểm bằng axe-core và đo điểm ảnh, chưa duyệt bằng mắt toàn bộ.                                                                                                                                                                              | 1.4.3        | Thuộc [danh-sach-thu-tay.md](danh-sach-thu-tay.md).                                                                                                                                                         |
| Trình đọc màn hình (NVDA, VoiceOver): thứ tự đọc, thông báo `role="alert"` của form, tên nút lightbox.                                                                                                                                                                   | 4.1.3, 1.3.1 | Không có thiết bị/ phần mềm trong phiên; nằm trong danh sách thử tay.                                                                                                                                       |

## Giới hạn

axe-core chỉ bắt được khoảng một nửa lỗi truy cập; phần còn lại (ngữ nghĩa thật sự phù hợp, thứ tự đọc, văn bản thay thế đúng nghĩa với ảnh thật) cần
người xem. Quét chạy trên bộ demo và Chromium; Firefox/WebKit không chạy axe-core. Trang Backoffice không thuộc phạm vi.
