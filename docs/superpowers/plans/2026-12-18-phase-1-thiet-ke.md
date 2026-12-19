# Phase 1 — Thiết kế cấu trúc trải nghiệm và hình ảnh: kế hoạch thực hiện

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans
> to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Có hồ sơ thiết kế `docs/phase-1/` và bộ mẫu HTML VI/EN dựng trên CSS/TS chép từ Frontend chạy thật của
redriverco (cộng biến thể nền tối, component sự kiện, vé), có script kiểm tra và ảnh bằng chứng, đủ để Phase 1 sang “Hoàn
thành kỹ thuật — chờ nội dung/duyệt”.

**Architecture:** Mã nguồn giao diện ở `docs/phase-1/prototype/src/{css,ts}` (bản sao redriverco + file mới), esbuild gộp
vào `prototype/assets/site.css|js`. Mỗi màn hình là một file HTML tĩnh dùng markup theo partial Razor redriverco;
`prototype.js` lo chuyển VI/EN và `?state=`. `scripts/check-design.mjs` (Node, `node:test`) kiểm hợp đồng bộ mẫu và tương
phản token; trình duyệt tích hợp chụp ảnh và đo tràn ngang qua máy chủ loopback.

**Tech Stack:** Node 24, esbuild 0.28.2, TypeScript 7.0.2, HTML/CSS, Prettier 3.6.2; trình duyệt tích hợp của ứng dụng.

**Spec:** [docs/superpowers/specs/2026-12-18-phase-1-thiet-ke-design.md](../specs/2026-12-18-phase-1-thiet-ke-design.md)

## Global Constraints

- Nguồn kế thừa: `C:\asp\redriver-website` commit `d8fdd6e`, thư mục `src/RedRiver.Web/Frontend` và
  `src/RedRiver.Web/Views/Partials`. Không sửa dự án redriverco. Mỗi file chép có một dòng trong
  `docs/phase-1/nguon-ke-thua.md` (`Nguồn | Đích | Cách chép | Ghi chú`, Cách chép ∈ {Nguyên văn, Đã sửa}).
- File chép “Nguyên văn” phải trùng byte với nguồn (sau Prettier nếu nguồn chưa format); khác biệt đặt trong file mới.
- Token giữ tiền tố `--rr-`; không đổi giá trị token redriverco. Token tối: `--rr-dark-surface`, `--rr-dark-surface-raised`,
  `--rr-dark-text`, `--rr-dark-text-muted`, `--rr-dark-line`, `--rr-dark-accent`, `--rr-dark-focus`.
- Ngưỡng tương phản: chữ thường 4,5:1; chữ lớn, viền điều khiển, vòng focus, đường nhấn mang thông tin 3:1.
- 16 màn hình M01–M16, tên file đúng spec mục 3.5. Mọi chuỗi giao diện có `data-vi` và `data-en`.
- Nhãn nội dung giả: “Dữ liệu thử bố cục” / “Sample layout data”; dữ liệu chưa xác nhận: “Chờ xác nhận” / “Awaiting
  confirmation”. Không dùng giá Tier cũ, tên nghệ sĩ, logo đối tác, sức chứa, hotline, địa chỉ cụ thể.
- Chuỗi EN theo bảng thuật ngữ Phase 0 (`docs/phase-0/kiem-ke-website-cu.md` mục 3.4). Năm nhãn vé: Sắp mở bán → On
  sale soon; Đang mở đặt chỗ → Booking open; Hết vé → Sold out; Đã diễn ra → Event ended; Không bán vé → Free entry / No
  ticketing (chọn theo ngữ cảnh). Nút: Đặt vé → Book tickets; Mua vé → Buy tickets (mở tab mới); Mã đơn → Booking
  reference; Liên hệ tư vấn → Enquire now. Tab: Sắp diễn ra → Upcoming; Đã tổ chức → Past events.
