# Đặc tả Phase 1 — Thiết kế cấu trúc trải nghiệm và hình ảnh

**Ngày:** 18/12/2026 (Asia/Bangkok, UTC+07:00).  
**Nguồn phạm vi:** [Kế hoạch triển khai, Phase 1](../../../KE-HOACH-TRIEN-KHAI.md#phase-1) (P01-T01 → P01-T06) và [kế hoạch
website](../../../KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md) mục 1.3–1.4, 2, 3, 4.7 (phần giao diện), 5.2.  
**Đầu vào Phase 0:** [kiểm kê](../../phase-0/kiem-ke-website-cu.md), [ma trận trang](../../phase-0/ma-tran-trang.md),
[dữ liệu chờ](../../phase-0/chuyen-url-va-du-lieu-cho.md).  
**Kế hoạch thực hiện:** [2026-12-18-phase-1-thiet-ke.md](../plans/2026-12-18-phase-1-thiet-ke.md).

## 1. Mục tiêu

Kết thúc Phase 1, người làm Phase 3–8 có:

1. Hành trình truy cập của bốn nhóm người đọc, có tham số mang ngữ cảnh sang form Liên hệ và form giữ chỗ.
2. Wireframe mọi loại trang trong sitemap (trừ khu `/quan-ly-ve`).
3. Hệ thống thiết kế kế thừa redriverco **từ mã đang chạy**, cộng biến thể nền tối và các component riêng của website sự
   kiện, có bảng tương phản tính bằng script.
4. Bộ mẫu HTML bấm được, VI/EN, desktop/mobile: Trang chủ, Chi tiết sự kiện (đủ sáu trạng thái vé), Không gian, Liên hệ,
   form giữ chỗ, trang xác nhận đơn và các trang còn lại ở mức bố cục.
5. Đặc tả responsive, chuyển động, trạng thái; ảnh bằng chứng; hồ sơ góp ý và kết quả duyệt.

Phase 1 **không** dựng Umbraco, không viết Razor, controller hay CSDL, không viết nội dung chính thức. Mẫu là HTML tĩnh,
form không gửi dữ liệu.

## 2. Hiện trạng đã kiểm tra (18/12/2026)

- **Redriverco đã đi xa hơn bộ mẫu Phase 1 của chính nó.** Bộ mẫu `docs/phase-1/prototype` bên đó chốt 01/12/2026; sau đó
  mã chạy thật (`src/RedRiver.Web/Frontend`, commit `d8fdd6e`) đã đổi footer, trang Liên hệ, logo header, nút hotline cố
  định, bỏ “Tuyển dụng” khỏi dải phụ, chỉnh hero theo góp ý. Tiêu chí Phase 1 là “nhận ra ngay cùng hệ thống với
  redriverco”, nên nguồn kế thừa là **mã chạy thật**, không phải bộ mẫu cũ.
- Frontend redriverco: `css/site.css` nhập `tokens`, `fonts`, `base`, `layout`, 16 component, 8 trang; `ts/main.ts` khởi
  tạo 13 module (header, mega, drawer, lightbox, motion…); gộp bằng esbuild 0.28.2 (`scripts/build-assets.mjs`), kiểm
  TypeScript 7.0.2. Token `--rr-*` khớp `docs/phase-1/tokens/design-tokens.json` qua `check-design.mjs`.
- Markup header/footer/banner nằm ở `Views/Partials/Layout/*.cshtml` và `Views/Partials/Components/PageBanner.cshtml`;
  `https://redriverco.com/vi/` đang chạy (HTTP 200), dùng để đối chiếu header.
- Redriverco có sẵn công cụ duyệt mẫu: `scripts/preview-design.mjs` (máy chủ loopback), `check-design.mjs` (một H1, ID không
  trùng, link/asset tồn tại, không font ngoài, token JSON↔CSS), bộ xem `prototype/index.html` (chọn trang, chiều rộng,
  VI/EN), chuyển ngôn ngữ bằng `data-vi`/`data-en`.
- Dữ liệu Phase 0 còn chờ: tên thương hiệu (DL-01), logo riêng (DL-02), danh sách và thông số không gian (DL-10 →), quyền
  dùng ảnh (DL-23), đầu mối duyệt (DL-27). Không có sự kiện, giá vé hay đối tác thật. Có 15 ảnh mức A (sân khấu, hội
  trường, bàn tiệc), không có ảnh mức A cho Phòng VIP, Quầy bar, Thiết bị. Redriverco đã dùng phần lớn các ảnh này, có bản
  đã chỉnh màu `artifacts\image-final\giai-tri-san-khau-*.jpg`.

