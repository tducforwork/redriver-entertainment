# Nguồn kế thừa của bộ mẫu Phase 1

Bộ mẫu `docs/phase-1/prototype` dùng lại giao diện đang chạy của website tập đoàn redriverco. Nguồn là
`C:\asp\redriver-website\src\RedRiver.Web\Frontend`, commit **d8fdd6e**. Không lấy từ bộ mẫu Phase 1 cũ của redriverco,
vì giao diện đang chạy đã thay đổi so với bộ mẫu đó.

Quy tắc:

- File chép **nguyên văn**, không sửa: 49 file (gồm `business.css` thêm ở Task 4 cho FAQ, số liệu), so lại bằng `cmp` với redriverco sau khi format, đều khớp. `site.css` và
  `main.ts` trùng tên file redriverco nhưng là bản riêng của bộ mẫu.
- Phần khác của Red River Entertainment viết ở file mới: `tokens-entertainment.css`, `components/dark.css`,
  `components/entertainment-brand.css`, thành phần sự kiện, đặt chỗ (`components/`) và trang riêng (`pages/home-entertainment`,
  `event`, `spaces`, `events-list`, `gallery`).
- Phase 4 chép bộ mã này vào `src/RedRiver.Entertainment.Web/Frontend` và giữ cùng cách ghi nguồn.

## Bảng nguồn

| Nguồn (redriverco `Frontend/`)                                                                                                                           | Đích (`docs/phase-1/prototype/src/`) | Cách chép       | Ghi chú                                                                                                             |
| -------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------ | --------------- | ------------------------------------------------------------------------------------------------------------------- |
| `css/tokens.css`, `fonts.css`, `base.css`, `layout.css`                                                                                                  | `css/`                               | Nguyên văn      | Giữ tiền tố `--rr-`. Token tối viết riêng ở `css/tokens-entertainment.css`.                                         |
| `css/components/` buttons, header, drawer, banner, media, breadcrumb, cards, cta, facts, footer, hero, gallery, hotline, social, motion (15 file `.css`) | `css/components/`                    | Nguyên văn      | Header, menu lớn, menu mobile, banner, footer giống tập đoàn.                                                       |
| `css/pages/news.css`, `contact.css`, `home.css`, `business.css`                                                                                          | `css/pages/`                         | Nguyên văn      | `home.css` dùng cho các mẫu tile, mosaic, news, cta-band của Trang chủ.                                             |
| `ts/` header, mega, drawer, lightbox, motion, copy, anchors, hash, map, video, home                                                                      | `ts/`                                | Nguyên văn      | `main.ts` của redriverco **không** chép: bản mẫu có `main.ts` riêng, chỉ khởi tạo các module đã chép.               |
| `ts/contact.ts`                                                                                                                                          | —                                    | Không chép      | Module này gửi form tới `/api/contact`. Bộ mẫu không gửi gì, trạng thái form chọn bằng `?state=`. Phase 7 chép lại. |
| `tsconfig.json`                                                                                                                                          | `tsconfig.json`                      | Nguyên văn      | `npm run check:ts:prototype`.                                                                                       |
| `fonts/` Cormorant Garamond (6 woff2), Plus Jakarta Sans (2 ttf), Saira Semi Condensed (1 ttf), 3 file giấy phép OFL                                     | `fonts/`                             | Nguyên văn      | Font tự lưu, không gọi Google Fonts. Giấy phép OFL đi cùng font khi build.                                          |
| `brand/redriver-logo-horizontal.png`, `redriver-logo-stacked.png`                                                                                        | `brand/`                             | Nguyên văn      | Logo tạm: logo Red River kèm chữ "Entertainment" dựng bằng CSS (`entertainment-brand.css`). Chờ DL-02.              |
| `scripts/preview-design.mjs` (gốc repo redriverco)                                                                                                       | `scripts/preview-design.mjs`         | Chép, có chỉnh  | Cổng 5182; bỏ nhánh `qa=without-home`; thêm kiểu MIME webp, svg, woff2.                                             |
| `src/RedRiver.Web/Views/Partials/Layout/` (header, footer, drawer), `Components/PageBanner.cshtml`                                                       | `partials/`, `pages/_khung.html`     | Dựng lại markup | Giữ tên lớp và cấu trúc HTML. Menu, chữ và liên kết đổi theo website sự kiện.                                       |
| `docs/phase-1/tokens/design-tokens.json` (redriverco)                                                                                                    | `docs/phase-1/tokens/`               | Chép, bổ sung   | Thêm nhóm `dark` và các cặp tương phản cho nhãn vé và nền tối.                                                      |

## Ảnh tạm

Ảnh trong `prototype/assets/img/` lấy từ dữ liệu website cũ (`C:\asp\redriver-entertainment-du-lieu-cu`, chỉ dẫn ở
`docs/phase-0/du-lieu-website-cu.md`). Chỉ dùng ảnh **mức A**: không gian, sân khấu, bàn tiệc, không nhận rõ mặt người, không đọc được tên người. Mọi
ảnh được thu nhỏ về cạnh dài 1600px, JPEG chất lượng 72, mỗi file dưới 300KB. Trên trang mẫu, ảnh có nhãn "Ảnh tạm, chờ
quyền dùng (DL-23)".

| File                      | Nguồn trong `tai-nguyen/`   | Kích thước |
| ------------------------- | --------------------------- | ---------- |
| `san-khau-den.jpg`        | `088-bg-event.jpg`          | 1600×1067  |
| `san-khau-bieu-dien.jpg`  | `097-banner.jpg`            | 1600×1067  |
| `san-khau-2.jpg`          | `083-home-2.jpg`            | 1600×1067  |
| `san-khau-3.jpg`          | `084-home-3.jpg`            | 1600×1067  |
| `hoi-truong-den-chum.jpg` | `082-home-1.jpg`            | 1600×1067  |
| `hoi-truong-tiec.jpg`     | `089-bg-reserve.jpg`        | 1600×1067  |
| `ban-tiec.jpg`            | `085-home-4.jpg`            | 1600×1067  |
| `ban-tiec-2.jpg`          | `090-bg-serve.jpg`          | 1600×1067  |
| `trang-tri-doc.jpg`       | `095-img-3.jpg`             | 1067×1600  |
| `hoi-truong-2.jpg`        | `104-lj9a53191-5263568.jpg` | 1500×1000  |

Phần chữ tên người trên màn LED của năm ảnh (`hoi-truong-den-chum`, `hoi-truong-tiec`, `hoi-truong-2`, `san-khau-2`, `san-khau-bieu-dien`) đã làm mờ và thay ngày 19/12/2026 (người dùng đồng ý).

Bản chỉnh màu `giai-tri-san-khau-16x9.jpg` của redriverco không dùng, vì ảnh đó thấy rõ mặt người biểu diễn.

## Phase 4: chép vào website

Ngày 19/12/2026, `prototype/src/{css,fonts,brand,ts}` được chép vào `src/RedRiver.Entertainment.Web/Frontend`, giữ nguyên
nội dung và nguồn ở bảng trên. Không chép `prototype.ts`, `booking.ts`, `components/booking-form.css` (Phase 8),
`contact-prefill.ts` (Phase 7), `components/prototype.css` (ghi chú duyệt). Sửa duy nhất: dòng import và chú thích đầu file
của `site.css`, `main.ts`. Từ đây bản trong `Frontend` là bản của website; bộ mẫu giữ nguyên làm hồ sơ duyệt.