- Form giữ chỗ: tối đa 10 vé/đơn; ghi chú tối đa 1.000 ký tự; trường bắt buộc Họ tên, Điện thoại, Email, Đồng ý.
- Máy chủ preview: `127.0.0.1:5182`. Không tải font, script hay ảnh từ CDN.
- Ảnh và logo theo câu trả lời của người dùng cho câu hỏi mở spec mục 6; trước khi có câu trả lời dùng khung ảnh có mô tả.
- Giờ nhật ký: `[System.TimeZoneInfo]::ConvertTimeBySystemTimeZoneId([DateTime]::UtcNow,'SE Asia Standard Time')`.
- Mọi file tạo/sửa: `npx prettier --write <file>`; cuối mỗi task `npx prettier --check .` đạt. Đầu ra build
  `prototype/assets/site.*` thêm vào `.prettierignore`.
- Sau mỗi lần sửa nhật ký: `node scripts/check-tracking.mjs` đạt. Commit trên nhánh `phase-1`, thông điệp kết thúc bằng
  `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.

## Review Focus

1. **Chữ đỏ trên nền tối không đủ tương phản** (`#E51A28` trên than ≈ 4:1) dùng cho nhãn/nút → `contrastPairs` có cặp
   `dark-accent`/`dark-surface` ngưỡng 4,5 và test `checkContrast` báo lỗi với `#E51A28` trên `#202320`. Task 1.
2. **Chuỗi EN dài làm vỡ thẻ sự kiện, nhãn vé, nút** ở 360px → mỗi màn hình duyệt có chuỗi EN dài nhất; đo tràn ngang VI và
   EN ở 360px. Task 8.
3. **Đồng hồ đếm ngược hiện khi sự kiện đã bắt đầu** hoặc về 0 như website cũ → `countdownParts(start, now)` trả `null`
   khi `now >= start`; test với thời điểm Asia/Bangkok. Task 3.
4. **Tạm tính sai hoặc vượt tối đa** khi bấm +/− hoặc gõ số → `bookingTotal(lines, max)` có test vượt 10, số âm, ô rỗng.
   Task 5.
5. **Thiếu bản dịch** (`data-vi` không có `data-en` hoặc `data-en` rỗng) → `checkTranslations` lỗi. Task 1.

---

### Task 1: Công cụ: build, preview, check-design

**Files:**

- Create: `scripts/check-design.mjs`, `scripts/check-design.test.mjs`, `scripts/build-prototype.mjs`,
  `scripts/preview-design.mjs` (chép redriverco, đổi gốc và cổng)
- Create: `docs/phase-1/tokens/design-tokens.json` (chép redriverco `docs/phase-1/tokens/design-tokens.json`, thêm token tối
  và `contrastPairs`)
- Modify: `package.json`, `.prettierignore`

**Interfaces:**

- Produces (named export `scripts/check-design.mjs`; hàm `check*` trả `string[]` lỗi):
  - `contrastRatio(fg: string, bg: string): number` — công thức độ chói tương đối WCAG 2.x, `#RRGGBB`, làm tròn 2 số.
  - `checkContrast(tokens: object): string[]` — duyệt `tokens.contrastPairs: {fg, bg, min, use}[]` (`fg`/`bg` là tên
    token, ví dụ `dark-text`).
  - `checkPage(file: string, html: string, root: string): string[]` — một H1, ID không trùng, href/src cục bộ tồn tại,
    anchor tồn tại, không `fonts.googleapis.com`/CDN.
  - `checkTranslations(html: string): string[]` — phần tử có `data-vi` thì có `data-en` không rỗng và ngược lại.
  - `checkTokensCss(tokens: object, css: string): string[]` — mọi node có `css` bắt đầu `--rr-` khớp khai báo đầu tiên.
  - `checkForbidden(html: string): string[]` — cấm `Tier 1`…`Tier 3C` kèm giá, tên trong `FORBIDDEN_NAMES` (lấy 23 tên đối
    tác ở kiểm kê Phase 0 mục 1 ý 3 có trong `noi-dung` đã lưu; ít nhất InterContinental, JW Marriott, Lotte, Sheraton,
    Korean Air, JICA, Oracle, Prudential).
  - `SCREENS: string[]` — 16 tên file M01–M16; CLI báo thiếu file hoặc thiếu trong `index.html`.
  - CLI `node scripts/check-design.mjs`: in `ĐẠT n HTML, m tham chiếu, k token, p cặp tương phản` hoặc lỗi, thoát 1.
