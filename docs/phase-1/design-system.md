# Design system — P01-T03

**Trạng thái:** Hoàn thành kỹ thuật — chờ duyệt. Hệ thống thiết kế **kế thừa** website tập đoàn redriverco (commit
d8fdd6e) và chỉ thêm phần riêng của Red River Entertainment: biến thể nền tối và thành phần sự kiện, đặt chỗ.
**Nguồn token:** [tokens/design-tokens.json](tokens/design-tokens.json) (bản redriverco cộng nhóm `dark` và cặp tương
phản mới). **Mã chạy được:** [prototype/src/css](prototype/src/css), build ra `prototype/assets/site.css`.

## 1. Phần kế thừa

Màu, font (Cormorant Garamond, Plus Jakarta Sans, Saira Semi Condensed), cỡ chữ, khoảng cách, lưới 12 cột, nút, header,
mega menu, menu mobile, banner, thẻ, FAQ, footer, form liên hệ, tin tức, lightbox và chuyển động giữ nguyên redriverco.
Danh sách file, commit và cách so khớp ở [nguon-ke-thua.md](nguon-ke-thua.md). Lý do: website Entertainment là một nhánh
của hệ sinh thái Red River; người dùng đi giữa hai website thấy cùng một header, cùng cách bấm.

## 2. Nhận diện tạm

- Logo: logo Red River (file redriverco) kèm chữ "Entertainment" dựng bằng CSS (`.logo--ent`, `.logo__sub`), chờ logo
  riêng (DL-01, DL-02). Dưới 480px logo header thu nhỏ; ở footer chữ phụ 0,75rem để vừa khung 7,5rem.
- Không đổi màu thương hiệu: đỏ `#E51A28` và hai biến thể đậm của redriverco.

## 3. Biến thể nền tối

Sự kiện và biểu diễn cần không khí sân khấu, nên một số section dùng nền tối (`.is-dark`): mở đầu Trang chủ, banner sự
kiện, Sự kiện đã tổ chức, Thư viện ảnh, album, ảnh không gian. Phần còn lại nền sáng như redriverco.

| Token                 | Mã        | Dùng cho                                                                            |
| --------------------- | --------- | ----------------------------------------------------------------------------------- |
| `dark-surface`        | `#161816` | Nền section tối                                                                     |
| `dark-surface-raised` | `#202320` | Thẻ, khối nổi trên nền tối                                                          |
| `dark-text`           | `#FFFFFF` | Chữ chính                                                                           |
| `dark-text-muted`     | `#A8ACA8` | Chữ phụ                                                                             |
| `dark-line`           | `#3A3D3A` | Đường phân cách                                                                     |
| `dark-accent`         | `#FF6B73` | Liên kết, nhãn Hết vé (đỏ thương hiệu không đủ tương phản cho chữ nhỏ trên nền tối) |
| `dark-focus`          | `#FFFFFF` | Vòng focus                                                                          |
| `dark-success`        | `#6FCF97` | Nhãn Đang mở đặt chỗ                                                                |
| `dark-warning`        | `#F2C14E` | Nhãn Sắp mở bán                                                                     |

Cách dùng: thêm class `is-dark` cho section; `components/dark.css` đặt biến ngữ cảnh (`--surface`, `--text`,
`--text-muted`, `--accent`, `--line`, `--focus`, `--success`, `--warning`, `--placeholder`) mà các thành phần mới đọc.
Nút chính giữ nền đỏ đậm của redriverco ở cả hai nền.

## 4. Tương phản

Tính bằng `contrastTable` trong `scripts/check-design.mjs` từ `design-tokens.json` ngày 18/12/2026; `npm run check:design`
báo lỗi nếu cặp nào dưới mức tối thiểu. Tất cả đạt.