## 3. Hướng làm đã chọn

### 3.1. Các hướng đã cân nhắc

| Hướng                                                                           | Được                                                                 | Mất                                                                      |
| ------------------------------------------------------------------------------- | -------------------------------------------------------------------- | ------------------------------------------------------------------------ |
| **A. Bộ mẫu HTML, CSS/TS sao chép từ Frontend chạy thật của redriverco (chọn)** | Header, chữ, lưới giống bản thật; Phase 4 nhấc nguyên mã CSS/TS sang | Phải thêm esbuild, TypeScript vào công cụ; phải viết lại markup từ Razor |
| B. Sao chép bộ mẫu Phase 1 của redriverco rồi sửa                               | Nhanh, có sẵn 23 trang                                               | Lệch bản thật (footer, liên hệ, header đã đổi); Phase 4 phải làm lại     |
| C. Thiết kế trên công cụ đồ họa (Figma/Canva)                                   | Dễ góp ý trực quan                                                   | Không dùng lại được mã; khó giữ đúng token; khác quy trình redriverco    |

### 3.2. Cấu trúc thư mục

```text
docs/phase-1/
├── README.md                     Bộ duyệt: bảng màn hình, link mẫu, ảnh desktop/mobile, phần còn chờ
├── luong-truy-cap.md             P01-T01
├── wireframe.md                  P01-T02
├── design-system.md              P01-T03: kế thừa, biến thể tối, component mới, tương phản
├── tai-san-thiet-ke.md           Logo, font, ảnh: nguồn, giấy phép, SHA256, quyền dùng
├── dac-ta-responsive.md          P01-T06
├── lich-su-ban-duyet.md          P01-T06: góp ý và kết quả duyệt theo vòng
├── nguon-ke-thua.md              Bảng file redriverco → file ở đây, commit nguồn, phần đã sửa
├── tokens/design-tokens.json     Token kế thừa + token nền tối + cặp tương phản cần đạt
├── anh/                          Ảnh bằng chứng, JSON kết quả kiểm tra
└── prototype/
    ├── index.html                Bộ xem: chọn trang, trạng thái, chiều rộng, VI/EN
    ├── *.html                    Các màn hình (mục 3.5)
    ├── src/css/…, src/ts/…       Mã nguồn: bản sao Frontend redriverco + phần mới
    └── assets/                   Đầu ra build (site.css, site.js, prototype.js), brand, fonts, img
```

Mã nguồn để ở `docs/phase-1/prototype/src` (không ở `src/` của solution) vì Phase 2 có thể chạy song song và sở hữu
`src/`. Phase 4 chép `prototype/src/css`, `prototype/src/ts` sang `src/RedRiver.Entertainment.Web/Frontend`.

### 3.3. Kế thừa từ redriverco

- **Nguồn:** `C:\asp\redriver-website` commit `d8fdd6e`. Mọi file chép ghi vào `nguon-ke-thua.md`: đường dẫn nguồn,
  đường dẫn đích, “nguyên văn” hoặc “đã sửa” kèm lý do. Nhật ký ghi tóm tắt và commit nguồn (AGENTS.md).
- **Chép nguyên văn:** `tokens.css`, `fonts.css` (và file font kèm giấy phép OFL), `base.css`, `layout.css`, component
  `buttons`, `header`, `drawer`, `banner`, `media`, `breadcrumb`, `cards`, `cta`, `facts`, `footer`, `hero`, `gallery`,
  `hotline`, `social`, `motion`; trang `news.css`, `contact.css`; TS `header`, `mega`, `drawer`, `lightbox`, `motion`,
  `copy`, `anchors`, `hash`, `map`, `video`, `contact` (phần trạng thái form). Không chép trang riêng của tập đoàn
  (`business`, `partners`, `careers`, `about`, `showcase`) và Backoffice.
- **Không sửa file chép.** Khác biệt đặt trong file mới (`components/dark.css`, `components/event-card.css`…) hoặc ghi đè
  có chú thích. Nếu bắt buộc sửa file chép (ví dụ đổi tên lớp gây xung đột), ghi “đã sửa” và lý do trong
  `nguon-ke-thua.md`.