- Produces: `node scripts/build-prototype.mjs` (gộp `prototype/src/css/site.css`, `prototype/src/ts/main.ts`,
  `prototype/src/ts/prototype.ts` → `prototype/assets/`; chép `src/fonts/*` kèm OFL, `src/brand/*`).
- Produces: lệnh npm `build:prototype`, `preview:design`, `check:design`, `test:design`
  (`node --test scripts/check-design.test.mjs scripts/prototype-logic.test.mjs`; file sau tạo ở Task 3),
  `check:ts:prototype` (`tsc -p docs/phase-1/prototype/src/tsconfig.json`).

- [ ] **Step 1: Viết test thất bại** `scripts/check-design.test.mjs`:

```js
test("contrastRatio khớp số redriverco", () => {
  assert.equal(contrastRatio("#202320", "#FFFFFF"), 15.88);
  assert.equal(contrastRatio("#BE1622", "#FFFFFF"), 6.31);
});
test("checkContrast: brand-red trên than dưới 4,5 → lỗi nêu cặp", () => {
  const t = {
    color: { a: { value: "#E51A28" }, b: { value: "#202320" } },
    contrastPairs: [{ fg: "a", bg: "b", min: 4.5, use: "x" }],
  };
  assert.ok(checkContrast(t)[0].includes("a/b"));
});
test("checkContrast: token không tồn tại → lỗi");
test("checkTranslations: data-vi thiếu data-en → lỗi; data-en rỗng → lỗi; đủ → []");
test("checkPage: hai H1 → lỗi; ID trùng → lỗi; src tới file không có → lỗi; anchor #dat-ve không có → lỗi");
test("checkPage: link fonts.googleapis.com → lỗi");
test("checkTokensCss: giá trị lệch → lỗi nêu token");
test("checkForbidden: 'Tier 1 100.000' → lỗi; 'Sheraton' → lỗi; '450.000đ' đơn lẻ → []");
```

- [ ] **Step 2:** `node --test scripts/check-design.test.mjs` → FAIL (module chưa có).
- [ ] **Step 3: Viết `scripts/check-design.mjs`** theo Interfaces; phần duyệt file/token lấy từ redriverco
      `scripts/check-design.mjs`. Gốc bộ mẫu `docs/phase-1/prototype`, token `docs/phase-1/tokens/design-tokens.json`.
- [ ] **Step 4:** chạy lại Step 2 → PASS 8 test.
- [ ] **Step 5: Thêm công cụ**: `npm install -D esbuild@0.28.2 typescript@7.0.2`; viết `build-prototype.mjs` theo mẫu
      `buildAssets` redriverco (bundle, `target: ["es2022"]`, CSS `loader` `.ttf`/`.woff2` → `file`, `assetNames:
"fonts/[name]"`, JS `format: "iife"`); chép `preview-design.mjs`, đổi gốc và cổng `5182`; thêm lệnh npm;
      `.prettierignore` thêm `docs/phase-1/prototype/assets/site.*`, `docs/phase-1/prototype/assets/prototype.js`.
- [ ] **Step 6: Token**: chép `design-tokens.json`, thêm nhóm `dark` (7 token, giá trị khởi đầu `dark-surface` `#161816`,
      `dark-surface-raised` `#202320`, `dark-text` `#FFFFFF`, `dark-text-muted` chọn sao cho ≥ 4,5 trên cả hai nền,
      `dark-accent` đỏ sáng ≥ 4,5, `dark-line` trang trí, `dark-focus` ≥ 3) và `contrastPairs` gồm toàn bộ bảng 2.3 của
      redriverco cộng các cặp tối: `dark-text`, `dark-text-muted`, `dark-accent` trên hai nền tối (4,5); `dark-focus`,
      `brand-red` (đường nhấn) trên hai nền tối (3); năm nhãn vé trên nền sáng và tối (4,5). Chỉnh giá trị đến khi
      `checkContrast` = `[]`.
