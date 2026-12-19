# Đặc tả responsive, chuyển động và trạng thái — P01-T06

**Trạng thái:** Hoàn thành kỹ thuật — chờ duyệt. Phần chung (header, menu, banner, lưới, form liên hệ, tin tức, footer)
giữ nguyên [đặc tả redriverco](../../../redriver-website/docs/phase-1/dac-ta-responsive.md) (bản ngoài repo, commit
d8fdd6e); tài liệu này chỉ ghi phần của Red River Entertainment. Dùng cùng [design system](design-system.md) và
[bộ mẫu](prototype/index.html).

## 1. Kích thước kiểm tra và ứng xử theo mốc

Kích thước bắt buộc: 360, 390, 768, 1024, 1440, 1920px. Mốc CSS: 40rem (640px), 48rem (768px), 64rem (1024px), như
redriverco. Kết quả đo ở [anh/kiem-tra-tran-ngang.json](anh/kiem-tra-tran-ngang.json): 320/320 trường hợp không tràn ngang.

| Thành phần                        | 360–767                                   | 768–1023           | ≥ 1024                              |
| --------------------------------- | ----------------------------------------- | ------------------ | ----------------------------------- |
| Logo header                       | Ảnh 7,5rem, chữ phụ 11px (dưới 480px)     | Ảnh 10,5rem        | Ảnh 10,5rem                         |
| Mở đầu Trang chủ (nền tối)        | Chữ giữa trên ảnh, đếm ngược 3 ô một hàng | Như mobile         | Như mobile, ảnh tràn viền           |
| Lưới thẻ sự kiện, album           | 1 cột                                     | 2 cột              | 3 cột                               |
| Thẻ sự kiện nổi bật               | Ảnh trên, chữ dưới                        | Như mobile         | Ảnh 7, chữ 5                        |
| Không gian (Trang chủ, 4 ô)       | 1 cột                                     | 2 cột              | 4 cột, ô 3:4                        |
| Sự kiện đã tổ chức (mosaic)       | 1 cột                                     | 2 cột              | Một ô lớn, hai ô nhỏ                |
| Thông tin nhanh sự kiện           | 1 cột                                     | 2 cột              | 4 cột                               |
| Thân trang sự kiện / form giữ chỗ | Nội dung rồi khối vé (xếp dọc)            | Như mobile         | Nội dung 7, khối vé 5 dính khi cuộn |
| Nghệ sĩ                           | 2 cột                                     | 3 cột              | 3 cột                               |
| Dòng hạng vé trong form           | Tên, giá trên; nút −/+ dưới (dưới 640px)  | Tên trái, nút phải | Như 768                             |
| Tab, lọc sự kiện                  | Xuống dòng, nút cao tối thiểu 44px        | Một hàng           | Một hàng                            |
| Dịch vụ đi kèm, loại sự kiện      | 1 cột                                     | 2 cột              | 4 cột                               |
| Tiện ích không gian               | 1 cột                                     | 2 cột              | 2 cột                               |

Dưới 360px không nằm trong phạm vi (ở 320px header tràn 10px).

## 2. Ảnh: tỷ lệ, crop và điểm lấy nét

| Khung                            | Tỷ lệ                        | Điểm lấy nét                                     |
| -------------------------------- | ---------------------------- | ------------------------------------------------ |
| Mở đầu Trang chủ, banner sự kiện | Tràn viền, cắt theo màn hình | Sân khấu ở giữa; chữ đè lên có lớp tối phủ       |
| Thẻ sự kiện, album, tin          | 3:2                          | Chủ thể giữa khung, tránh chữ trên poster bị cắt |
| Ô không gian Trang chủ           | 3:4 (desktop)                | Tâm phòng; ảnh ngang bị cắt hai bên              |
| Nghệ sĩ                          | 4:5                          | Khuôn mặt ở 1/3 trên                             |
| Ảnh trong bài, album             | Giữ tỷ lệ gốc trong lightbox | —                                                |

Ảnh thiếu: khung giữ đúng tỷ lệ, nền xám có logo mờ, dòng "Cần ảnh: …" — bố cục không nhảy khi ảnh về sau. Phase 4 lấy
điểm lấy nét từ Media Library của Umbraco.

## 3. Hover, focus và vùng nhấn

- Vùng nhấn tối thiểu 44 × 44px (nút −/+, tab, nút lọc, nút lightbox).
- Focus: viền 3px màu `text` cách 2px, có quầng trắng (redriverco); trên nền tối viền trắng (`dark-focus`); không bỏ outline.
- Thẻ sự kiện: hover/focus đổi vạch dưới sang đỏ như thẻ redriverco; cả thẻ là một liên kết.
- Trạng thái không chỉ bằng màu: nhãn vé có chữ; hạng hết vé có chữ "Hết vé" và giá gạch; nút bị tắt có lý do bên cạnh.
- Liên kết mở tab mới có ký hiệu ↗ và chữ ẩn "(mở tab mới)".