| Chữ               | Nền                   | Tỷ lệ   | Tối thiểu | Dùng cho                                    |
| ----------------- | --------------------- | ------- | --------- | ------------------------------------------- |
| `text`            | `surface`             | 15.88:1 | 4.5:1     | Chữ chính                                   |
| `text`            | `surface-warm`        | 14.69:1 | 4.5:1     | Chữ chính, nền xen kẽ                       |
| `text-muted`      | `surface`             | 5.84:1  | 4.5:1     | Chữ phụ                                     |
| `text-muted`      | `surface-warm`        | 5.40:1  | 4.5:1     | Chữ phụ, nền xen kẽ                         |
| `text-muted`      | `surface-sunken`      | 4.85:1  | 4.5:1     | Mô tả khung ảnh chờ                         |
| `red-strong`      | `surface`             | 6.31:1  | 4.5:1     | Liên kết, nút chính                         |
| `red-strong`      | `surface-warm`        | 5.84:1  | 4.5:1     | Liên kết trên nền xen kẽ                    |
| `surface`         | `red-strong`          | 6.31:1  | 4.5:1     | Chữ trắng trên nút chính                    |
| `red-deep`        | `surface`             | 8.85:1  | 4.5:1     | Hover                                       |
| `brand-red`       | `surface`             | 4.66:1  | 3:1       | Đường nhấn                                  |
| `error`           | `surface`             | 6.54:1  | 4.5:1     | Lỗi                                         |
| `success`         | `surface`             | 6.47:1  | 4.5:1     | Thành công                                  |
| `line-control`    | `surface`             | 3.32:1  | 3:1       | Viền điều khiển                             |
| `pending-text`    | `pending-surface`     | 6.57:1  | 4.5:1     | Nhãn Chờ xác nhận                           |
| `success`         | `surface`             | 6.47:1  | 4.5:1     | Nhãn Đang mở đặt chỗ (sáng)                 |
| `pending-text`    | `surface`             | 7.20:1  | 4.5:1     | Nhãn Sắp mở bán (sáng)                      |
| `red-strong`      | `surface`             | 6.31:1  | 4.5:1     | Nhãn Hết vé (sáng)                          |
| `text-muted`      | `surface`             | 5.84:1  | 4.5:1     | Nhãn Đã diễn ra (sáng)                      |
| `text`            | `surface`             | 15.88:1 | 4.5:1     | Nhãn Không bán vé (sáng)                    |
| `dark-text`       | `dark-surface`        | 17.85:1 | 4.5:1     | Chữ chính trên nền tối                      |
| `dark-text-muted` | `dark-surface`        | 7.76:1  | 4.5:1     | Chữ phụ trên nền tối                        |
| `dark-accent`     | `dark-surface`        | 6.46:1  | 4.5:1     | Liên kết, nhãn Hết vé trên nền tối          |
| `dark-success`    | `dark-surface`        | 9.39:1  | 4.5:1     | Nhãn Đang mở đặt chỗ (tối)                  |
| `dark-warning`    | `dark-surface`        | 10.64:1 | 4.5:1     | Nhãn Sắp mở bán (tối)                       |
| `dark-focus`      | `dark-surface`        | 17.85:1 | 3:1       | Vòng focus trên nền tối                     |
| `brand-red`       | `dark-surface`        | 3.83:1  | 3:1       | Đường nhấn trên nền tối                     |
| `dark-text`       | `dark-surface-raised` | 15.88:1 | 4.5:1     | Chữ chính trên nền tối                      |
| `dark-text-muted` | `dark-surface-raised` | 6.90:1  | 4.5:1     | Chữ phụ trên nền tối                        |
| `dark-accent`     | `dark-surface-raised` | 5.75:1  | 4.5:1     | Liên kết, nhãn Hết vé trên nền tối          |
| `dark-success`    | `dark-surface-raised` | 8.35:1  | 4.5:1     | Nhãn Đang mở đặt chỗ (tối)                  |
| `dark-warning`    | `dark-surface-raised` | 9.46:1  | 4.5:1     | Nhãn Sắp mở bán (tối)                       |
| `dark-focus`      | `dark-surface-raised` | 15.88:1 | 3:1       | Vòng focus trên nền tối                     |
| `brand-red`       | `dark-surface-raised` | 3.41:1  | 3:1       | Đường nhấn trên nền tối                     |
| `surface`         | `red-strong`          | 6.31:1  | 4.5:1     | Nút chính trên nền tối (giữ nút redriverco) |

## 5. Thành phần mới

Xem tất cả trên một trang: [components.html](prototype/components.html) (M16).

| Thành phần         | File CSS                                                                                    | Ghi chú                                                                                                                                                                    |
| ------------------ | ------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Thẻ sự kiện        | `components/event-card.css`                                                                 | Sáng, tối, nổi bật, đã diễn ra (ảnh xám), thiếu ảnh (khung "Cần ảnh")                                                                                                      |
| Ô ngày             | `components/date-block.css`                                                                 | Ngày lớn, tháng nhỏ, đè góc ảnh; dạng khoảng ngày `20–22`                                                                                                                  |
| Nhãn trạng thái vé | `components/ticket-badge.css`                                                               | Sắp mở bán, Đang mở đặt chỗ, Hết vé, Đã diễn ra, Không bán vé; có chấm và chữ, không chỉ màu. Trên thẻ sự kiện chỉ hiện Sắp mở bán, Hết vé, Đã đóng đặt vé (từ 22/12/2026) |
| Đếm ngược          | `components/countdown.css`, `ts/countdown.ts`                                               | Ngày, giờ, phút; cập nhật mỗi phút; quá giờ thì ẩn                                                                                                                         |
| Thông tin nhanh    | `components/quick-facts.css`                                                                | Dòng không có giá trị tự ẩn                                                                                                                                                |
| Khối vé            | `components/ticket-block.css`                                                               | Bảng hạng vé, giá, còn/hết; cột phải dính khi cuộn ở desktop                                                                                                               |
| Form giữ chỗ       | `components/booking-form.css`, `ts/booking.ts`                                              | Nút −/+, tổng tạm tính, giới hạn 10 vé, mã đơn, tóm tắt đơn                                                                                                                |
| Tab và lọc sự kiện | `components/event-tabs.css`                                                                 | Tab Sắp diễn ra/Đã tổ chức, lọc loại, trạng thái rỗng                                                                                                                      |
| Trang              | `pages/home-entertainment.css`, `event.css`, `spaces.css`, `events-list.css`, `gallery.css` | Bố cục riêng từng trang                                                                                                                                                    |

## 6. Nội dung trong mẫu

- Chữ mẫu, sự kiện, giá vé, mã đơn là **dữ liệu thử bố cục**, có nhãn trên trang.
- Thông tin công ty chưa xác nhận hiện nhãn vàng "Chờ xác nhận (DL-xx)"; không bịa số liệu.
- Ghi chú cho người duyệt nằm trong khung vàng viền trái (`.review-note`); website thật không có.
- Ảnh là ảnh tạm từ website cũ, chờ quyền dùng (DL-23); xem [tai-san-thiet-ke.md](tai-san-thiet-ke.md).