- [ ] **Step 7:** `node scripts/check-design.mjs` → thoát 1, liệt kê thiếu 16 màn hình và `tokens.css` (đúng, chưa dựng).
- [ ] **Step 8:** format; `npx prettier --check .`; commit `scripts/ package.json package-lock.json .prettierignore
docs/phase-1/tokens/` — “Phase 1: cong cu build, xem va kiem tra ban mau”.

---

### Task 2: P01-T03 (phần kế thừa) — Chép Frontend redriverco và khung trang

**Files:**

- Create: `docs/phase-1/prototype/src/css/**`, `src/ts/**`, `src/fonts/**`, `src/brand/**`, `src/tsconfig.json` (bản sao
  theo spec 3.3)
- Create: `docs/phase-1/prototype/src/css/site.css` (điểm vào riêng: nhập file chép + `components/dark.css`,
  `components/entertainment-brand.css`), `src/ts/main.ts` (chỉ khởi tạo module đã chép), `src/ts/prototype.ts`
- Create: `docs/phase-1/nguon-ke-thua.md`, `docs/phase-1/prototype/_khung.html` (khung mẫu, không phải màn hình)

**Interfaces:**

- Consumes: Task 1 build, check.
- Produces: markup khung (header dải phụ + menu + mega “Không gian & Dịch vụ”, menu mobile, banner trang con, breadcrumb,
  footer bốn nhóm) trong `_khung.html`, mọi màn hình sau sao chép khung này.
- Produces: `prototype.ts` xuất `applyLanguage(lang: "vi" | "en"): void` (đổi `textContent`/`aria-label`/`placeholder` theo
  `data-vi`/`data-en`, `data-vi-aria`…; cập nhật `?lang=`, phát sự kiện `rr:language`), `currentState(): string` (đọc
  `?state=`, mặc định `"default"`), gắn `data-state` lên `<html>` để CSS mẫu ẩn/hiện biến thể.
- Produces: lớp `.is-dark` và biến ngữ cảnh `--surface`, `--text`, `--text-muted`, `--accent`, `--line`, `--focus` trong
  `components/dark.css`.

- [ ] **Step 1: Chép file** theo danh sách spec 3.3 từ `src/RedRiver.Web/Frontend` (css, ts, fonts kèm OFL, brand) sang
      `prototype/src`; ghi `nguon-ke-thua.md` mỗi file một dòng, kèm commit `d8fdd6e`.
- [ ] **Step 2: Kiểm bản sao nguyên văn**: so SHA256 nguồn/đích cho mọi dòng “Nguyên văn”. Expected: trùng hết.
- [ ] **Step 3: Viết `site.css`, `main.ts`** (bỏ import module không chép), `tsconfig.json` theo redriverco.
- [ ] **Step 4:** `npm run check:ts:prototype` và `npm run build:prototype` → đạt, có `assets/site.css`, `assets/site.js`.
- [ ] **Step 5: Viết `_khung.html`** từ `Views/Partials/Layout/Header.cshtml`, `MegaMenu.cshtml`, `MobileMenu.cshtml`,
      `LanguageSwitch.cshtml`, `Breadcrumb.cshtml`, `Footer.cshtml`, `Components/PageBanner.cshtml`: giữ lớp, ARIA, thứ tự;
      menu Giới thiệu · Không gian & Dịch vụ · Sự kiện · Tin tức · Thư viện ảnh + nút Liên hệ; dải phụ: hotline (nhãn Chờ
      xác nhận), liên kết “Red River Corporation” tới `https://redriverco.com/vi/` (EN `/en/`), VI/EN; mega menu bốn trang
      không gian đề xuất; footer bốn nhóm kế hoạch website 2.4; logo theo spec 3.6.