### Bàn phím theo component (đã thử ngày 18/12/2026 trong trình duyệt tích hợp)

| Component                 | Phím                                                                                 | Kết quả |
| ------------------------- | ------------------------------------------------------------------------------------ | ------- |
| Mega menu                 | Enter mở, Escape đóng, focus về nút mở                                               | Đạt     |
| Menu mobile               | Mở khóa cuộn nền, Escape đóng, focus về nút Menu                                     | Đạt     |
| Nút −/+ form giữ chỗ      | Tab tới nút, Enter và Space đều cộng một vé, tổng cập nhật                           | Đạt     |
| Tóm tắt lỗi M03, M07      | Nhận focus khi mở trạng thái lỗi; liên kết nhảy tới trường, trường có `aria-invalid` | Đạt     |
| Lightbox album            | Enter mở, ← → chuyển ảnh, Escape đóng, focus về ảnh đã mở                            | Đạt     |
| Bản đồ M07                | Enter trên "Hiện bản đồ" mở khung, focus chuyển vào khung, nút ẩn                    | Đạt     |
| Tab, lọc sự kiện, khối vé | Là liên kết/nút thường, theo thứ tự Tab                                              | Đạt     |

## 4. Chuyển động

Giữ quy tắc redriverco: hiện dần khi cuộn 200–400ms, luôn chạy (kể cả khi máy bật giảm chuyển động, theo kế hoạch mục
1.4); tắt script thì mọi thứ hiện sẵn; `?motion=off` để chụp ảnh, kiểm tra. Thêm riêng: đồng hồ đếm ngược đổi số mỗi
phút, không nhấp nháy, không đếm giây.

## 5. Loading, rỗng và lỗi

| Tình huống                | Hiển thị                                                        | Mẫu                          |
| ------------------------- | --------------------------------------------------------------- | ---------------------------- |
| Đang tải                  | Khung xám nhấp nháy nhẹ đúng kích thước nội dung                | M15                          |
| Không có sự kiện sắp tới  | Ẩn section; danh sách hiện thông báo và nút Đã tổ chức, Liên hệ | M01 `no-events`, M08 `empty` |
| Section tùy chọn rỗng     | Ẩn cả tiêu đề                                                   | M06, M09                     |
| Thông số chưa xác nhận    | Nhãn "Chờ xác nhận (DL-xx)"                                     | M06, M07                     |
| Tìm không thấy            | Thông báo và <Xóa bộ lọc>                                       | M10 `no-results`             |
| Album rỗng, chưa có album | Thông báo và liên kết về                                        | M12, M13 `empty`             |
| Lỗi tải                   | Khung báo lỗi, lời khuyên thử lại hoặc gọi hotline              | M15                          |
| 404                       | Liên kết Trang chủ, Sự kiện, Liên hệ                            | M15                          |

## 6. Trạng thái form

| Trạng thái    | Form giữ chỗ (M03)                           | Form tư vấn (M07)       |
| ------------- | -------------------------------------------- | ----------------------- |
| Lỗi trường    | Tóm tắt lỗi nhận focus, lỗi dưới từng trường | Như M03                 |
| Quá số vé     | Thông báo tối đa 10 vé, nút + tắt            | —                       |
| Hạng vừa hết  | Báo hạng hết, dòng hạng chuyển "Hết vé"      | —                       |
| Đang gửi      | Nút "Đang gửi", `aria-busy`, không gửi lại   | (Phase 7)               |
| Lưu lỗi       | Giữ nội dung đã nhập, gợi ý gọi hotline      | (Phase 7)               |
| Gửi quá nhanh | Báo thử lại sau ít phút                      | (Phase 7)               |
| Thành công    | Sang trang xác nhận (M04)                    | Thông báo xanh, ẩn form |

## 7. Ngôn ngữ và độ dài chữ

Chữ hiển thị trên trang có bản EN; một số nhãn ẩn còn tiếng Việt (xem giới hạn ở [README](README.md), mục 6); tên tiếng Anh dài nhất ("Professional Sound, Lighting, LED Screens & Musical Instruments", "Sample
Concert: An Evening of Vietnamese Ballads and Contemporary Jazz") được dùng trong mẫu để thử xuống dòng; không cắt chữ
bằng dấu ba chấm. Đổi ngôn ngữ giữ trạng thái `?state=` và các tham số khác của trang.