- **Markup:** viết lại HTML của header, mega menu, menu mobile, footer, breadcrumb, banner trang con theo đúng cấu trúc
  lớp và thuộc tính ARIA của các partial Razor tương ứng; chỉ đổi nội dung (menu, liên kết, logo).
- **Token:** giữ tiền tố `--rr-` và giá trị redriverco; token mới cũng dùng `--rr-` (để CSS kế thừa đọc được). Không tự
  đặt lại giá trị đã có.

### 3.4. Biến thể nền tối và component mới

**Nền tối** dùng cho: hero Trang chủ, khối sự kiện nổi bật, section “Sự kiện đã tổ chức”, banner Chi tiết sự kiện, Thư
viện ảnh (danh sách và album). Trang đọc nhiều chữ giữ nền sáng (kế hoạch website 1.3).

- Bật bằng lớp `.is-dark` trên section; mọi component dùng trong vùng tối đọc token qua biến ngữ cảnh (`--surface`,
  `--text`, `--text-muted`, `--accent`, `--line`, `--focus`) để không nhân đôi CSS.
- Token mới: `dark-surface` (than đậm, lấy từ `text` `#202320` hoặc sâu hơn), `dark-surface-raised`, `dark-text`,
  `dark-text-muted`, `dark-line`, `dark-accent` (đỏ sáng hơn cho chữ/nút trên nền tối), `dark-focus`. Giá trị chốt khi làm,
  ràng buộc bằng tương phản: chữ thường ≥ 4,5:1, chữ lớn và viền điều khiển, vòng focus ≥ 3:1, trên cả `dark-surface` và
  `dark-surface-raised`. `brand-red` `#E51A28` trên nền tối chỉ dùng làm đường nhấn nếu không đạt 4,5:1.
- `design-tokens.json` thêm danh sách `contrastPairs` (chữ, nền, ngưỡng, nơi dùng); `check-design` tính tỷ lệ theo công
  thức WCAG 2.x và báo lỗi khi dưới ngưỡng. Bảng tương phản trong `design-system.md` lấy từ đầu ra script, không tính tay.
- Header: trong suốt trên hero tối như trên ảnh của redriverco; khi cuộn chuyển nền trắng như cũ. Footer giữ như redriverco.

**Component mới** (theo kế hoạch website 2.5, 3.4, 3.5):

| Component             | Biến thể                                                                              | Trạng thái phải có                                                                                    |
| --------------------- | ------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------- |
| Thẻ sự kiện           | Lưới (nền sáng, nền tối), nổi bật lớn                                                 | Hover, focus, thiếu ảnh (ảnh thay thế), tên dài VI/EN, đã diễn ra                                     |
| Khối ngày             | Ngày–tháng nổi bật; sự kiện nhiều ngày                                                | VI (`20 TH12`) và EN (`20 DEC`)                                                                       |
| Nhãn trạng thái vé    | Sắp mở bán, Đang mở đặt chỗ, Hết vé, Đã diễn ra, Không bán vé                         | Luôn có chữ, không chỉ màu; đạt tương phản trên nền sáng và tối                                       |
| Đồng hồ đếm ngược     | Trong hero/banner                                                                     | Chỉ hiện khi bắt đầu ở tương lai; tự ẩn khi đã bắt đầu; không JS thì chỉ hiện ngày giờ                |
| Khối thông tin nhanh  | Mở cửa, bắt đầu, địa điểm (liên kết trang không gian), độ tuổi                        | Dòng thiếu giá trị bị ẩn                                                                              |
| Khối vé               | Sáu trạng thái kế hoạch website 3.5                                                   | Như bảng 3.5; “Đặt vé ở nơi khác” mở tab mới, có chỉ báo                                              |
| Form giữ chỗ          | Chọn hạng và số lượng (nút −/+ và ô số), thông tin khách, đồng ý chính sách, tạm tính | Rỗng, lỗi trường, tóm tắt lỗi, vượt tối đa vé/đơn, hạng vừa hết, đang gửi, lỗi lưu, giới hạn tần suất |
| Trang xác nhận đơn    | Mã đơn, chi tiết, tổng tiền, hướng dẫn thanh toán                                     | Thành công; liên kết sai/hết hạn (không lộ dữ liệu đơn)                                               |
| Tab và bộ lọc sự kiện | Sắp diễn ra / Đã tổ chức; lọc loại khi có ≥ 2 loại                                    | Đang chọn, rỗng, phân trang 9 thẻ, trạng thái trong URL                                               |