- [ ] **Step 6: Viết `dark.css`, `entertainment-brand.css`** (chữ “Entertainment” cạnh logo) theo spec 3.4, 3.6.
- [ ] **Step 7: Kiểm trên trình duyệt**: `npm run preview:design` (chạy nền), mở `_khung.html` 1440 và 390: menu mobile
      mở/Escape trả focus; mega menu mở bằng Enter, Escape đóng; VI/EN đổi chữ. Chụp header 1440 của khung và của
      `https://redriverco.com/vi/` cùng chiều rộng vào `docs/phase-1/anh/doi-chieu-header-1440.png`,
      `…-redriverco-1440.png` (và 390).
- [ ] **Step 8:** format, commit — “P01-T03: chep giao dien redriverco, khung trang va nen toi”.

---

### Task 3: P01-T03 (phần mới) — Component sự kiện và thư viện component

**Files:**

- Create: `prototype/src/css/components/{event-card,date-block,ticket-badge,countdown,quick-facts,ticket-block,
booking-form,event-tabs}.css`, `prototype/src/ts/countdown.ts`, `scripts/prototype-logic.test.mjs`,
  `prototype/components.html` (M16)
- Test logic TS: `scripts/prototype-logic.test.mjs` dùng `esbuild.build({ entryPoints, bundle: true, format: "esm",
write: false })` gộp `countdown.ts` (và `booking.ts` ở Task 5), ghi vào thư mục tạm của `os.tmpdir()`, `import()` rồi
  kiểm. Lệnh npm `test:design` chạy cả `check-design.test.mjs` và `prototype-logic.test.mjs`.
- Modify: `prototype/src/css/site.css`, `src/ts/main.ts`

**Interfaces:**

- Produces: `countdownParts(startIso: string, now: Date): { days: number, hours: number, minutes: number } | null` trong
  `countdown.ts`; `startIso` có offset `+07:00`; `null` khi `now >= start`. `initCountdowns()` tìm
  `[data-countdown-start]`, ẩn phần tử khi `null`, cập nhật mỗi 60 giây.
- Produces: lớp `.event-card`, `.date-block`, `.ticket-badge--{soon|open|soldout|past|free}`, `.countdown`,
  `.quick-facts`, `.ticket-block[data-ticket-state="none|soon|open|soldout|external|past"]`, `.booking-form`,
  `.event-tabs` — Task 4–7 dùng.

- [ ] **Step 1: Test thất bại** cho `countdownParts` trong `scripts/prototype-logic.test.mjs`:

```js
test("còn 1 ngày 2 giờ 3 phút", () => {
  assert.deepEqual(countdownParts("2026-12-20T20:00:00+07:00", new Date("2026-12-19T10:57:00Z")), {
    days: 1,
    hours: 2,
    minutes: 3,
  });
});
test("đúng giờ bắt đầu → null", () =>
  assert.equal(countdownParts("2026-12-20T20:00:00+07:00", new Date("2026-12-20T13:00:00Z")), null));
test("đã qua → null");
```

- [ ] **Step 2:** chạy test → FAIL. **Step 3:** viết `countdown.ts`. **Step 4:** chạy test → PASS.
- [ ] **Step 5: Viết CSS component** theo bảng spec 3.4; mỗi component đọc biến ngữ cảnh để chạy được trong `.is-dark`.
- [ ] **Step 6: Viết `components.html`**: mỗi component, mỗi biến thể và trạng thái trên nền sáng và tối, VI/EN (bộ xem
      `index.html` tạo ở Task 4 liệt kê sẵn cả 16 màn hình).
- [ ] **Step 7:** build, `npm run check:design` (chỉ lỗi thiếu màn hình chưa làm), xem `components.html` 1440/390 qua
      preview, Tab qua mọi phần tử tương tác: vòng focus thấy được trên hai nền.
- [ ] **Step 8:** format, commit — “P01-T03: component su kien, ve, dem nguoc”.

---

### Task 4: P01-T04 — Trang chủ và Chi tiết sự kiện

**Files:**

- Create: `prototype/trang-chu.html` (M01), `prototype/su-kien-chi-tiet.html` (M02), `prototype/src/css/pages/home.css`
  (riêng website sự kiện; không đè `home.css` redriverco — đặt tên `pages/home-entertainment.css`),
  `prototype/src/css/pages/event.css`, `prototype/index.html` (bộ xem, chép redriverco, danh sách 16 màn hình và
  `?state=` theo spec 3.5)

**Interfaces:**

- Consumes: khung Task 2; component Task 3; `currentState()`.
- Produces: `index.html` đọc danh sách màn hình từ mảng `SCREENS` trong chính file (khớp `SCREENS` của check-design).

- [ ] **Step 1: M01** tám section kế hoạch website 3.1 theo thứ tự; section 1 và 5 `.is-dark`; `?state=no-events` ẩn
      section 2 và đổi nút hero sang danh sách sự kiện; section Đối tác ẩn (chưa có logo được phép) và có ghi chú trong
      mẫu; tin mới chỉ tiêu đề, ảnh, ngày, mô tả ngắn.
- [ ] **Step 2: M02** bảy section kế hoạch website 3.4; banner tối có poster, nhãn vé, đếm ngược; `?state=` ∈ `none`,
      `soon`, `open`, `soldout`, `external`, `past` điều khiển khối vé và nhãn; `past` hiện album, ẩn đếm ngược và khối vé.
      Ở trạng thái `open`, nút “Đặt vé” dẫn tới `dat-cho.html#dat-ve` (M03 là cùng trang sự kiện, form mở sẵn); trên website
      thật form là section `#dat-ve` mở ngay trong trang.
- [ ] **Step 3: Chuỗi EN dài** trong mỗi trang (tên sự kiện dài ≥ 60 ký tự, tên không gian dài).
- [ ] **Step 4:** build, `npm run check:design` (lỗi chỉ còn màn hình chưa làm), xem 1440/390 VI/EN mọi `?state=`.
- [ ] **Step 5:** format, commit — “P01-T04: trang chu va chi tiet su kien”.

---

### Task 5: P01-T05 — Form giữ chỗ, xác nhận đơn, Không gian, Liên hệ

**Files:**

- Create: `prototype/dat-cho.html` (M03: trang Chi tiết sự kiện ở trạng thái mở form, cuộn tới `#dat-ve`; dùng cùng nội
  dung M02), `prototype/xac-nhan-don.html` (M04), `prototype/khong-gian.html` (M05), `prototype/khong-gian-chi-tiet.html`
  (M06), `prototype/lien-he.html` (M07)
- Create: `prototype/src/ts/booking.ts`, `prototype/src/css/pages/{booking,spaces}.css`
- Modify: `scripts/prototype-logic.test.mjs` (test `bookingTotal`)

**Interfaces:**

- Produces: `bookingTotal(lines: { price: number, qty: number }[], max: number): { total: number, count: number, error:
"over-max" | null }` — `qty` không hợp lệ (âm, rỗng, không phải số nguyên) tính là 0; `count > max` → `error:
"over-max"`. `initBooking()` gắn nút −/+ (không vượt `max`, không dưới 0), cập nhật tạm tính định dạng `vi-VN`/`en-US`
  theo ngôn ngữ, mô phỏng trạng thái form theo `?state=`.

- [ ] **Step 1: Test thất bại**:

```js
test("2×450000 + 1×300000", () =>
  assert.deepEqual(
    bookingTotal(
      [
        { price: 450000, qty: 2 },
        { price: 300000, qty: 1 },
      ],
      10,
    ),
    { total: 1200000, count: 3, error: null },
  ));
test("11 vé, tối đa 10 → over-max", () => assert.equal(bookingTotal([{ price: 1, qty: 11 }], 10).error, "over-max"));
test("qty -1, '', 1.5 → tính 0");
```

- [ ] **Step 2:** FAIL. **Step 3:** viết `booking.ts`. **Step 4:** PASS.
- [ ] **Step 5: M03** form theo kế hoạch website 3.5; `?state=` ∈ `form-empty`, `form-errors` (lỗi trường + tóm tắt lỗi
      có liên kết tới trường), `form-over-max`, `form-tier-soldout`, `form-sending`, `form-save-error`, `form-rate-limit`;
      giá trong mẫu “Dữ liệu thử bố cục”; đồng ý dẫn tới `chinh-sach.html`.