### 3.5. Màn hình của bộ mẫu

Mỗi màn hình có VI/EN (chuyển bằng `data-vi`/`data-en` như redriverco) và trạng thái chọn được bằng tham số `?state=` từ
bộ xem.

| Mã  | File                       | Màn hình                                           | Mức                | Trạng thái chọn được                                                                  |
| --- | -------------------------- | -------------------------------------------------- | ------------------ | ------------------------------------------------------------------------------------- |
| M01 | `trang-chu.html`           | Trang chủ, tám section                             | Hoàn chỉnh — duyệt | Có sự kiện nổi bật; không có sự kiện sắp tới (ẩn section 2, hero dẫn tới danh sách)   |
| M02 | `su-kien-chi-tiet.html`    | Chi tiết sự kiện                                   | Hoàn chỉnh — duyệt | Sáu trạng thái vé; có/không đếm ngược; đã diễn ra có album                            |
| M03 | `dat-cho.html`             | Form giữ chỗ (trong trang sự kiện, mở từ khối vé)  | Hoàn chỉnh — duyệt | Các trạng thái form ở mục 3.4                                                         |
| M04 | `xac-nhan-don.html`        | Trang xác nhận đơn                                 | Hoàn chỉnh         | Thành công; liên kết không hợp lệ                                                     |
| M05 | `khong-gian.html`          | Tổng quan Không gian & Dịch vụ                     | Hoàn chỉnh         | —                                                                                     |
| M06 | `khong-gian-chi-tiet.html` | Trang không gian (mẫu Hội trường lớn)              | Hoàn chỉnh         | Thiếu thông số (ẩn bảng), không có sự kiện đã tổ chức, không FAQ                      |
| M07 | `lien-he.html`             | Liên hệ, trường “Nhu cầu”                          | Hoàn chỉnh         | Mặc định; điền sẵn từ không gian; điền sẵn từ sự kiện; trạng thái form như redriverco |
| M08 | `su-kien.html`             | Danh sách sự kiện                                  | Bố cục             | Sắp diễn ra; Đã tổ chức; rỗng                                                         |
| M09 | `gioi-thieu.html`          | Giới thiệu                                         | Bố cục             | Thiếu số liệu (ẩn), thiếu đối tác (ẩn)                                                |
| M10 | `tin-tuc.html`             | Danh sách tin                                      | Bố cục             | Lọc, tìm không thấy                                                                   |
| M11 | `bai-viet.html`            | Bài viết                                           | Bố cục             | Có/không mục lục                                                                      |
| M12 | `thu-vien.html`            | Danh sách album (nền tối)                          | Bố cục             | Rỗng                                                                                  |
| M13 | `album.html`               | Album, lightbox                                    | Bố cục             | Album rỗng                                                                            |
| M14 | `chinh-sach.html`          | Trang chính sách (một mẫu cho Bảo mật, Điều khoản) | Bố cục             | —                                                                                     |
| M15 | `trang-thai.html`          | 404, loading, rỗng, lỗi                            | Bố cục             | —                                                                                     |
| M16 | `components.html`          | Thư viện component                                 | Hoàn chỉnh         | Mọi component mục 3.4 trên nền sáng và tối                                            |

“Hoàn chỉnh” là đủ nội dung nháp, trạng thái và tương tác; “Bố cục” là đúng section, lưới, component, chữ nháp ngắn, đủ
trạng thái rỗng chính. Sáu màn hình đầu là điểm duyệt bắt buộc của kế hoạch website 5.2 (nền tối, Trang chủ, Chi tiết sự
kiện) cộng phạm vi P01-T05.

### 3.6. Nội dung, logo và ảnh trong mẫu

- **Không bịa.** Sự kiện, hạng vé, giá, nghệ sĩ trong mẫu là dữ liệu thử có nhãn **Dữ liệu thử bố cục** (tên kiểu “Đêm
  nhạc mẫu”, giá tròn số); không dùng giá Tier cũ, tên nghệ sĩ hay logo đối tác thật. Sức chứa, địa chỉ, hotline chưa xác
  nhận hiển thị bằng nhãn **Chờ xác nhận** (token `pending-*` của redriverco), không ghi số.
- **Tên thương hiệu:** dùng “Red River Entertainment” làm tên làm việc (kế hoạch website), gắn chú thích chờ DL-01 trong
  README.
- **Logo:** chưa có logo riêng (DL-02). Mặc định: logo ngang/dọc của redriverco (chép từ `Frontend/brand`, giữ nguyên byte)
  kèm chữ “Entertainment” dựng bằng CSS, font Saira Semi Condensed, đặt cạnh logo; ghi rõ là phương án tạm theo kế hoạch
  website 1.4, chờ quy định thương hiệu. Không vẽ lại hoặc lọc màu logo.
- **Ảnh:** xem câu hỏi mở 2. Mọi khung ảnh ghi tỷ lệ và điểm lấy nét; khung chưa có ảnh dùng nền `surface-sunken` (sáng)
  hoặc `dark-surface-raised` (tối) kèm mô tả ảnh cần chụp — đây là danh sách chụp ảnh cho DL-23.
- **Tiếng Anh:** bản nháp để thử độ dài, theo bảng thuật ngữ Phase 0 mục 3.4; ghi rõ chưa hiệu đính. Mỗi màn hình thử một
  chuỗi EN dài nhất có thể (tên sự kiện, nhãn trạng thái “Booking open”, tên không gian) để kiểm tra vỡ bố cục.

### 3.7. Hành trình và tham số ngữ cảnh (P01-T01)

Năm luồng theo kế hoạch: Trang chủ → sự kiện → đặt chỗ → xác nhận; Không gian → liên hệ đặt không gian; Tin tức; Thư
viện ảnh; Liên hệ. Mỗi luồng ghi: điểm vào (gồm vào thẳng từ tìm kiếm, từ URL cũ đã chuyển hướng), các bước, nút, nhánh
thiếu dữ liệu, điểm kết thúc. Sơ đồ bằng Mermaid như redriverco.

Tham số sang trang Liên hệ (đề xuất, chốt ở Phase 7): `need` (mã nhu cầu trong danh sách cho phép: `hall`, `vip`,
`full-service`, `artist`, `ticket-support`, `general`) và `topic` (khóa nội dung của không gian hoặc sự kiện). Giá trị lạ bị
bỏ qua. Form giữ chỗ không dùng tham số: nằm trong trang sự kiện, mở bằng nút “Đặt vé” (anchor `#dat-ve`).

### 3.8. Công cụ

- `scripts/build-prototype.mjs`: esbuild gộp `prototype/src/css/site.css` → `assets/site.css`, `src/ts/main.ts` →
  `assets/site.js` (IIFE, es2022), chép font và giấy phép OFL; tái lập được (chạy hai lần cho cùng SHA256).
- `scripts/preview-design.mjs`: chép từ redriverco, đổi gốc và cổng sang `5182` (tránh trùng `5082` của redriverco); chỉ
  bind `127.0.0.1`.
- `scripts/check-design.mjs`: chép phần kiểm của redriverco (một H1, ID không trùng, link/asset tồn tại, không font/CDN
  ngoài, token JSON↔CSS) và thêm: tương phản `contrastPairs` đạt ngưỡng; mỗi phần tử `data-vi` có `data-en` không rỗng;
  mọi màn hình mục 3.5 có mặt và có trong `index.html`; không có chuỗi giá Tier cũ (`100.000`, `80.000`, `60.000` kèm
  “Tier”) hay tên đối tác cũ. Viết theo TDD, test ở `scripts/check-design.test.mjs`.
- `package.json`: thêm devDependencies `esbuild` 0.28.2, `typescript` 7.0.2 (cùng bản redriverco) và lệnh `build:prototype`,
  `preview:design`, `check:design`, `test:design`, `check:ts:prototype`.
- Kiểm tra trên trình duyệt (trình duyệt tích hợp của ứng dụng, qua máy chủ preview): tràn ngang ở 360, 390, 768, 1024,
  1440, 1920px; hành trình bàn phím header, mega menu, menu mobile, khối vé, form giữ chỗ, lightbox; ảnh toàn trang 1440 và
  390 cho mọi màn hình (VI) và màn hình duyệt (EN); ảnh đối chiếu header với `https://redriverco.com/vi/` cùng chiều rộng.
  Kết quả lưu `anh/kiem-tra-*.json`.

## 4. Tiêu chí hoàn thành task