- [ ] **Step 6: M04** `?state=` ∈ `success` (mã đơn dạng `RRE-XXXXXX` có nhãn dữ liệu thử, chi tiết, tổng, hướng dẫn thanh
      toán nhãn Chờ xác nhận), `invalid` (thông báo chung, không lộ dữ liệu, liên kết Liên hệ).
- [ ] **Step 7: M05, M06** theo kế hoạch website 3.3; M06 `?state=` ∈ `default`, `no-specs`, `no-events`, `no-faq`; thông số
      chưa xác nhận hiện “Chờ xác nhận”; nút “Liên hệ đặt không gian” tới `lien-he.html?need=hall&topic=hoi-truong-lon`.
- [ ] **Step 8: M07** từ markup trang Liên hệ redriverco (`contactPage.cshtml`, `ContactForm.cshtml`, `ContactField`,
      `ContactInfo`): “Lĩnh vực” → “Nhu cầu” (sáu lựa chọn kế hoạch website 3.8), thêm ngày dự kiến, số khách dự kiến;
      `prototype.ts` đọc `need`/`topic` theo danh sách cho phép spec 3.7, giá trị lạ bỏ qua; bản đồ tải khi nhấn; trạng thái
      form như redriverco.
- [ ] **Step 9:** build, check, xem 1440/390 VI/EN mọi trạng thái; Tab qua form M03, M07: tóm tắt lỗi nhận focus.
- [ ] **Step 10:** format, commit — “P01-T05: dat cho, xac nhan don, khong gian, lien he”.

---

### Task 6: P01-T02 — Màn hình bố cục còn lại và wireframe

**Files:**

- Create: `prototype/{su-kien,gioi-thieu,tin-tuc,bai-viet,thu-vien,album,chinh-sach,trang-thai}.html` (M08–M15),
  `prototype/src/css/pages/{events-list,gallery}.css`
- Create: `docs/phase-1/wireframe.md`

- [ ] **Step 1: M08–M15** ở mức “Bố cục” spec 3.5 với trạng thái liệt kê; M10, M11 dựng từ markup tin tức redriverco
      (`newsListPage`, `articlePage`, `NewsCard`, `NewsFilter`, `Pager`); M12, M13 `.is-dark`, lightbox chép redriverco.
- [ ] **Step 2: `wireframe.md`** theo khuôn redriverco (ký hiệu `[ẢNH]`, `[Nút]`, `<liên kết>`, `(tùy chọn)`): khung dùng
      chung, wireframe desktop và mobile cho M01–M15, thứ tự section khớp kế hoạch website mục 3; link tới từng màn hình.
- [ ] **Step 3:** build; `npm run check:design` → `ĐẠT 16 HTML …` (không còn thiếu màn hình).
- [ ] **Step 4:** format, commit — “P01-T02: man hinh bo cuc va wireframe”.

---

### Task 7: P01-T01 — Hành trình truy cập

**Files:**

- Create: `docs/phase-1/luong-truy-cap.md`

- [ ] **Step 1: Viết** theo spec 3.7 và khuôn redriverco `luong-truy-cap.md`: quy ước chung, bảng tham số `need`/`topic`,
      bản đồ tổng thể Mermaid, năm luồng (điểm vào, bước, nút, nhánh thiếu dữ liệu, điểm kết thúc), mỗi bước ghi màn hình
      `Mxx`.
- [ ] **Step 2: Đối chiếu**: mọi nút nêu trong luồng có `href` thật trong màn hình tương ứng (đọc HTML); sửa màn hình nếu
      thiếu.
- [ ] **Step 3:** format, commit — “P01-T01: hanh trinh truy cap”.

---

### Task 8: P01-T06 — Kiểm tra trình duyệt, đặc tả responsive, bộ duyệt

**Files:**

- Create: `docs/phase-1/dac-ta-responsive.md`, `docs/phase-1/design-system.md`, `docs/phase-1/tai-san-thiet-ke.md`,
  `docs/phase-1/README.md`, `docs/phase-1/lich-su-ban-duyet.md`