| Task    | Hoàn thành khi                                                                                                                                                                 |
| ------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| P01-T01 | `luong-truy-cap.md` có năm luồng, sơ đồ, nhánh thiếu dữ liệu, bảng tham số; mọi nút trong luồng trỏ tới màn hình có trong bộ mẫu                                               |
| P01-T02 | `wireframe.md` có khung dùng chung và wireframe desktop/mobile cho mọi màn hình M01–M15 (thứ tự section khớp kế hoạch website mục 3)                                           |
| P01-T03 | Bản sao Frontend ghi đủ trong `nguon-ke-thua.md`; token tối và component mới có trong `design-system.md`, `components.html`; `check-design` đạt tương phản                     |
| P01-T04 | M01, M02 hoàn chỉnh desktop/mobile, VI/EN, đủ trạng thái mục 3.5; có ảnh bằng chứng; người dùng duyệt trong chat                                                               |
| P01-T05 | M03, M04, M06, M07 hoàn chỉnh với trạng thái lỗi/thành công; có ảnh bằng chứng; người dùng duyệt trong chat                                                                    |
| P01-T06 | `dac-ta-responsive.md` đủ crop, điểm lấy nét, focus, hover, loading/rỗng/lỗi, chuyển động; kiểm tra trình duyệt mục 3.8 đạt; `lich-su-ban-duyet.md` ghi góp ý và kết quả duyệt |

Trước khi có lời duyệt, P01-T04, T05, T06 ghi **Hoàn thành kỹ thuật — chờ duyệt** trong phần Kết quả, trạng thái task
**Đang làm**. Phase 1 chuyển **Hoàn thành kỹ thuật — chờ nội dung/duyệt** khi mọi đầu ra xong và kiểm tra đạt; chuyển
**Hoàn thành** khi người dùng duyệt thiết kế (sáu màn hình duyệt và biến thể tối). Nội dung chính thức (logo, ảnh, số liệu)
vẫn là tồn đọng của Phase 0 và Phase 9, không chặn trạng thái Hoàn thành của Phase 1.

Đối chiếu tiêu chí kế hoạch:

- Header, footer, chữ, lưới nhận ra ngay cùng hệ thống redriverco → ảnh đối chiếu header, CSS chép nguyên văn.
- Nền tối đạt WCAG AA → `check-design` tính tương phản; ghi rõ chữ trên ảnh phải đo lại với ảnh thật.
- Có mobile, trạng thái thiếu dữ liệu/lỗi; EN dài không vỡ → bộ mẫu, JSON tràn ngang VI/EN; ghi nội dung còn chờ duyệt ở
  README mục “Còn chờ”.

## 5. Ngoài phạm vi

- Khu `/quan-ly-ve` (Phase 8; giao diện đơn giản dùng CSS nền, thiết kế khi làm P08-T06).
- Email xác nhận đơn và email tư vấn (Phase 7, 8).
- Razor, Umbraco, build thật của website (Phase 2, 4); Phase 4 chép CSS/TS từ bộ mẫu.
- Viết nội dung chính thức, dịch hiệu đính, chụp hoặc chỉnh ảnh, làm logo.
- Sửa dự án redriverco.
- Chứng nhận WCAG toàn trang, Safari/Firefox, thiết bị thật (Phase 10).

## 6. Câu hỏi mở cho người dùng

1. **Ai duyệt thiết kế?** Mặc định: người dùng duyệt trong chat thay đầu mối thiết kế (DL-27 chưa có tên); ghi vào
   `lich-su-ban-duyet.md`.
2. **Ảnh trong mẫu.** Đề xuất: dùng ảnh mức A của website cũ (bản đã chỉnh màu bên redriverco khi có) cho banner, hero,
   thư viện, gắn nhãn “Ảnh tạm, chờ quyền dùng (DL-23)”, chép vào `prototype/assets/img` bản nén ≤ 300 KB. Nền tối cần ảnh
   sân khấu thật để đánh giá. Nếu không muốn đưa ảnh vào Git: chỉ dùng khung ảnh có mô tả.
3. **Logo tạm** logo Red River + chữ “Entertainment” như mục 3.6 có được không, hay chờ logo riêng?
4. **Thêm esbuild và TypeScript** vào `package.json` ngay Phase 1 (mục 3.8) có được không? Phương án khác là chỉ dùng CSS
   `@import` và JS thuần, nhưng Phase 4 khi đó phải chuyển JS sang TS.