- Create: `docs/phase-1/anh/*.png`, `docs/phase-1/anh/kiem-tra-tran-ngang.json`, `kiem-tra-ban-phim.md` (hoặc mục trong
  README)

- [ ] **Step 1: Đo tràn ngang** qua preview bằng trình duyệt tích hợp: mọi màn hình × VI/EN × 360, 390, 768, 1024, 1440,
      1920 (và mọi `?state=` của M01–M04, M06, M07 ở 360 và 1440): `document.documentElement.scrollWidth <= innerWidth`, một
      H1, `lang` đúng. Ghi JSON. Expected: 100% đạt; chỗ hỏng sửa CSS rồi đo lại.
- [ ] **Step 2: Bàn phím**: header, mega menu, menu mobile (khóa cuộn, Escape, trả focus), tab sự kiện, khối vé, form giữ
      chỗ (−/+ bằng phím, tóm tắt lỗi), lightbox (mũi tên, Escape). Ghi kết quả từng mục.
- [ ] **Step 3: Ảnh** toàn trang 1440 và 390 mọi màn hình (VI), M01–M07 thêm EN, M02 thêm sáu trạng thái vé ở 1440 → `anh/`.
- [ ] **Step 4: `design-system.md`** theo khuôn redriverco: phần kế thừa (trỏ `nguon-ke-thua.md`), biến thể tối, bảng tương
      phản dán từ đầu ra `check-design`, component mới, nội dung trong mẫu. **`tai-san-thiet-ke.md`**: logo, font (giấy
      phép, SHA256), ảnh (nguồn, mức, quyền dùng). **`dac-ta-responsive.md`**: bảng mốc 360–1919 cho từng component mới,
      crop và điểm lấy nét theo khung ảnh, focus, hover, loading/rỗng/lỗi, chuyển động (như redriverco: 200–400ms, luôn
      chạy).
- [ ] **Step 5: `README.md`** bộ duyệt: bảng M01–M16 (mẫu, ảnh desktop, ảnh mobile), cách chạy preview, quyết định trong
      phiên, mục “Còn chờ” (DL-01, DL-02, DL-10…, DL-23, DL-26, DL-27), kiểm tra mới nhất và giới hạn.
      **`lich-su-ban-duyet.md`**: vòng 1 (ngày, nội dung trình, góp ý trống, kết quả “Chờ duyệt”).
- [ ] **Step 6:** `npm run test:design`, `npm run check:design`, `npm run check:ts:prototype`, `npm run test:phase-0`,
      `npx prettier --check .` → đạt; build hai lần cùng SHA256 `site.css`, `site.js`.
- [ ] **Step 7:** commit — “P01-T06: kiem tra trinh duyet, dac ta responsive, bo duyet”.

---

### Task 9: Kết thúc Phase 1

**Files:**

- Modify: `NHAT-KY-TRIEN-KHAI.md` (tổng quan, bảng tổng hợp, checklist P01, phiên làm việc, báo cáo kết thúc theo mẫu mục 5,
  nguồn kế thừa redriverco `d8fdd6e`)

- [ ] **Step 1: Đối chiếu** tiêu chí kế hoạch Phase 1 và spec mục 4; chọn trạng thái task/phase theo spec mục 4 (chưa có lời
      duyệt → T01–T03 Hoàn thành, T04–T06 Đang làm “Hoàn thành kỹ thuật — chờ duyệt”, phase “Hoàn thành kỹ thuật — chờ nội
      dung/duyệt”).
- [ ] **Step 2: Ghi báo cáo** theo mẫu, bảng kiểm tra với lệnh và kết quả thực tế, tồn đọng, bước tiếp theo.
- [ ] **Step 3:** `node scripts/check-tracking.mjs` đạt; format; commit nhật ký.
- [ ] **Step 4: Tóm tắt trong chat**: Đã làm → Đạt được → Đã kiểm tra → Còn thiếu → Xem tại → Tiếp theo; dừng chờ duyệt.
