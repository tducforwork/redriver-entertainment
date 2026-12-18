# Phase 0 — Kiểm kê website cũ và chuẩn bị dữ liệu: kế hoạch thực hiện

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans
> to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Có dữ liệu website cũ ngoài Git, 8 tài liệu Phase 0 trong `docs/phase-0/` và script `check-phase-0` kiểm tra
chúng, đủ để chuyển Phase 0 sang “Hoàn thành kỹ thuật — chờ nội dung/duyệt”.

**Architecture:** Dữ liệu nặng nằm ở `C:\asp\redriver-entertainment-du-lieu-cu` (sao chép phần RE của bản cào 03/12 + cào
bổ sung trang đặt vé và trang mới). Tài liệu Markdown trong Git dùng bảng có cột cố định; `scripts/check-phase-0.mjs` (Node,
không phụ thuộc) đọc bảng và kiểm quy tắc không bịa, không lộ dữ liệu cá nhân, phủ đủ trang và URL.

**Tech Stack:** Node 24 (`node:test`, `node:assert`), Markdown, Prettier 3.6.2; công cụ cào playwright-core + Edge ở
`C:\asp\redriver-cong-cu-cao`.

**Spec:** [docs/superpowers/specs/2026-12-18-phase-0-kiem-ke-design.md](../specs/2026-12-18-phase-0-kiem-ke-design.md)

## Global Constraints

- Tên cột, giá trị hợp lệ của mọi bảng: đúng spec mục 3.3, không thêm/bớt/đổi thứ tự cột. Ô trống ghi `—`.
- 13 đường dẫn ma trận: `/`, `/about`, `/spaces`, `/spaces/{slug}`, `/events`, `/events/{slug}`, `/news`, `/news/{slug}`,
  `/gallery`, `/gallery/{slug}`, `/contact`, `/privacy`, `/terms`; viết sau tiền tố `/vi`, `/en` (Trang chủ: `/vi/`, `/en/`).
- Không chép số di động, email miền miễn phí, tên người liên hệ vào Git. Hotline/email website cũ chưa xác nhận: chỉ ghi
  “có trên website cũ, xem `noi-dung.md` của `<mã trang>`”.
- Không ghi `Đã xác nhận` khi không có người và ngày xác nhận do người dùng cung cấp trong chat.
- Không sửa `C:\asp\redriver-du-lieu-cu`, dự án `C:\asp\redriver-website`, hay script có sẵn của công cụ cào; chỉ thêm
  script mới vào thư mục công cụ.
- Cào: chỉ mở và cuộn; không bấm, không gửi form, không đăng nhập; giữ `HTTP_ONLY_HOSTS` của `common.mjs`.
- Giờ ghi nhật ký: Asia/Bangkok, lấy bằng
  `[System.TimeZoneInfo]::ConvertTimeBySystemTimeZoneId([DateTime]::UtcNow,'SE Asia Standard Time')` (Git Bash `TZ=` cho
  giờ UTC trên máy này).
- Mọi file tạo/sửa trong repo: `npx prettier --write <file>` rồi `npx prettier --check .` đạt.
- Sau mỗi lần sửa nhật ký: `node scripts/check-tracking.mjs` đạt.
- Commit chỉ khi người dùng đã cho phép commit trong phiên; thông điệp kết thúc bằng
  `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.

## Review Focus

1. **Dữ liệu cá nhân lọt vào Git** từ bài cũ (một bài RE còn ô trống mẫu có số điện thoại): quét số di động `0`/`+84` có
   dấu cách hoặc chấm và email miền miễn phí → lỗi. Test ở Task 1 (`scanPersonalData`).
2. **Số liệu cũ ghi như dữ kiện** (700 vs 800 khách, “10+ sự kiện”): `Đã xác nhận` thiếu người/ngày → lỗi; hai nguồn lệch
   phải là `Mâu thuẫn`. Test ở Task 1 (`checkFacts`).
3. **Biến thể URL cũ** (`www.`, `/` cuối, `%xx`, `http`/`https`) không khớp bảng chuyển URL → chuẩn hóa trước khi so. Test ở
   Task 1 (`normalizeOldUrl`, `checkRedirects`).
4. **Cột tiếng Anh trống** hoặc thiếu trạng thái vé/menu bắt buộc → lỗi. Test ở Task 1 (`checkGlossary`).
5. **Ô bảng có `\|`** hoặc khoảng trắng thừa làm lệch cột → parser xử lý `\|`, cắt khoảng trắng; dòng lệch số cột → lỗi có
   số dòng. Test ở Task 1 (`parseTables`).

---

### Task 1: Script kiểm tra tài liệu Phase 0

**Files:**

- Create: `scripts/check-phase-0.mjs`
- Create: `scripts/check-phase-0.test.mjs`
- Modify: `package.json` (thêm `"check:phase-0": "node scripts/check-phase-0.mjs"`,
  `"test:phase-0": "node --test scripts/check-phase-0.test.mjs"`)

**Interfaces:**

- Produces (named export từ `scripts/check-phase-0.mjs`; mọi hàm `check*`/`scan*` trả `string[]` lỗi, rỗng là đạt):
  - `parseTables(md: string): { heading: string, headers: string[], rows: { line: number, cells: string[] }[] }[]` —
    `heading` là tiêu đề `#`/`##`/`###` gần nhất phía trên; bỏ dòng phân cách `---`; `\|` thành `|` trong ô; dòng có số ô
    khác số cột vẫn trả về (để checker báo lỗi).
  - `normalizeOldUrl(url: string): string` — bỏ giao thức, host, `www.`, `/` cuối (trừ gốc `/`), giải mã `%xx`; giữ
    đường dẫn bắt đầu `/`.
  - `checkMatrix(md)`, `checkInventory(md)`, `checkGlossary(md)`, `checkFacts(md)`, `checkRedirects(md, oldUrls?: string[])`,
    `checkRequests(md)`, `scanPersonalData(text: string)`.
  - `FILE_CHECKS: Record<string, (md: string, opts) => string[]>` ánh xạ 8 tên file spec 3.2 → checker (bảng dữ kiện cho
    `thuong-hieu-lien-he.md` và `khong-gian-dich-vu-su-kien-ve.md`; `du-lieu-website-cu.md` chỉ quét dữ liệu cá nhân).
  - CLI: `node scripts/check-phase-0.mjs [--only <file>] [--url-list <path>]`; in `ĐẠT`/lỗi dạng
    `<file>:<dòng>: <thông điệp>`; `BỎ QUA đối chiếu url-cu` khi không có `--url-list`; thoát 1 khi có lỗi.
  - Chỉ chạy CLI khi file là entry (`import.meta.url === pathToFileURL(process.argv[1]).href`) để test import được.

- [ ] **Step 1: Viết test thất bại** trong `scripts/check-phase-0.test.mjs` (`node:test`, `node:assert/strict`), dùng chuỗi
      Markdown nhỏ làm dữ liệu. Các test và khẳng định:

```js
test("parseTables tách ô có \\| và báo dòng lệch cột", () => {
  const t = parseTables("## A\n\n| X | Y |\n| - | - |\n| a \\| b | c |\n| d |\n");
  assert.equal(t[0].heading, "A");
  assert.deepEqual(t[0].rows[0].cells, ["a | b", "c"]);
  assert.equal(t[0].rows[1].cells.length, 1);
});
test("normalizeOldUrl gộp biến thể", () => {
  for (const u of [
    "http://www.redriver-entertainment.com.vn/intro/dich-vu.services/",
    "https://redriver-entertainment.com.vn/intro/dich-vu.services",
  ])
    assert.equal(normalizeOldUrl(u), "/intro/dich-vu.services");
  assert.equal(normalizeOldUrl("http://redriver-entertainment.com.vn/"), "/");
  assert.equal(normalizeOldUrl("http://x.vn/article/%C4%91i"), "/article/đi");
});
test("checkMatrix: thiếu /en/gallery → lỗi nêu đường dẫn", () => {
  /* ma trận đủ 13 dòng nhưng dòng gallery có URL en là — */
  assert.ok(checkMatrix(md).some((e) => e.includes("/en/gallery")));
});
test("checkMatrix: Loại hoặc Trạng thái sai → lỗi");
test("checkMatrix: ma trận đủ → []");
test("checkFacts: Đã xác nhận thiếu người/ngày → lỗi");
test("checkFacts: Nguồn là — → lỗi; Xác nhận ngoài 4 giá trị → lỗi");
test("checkGlossary: thiếu 'Hết vé' → lỗi; tiếng Anh trống → lỗi; đủ 6 menu + 5 trạng thái vé → []");
test("checkInventory: Phân loại 'Bỏ' → lỗi; Ngày '2025-02-20' → lỗi; 'Không rõ' và '20/02/2025' hợp lệ");
test("checkRedirects: 301 trỏ '/en/about' → lỗi; URL cũ trùng → lỗi");
test("checkRedirects: oldUrls có 'http://www.redriver-entertainment.com.vn/login/' mà bảng có '/login' → []");
test("checkRedirects: oldUrls có URL chưa có dòng → lỗi nêu URL");
test("checkRequests: Mã 'DL-1' → lỗi; thiếu hạng mục 'Bản dịch tiếng Anh' ở Đầu mối duyệt → lỗi");
test(
  "scanPersonalData: '0912 345 678', '+84 912.345.678', 'a@gmail.com' → 3 lỗi; '1900 1234', 'info@redriver.vn' → []",
);
```

- [ ] **Step 2: Chạy test, xác nhận thất bại**

Run: `node --test scripts/check-phase-0.test.mjs`  
Expected: FAIL — `Cannot find module` hoặc export không tồn tại.

- [ ] **Step 3: Viết `scripts/check-phase-0.mjs`** theo Interfaces và spec mục 3.3–3.5. Hằng số lấy nguyên từ spec: 13
      đường dẫn, 6 mục menu, 5 trạng thái vé, các tập giá trị hợp lệ, 4 hạng mục đầu mối duyệt. Mẫu số di động:
      `/(?:\+84|0)[\s.]?[35789](?:[\s.]?\d){8}\b/`; email miền miễn phí:
      `/[\w.+-]+@(?:gmail\.com|yahoo\.[a-z.]+|hotmail\.com|outlook\.com)/i`. Checker tìm bảng theo bộ tên cột (không theo
      tiêu đề), trừ `checkRequests` tìm theo tiêu đề `Danh sách` và `Đầu mối duyệt`.

- [ ] **Step 4: Chạy test, xác nhận đạt**

Run: `node --test scripts/check-phase-0.test.mjs`  
Expected: PASS, 14 test.

- [ ] **Step 5: Chạy CLI khi chưa có tài liệu**

Run: `node scripts/check-phase-0.mjs`  
Expected: thoát 1, liệt kê 8 lỗi `Thiếu file docs/phase-0/...`.

- [ ] **Step 6: Format và commit**

```bash
npx prettier --write scripts/check-phase-0.mjs scripts/check-phase-0.test.mjs package.json
git add scripts/check-phase-0.mjs scripts/check-phase-0.test.mjs package.json
git commit -m "Them script kiem tra tai lieu Phase 0"
```

---

### Task 2: P00-T01 — Dữ liệu website cũ và chỉ dẫn

**Files:**

- Create (ngoài Git): `C:\asp\redriver-cong-cu-cao\sao-chep-re.mjs`, `C:\asp\redriver-cong-cu-cao\cao-bo-sung-re.mjs`,
  `C:\asp\redriver-cong-cu-cao\lap-url-cu.mjs`
- Create (ngoài Git): `C:\asp\redriver-entertainment-du-lieu-cu\2026-12-03-tu-redriverco\`, `...\<yyyy-mm-dd>-bo-sung\`,
  `...\url-cu.txt`
- Create: `docs/phase-0/du-lieu-website-cu.md`
- Modify: `NHAT-KY-TRIEN-KHAI.md` (P00-T01, phiên làm việc)

**Interfaces:**

- Consumes: `openBrowser`, `sleep`, `UA` từ `common.mjs`; `redact`, `PII_MOBILE`, `PII_MAIL` từ `lib.mjs`; nội dung
  `extract.js` (đọc như `crawl.mjs` dòng 15–19); `FILE_CHECKS` của Task 1 qua CLI.
- Produces: `url-cu.txt` (mỗi dòng một URL đầy đủ, chỉ host RE, sắp xếp, không trùng) — đầu vào `--url-list` của Task 7;
  các `noi-dung.md` đã che — nguồn của Task 3–5.

- [ ] **Step 1: Viết `sao-chep-re.mjs <gốc nguồn> <gốc đích>`**: đọc `<nguồn>\2026-12-03-day-du\manifest.json`, giữ
      `trang`/`urlLoi`/`urlBoQua` có `website === 'RE'` và `taiNguyen` có `trang` chứa thư mục RE; sao chép thư mục
      `trang\redriver-entertainment\` và các file tài nguyên đó sang `<đích>\2026-12-03-tu-redriverco\` giữ nguyên đường
      dẫn tương đối; ghi manifest đã lọc kèm `nguon: <đường dẫn nguồn>`, `saoChepLuc` (ISO +07:00). Từ chối chạy nếu thư mục
      đích đã tồn tại (không ghi đè).

- [ ] **Step 2: Chạy sao chép và kiểm số**

Run: `node C:\asp\redriver-cong-cu-cao\sao-chep-re.mjs C:\asp\redriver-du-lieu-cu C:\asp\redriver-entertainment-du-lieu-cu`  
Expected: 13 trang, 3 URL lỗi, 3 URL bỏ qua; số file tài nguyên bằng số mục `taiNguyen` trong manifest đã lọc; mỗi thư
mục trang có `noi-dung.md`.

- [ ] **Step 3: Viết `cao-bo-sung-re.mjs <gốc đích> <đường dẫn manifest 03/12 đã lọc>`** theo spec 3.1: chép lại phần lưu
      trang của `crawl.mjs` (`autoScroll`, `normUrl`, `slugOf`, lưu `goc.html`, `sau-js.html`, `trang.json`,
      `toan-trang.jpg`, `noi-dung.md` đã `redact`, tải ảnh vào `tai-nguyen\`), một website RE, `SKIP_PATH` bỏ `dat-ve[^/]*`
      và `ticket`; luôn thêm `/intro/dat-ve.ticket`, `/page/dat-ve.ticket` vào hàng đợi; bỏ qua (không lưu lại) URL đã có
      trong manifest 03/12, chỉ ghi chúng vào `daCo`. Ghi `manifest.json` cùng khóa với bản 03/12.

- [ ] **Step 4: Chạy cào bổ sung**

Run: `node C:\asp\redriver-cong-cu-cao\cao-bo-sung-re.mjs C:\asp\redriver-entertainment-du-lieu-cu C:\asp\redriver-entertainment-du-lieu-cu\2026-12-03-tu-redriverco\manifest.json`  
Expected: có thư mục trang `intro_dat-ve_ticket-*` với `noi-dung.md` chứa bảng hạng ghế (hoặc ghi lỗi HTTP trong
`urlLoi` nếu máy chủ không trả 200); danh sách trang mới (có thể rỗng) in ra cuối.

- [ ] **Step 5: Viết `lap-url-cu.mjs <đích file> <manifest>...` và chạy**

Run: `node C:\asp\redriver-cong-cu-cao\lap-url-cu.mjs C:\asp\redriver-entertainment-du-lieu-cu\url-cu.txt <manifest 03/12 đã lọc> <manifest bổ sung>`  
Expected: ít nhất 19 dòng (13 + 3 + 3) cộng URL mới; mọi dòng host `redriver-entertainment.com.vn`.

- [ ] **Step 6: Tự kiểm dữ liệu đã che**: dò `PII_MOBILE`, `PII_MAIL` trên mọi `noi-dung.md`, `phan-chung.md` của cả hai thư
      mục. Expected: 0 kết quả; nếu có, sửa `redact` trong script bổ sung và chạy lại Step 4, không sửa tay file.

- [ ] **Step 7: Viết `docs/phase-0/du-lieu-website-cu.md`** theo khuôn bản redriverco (trong redriverco, file `docs/phase-0/du-lieu-website-cu.md`): nơi lưu; thứ tự đọc; bảng cấu trúc (cột “Đã che dữ liệu cá nhân”); quy tắc bắt buộc;
      phạm vi, giới hạn và số đếm thực tế của hai lượt (bản sao và bổ sung); 4 ID YouTube chỉ ghi ID; nguồn bản sao và tên
      ba script mới.

- [ ] **Step 8: Kiểm tra**

Run: `node scripts/check-phase-0.mjs --only du-lieu-website-cu.md`  
Expected: `ĐẠT`.

- [ ] **Step 9: Cập nhật nhật ký P00-T01** (Hoàn thành, kết quả, bằng chứng là số đếm và lệnh ở Step 2/4/5/6/8, nguồn bản
      sao), format, `node scripts/check-tracking.mjs` đạt, commit
      `docs/phase-0/du-lieu-website-cu.md NHAT-KY-TRIEN-KHAI.md`.

---

### Task 3: P00-T03 — Kiểm kê nội dung, ảnh, video và thuật ngữ

**Files:**

- Create: `docs/phase-0/kiem-ke-noi-dung.md`, `docs/phase-0/thuat-ngu-viet-anh.md`
- Modify: `NHAT-KY-TRIEN-KHAI.md`

**Interfaces:**

- Consumes: `noi-dung.md` từng trang RE (Task 2); biên mục redriverco mục 4 (mâu thuẫn) làm tham chiếu, ghi nguồn.
- Produces: phân loại Giữ/Viết lại/Gộp/Loại bỏ theo `Mã nguồn` (ví dụ `RE/intro_dich-vu_services`) — Task 6 dùng cột
  “Nguồn nội dung”, Task 7 dùng để quyết định 301/404 của bài cũ; thuật ngữ — Task 6 dùng tên trang EN.

- [ ] **Step 1: Chạy kiểm tra trước khi viết**

Run: `node scripts/check-phase-0.mjs --only kiem-ke-noi-dung.md` và `--only thuat-ngu-viet-anh.md`  
Expected: FAIL `Thiếu file`.

- [ ] **Step 2: Viết `kiem-ke-noi-dung.md`**: bảng trang/bài cho mọi trang trong hai manifest (≥ 14 dòng gồm trang đặt
      vé); bảng ảnh/video cho mọi tài nguyên nội dung trang RE dùng và 4 ID YouTube; mục “Mâu thuẫn và nghi nội dung mẫu” liệt
      kê sức chứa 700/800, hai tên thương hiệu, số liệu “10+/500+/20+”, bài có ô trống mẫu, bản quyền 2022, “Điểu khoản”,
      logo “Red River Corporation”.

- [ ] **Step 3: Viết `thuat-ngu-viet-anh.md`**: đủ 6 mục menu (EN theo kế hoạch website 2.3: About, Spaces & Services,
      Events, News, Gallery, Contact), 5 trạng thái vé, các không gian của website cũ, loại sự kiện ở kế hoạch website 3.2;
      tất cả `Đề xuất`.

- [ ] **Step 4: Kiểm tra lại** cả hai lệnh Step 1. Expected: `ĐẠT`. Đọc lại hai file tìm tên người trong đoạn văn.

- [ ] **Step 5: Nhật ký P00-T03, format, `check-tracking`, commit** hai file và nhật ký.

---

### Task 4: P00-T04 — Thương hiệu và liên hệ

**Files:**

- Create: `docs/phase-0/thuong-hieu-lien-he.md`
- Modify: `NHAT-KY-TRIEN-KHAI.md`

**Interfaces:**

- Consumes: `phan-chung.md`, trang Liên hệ, Giới thiệu RE (Task 2); mâu thuẫn từ Task 3.
- Produces: các mục `Chưa xác nhận`/`Mâu thuẫn`/`Thiếu` — Task 7 chuyển thành dòng `DL-NN`.

- [ ] **Step 1:** `node scripts/check-phase-0.mjs --only thuong-hieu-lien-he.md` → FAIL `Thiếu file`.
- [ ] **Step 2: Viết bảng dữ kiện** với các mục: Tên thương hiệu, Logo, Tên pháp lý, Địa chỉ, Hotline, Email nhận tư vấn,
      Email nhận đơn vé, Mạng xã hội, Năm bản quyền. Tên thương hiệu `Mâu thuẫn` (RedRiver Media / Red River Entertainment);
      hotline/email theo quy tắc không chép chữ số. Chỉ ghi `Đã xác nhận` cho mục người dùng xác nhận trong chat (câu hỏi mở
      spec mục 6).
- [ ] **Step 3:** chạy lại Step 1 → `ĐẠT`.
- [ ] **Step 4: Nhật ký P00-T04**: `Hoàn thành` nếu tên thương hiệu đã xác nhận; ngược lại `Bị chặn` (chờ công ty xác nhận
      tên thương hiệu), kết quả là bảng đã lập; format, `check-tracking`, commit.

---

### Task 5: P00-T05 — Không gian, dịch vụ, sự kiện và vé

**Files:**

- Create: `docs/phase-0/khong-gian-dich-vu-su-kien-ve.md`
- Modify: `NHAT-KY-TRIEN-KHAI.md`

**Interfaces:**

- Consumes: trang Dịch vụ, Trang chủ, trang đặt vé bổ sung (Task 2); kiểm kê (Task 3).
- Produces: danh sách không gian đề xuất (tên VI, slug EN đề xuất) — Task 6 dùng làm dòng ví dụ `/spaces/{slug}`.

- [ ] **Step 1:** `--only khong-gian-dich-vu-su-kien-ve.md` → FAIL `Thiếu file`.
- [ ] **Step 2: Viết bốn bảng dữ kiện** (`## Không gian`, `## Dịch vụ`, `## Sự kiện và nghệ sĩ`, `## Hạng vé và thanh toán`): không gian và thông số website cũ (Hội trường lớn sức chứa `Mâu thuẫn` 700/800, Phòng VIP, Quầy bar, Nhạc cụ,
      Thiết bị âm thanh ánh sáng, màn hình LED); dịch vụ; sự kiện (“Nhạc hội 2025” trên đồng hồ đếm ngược, `Chưa xác nhận`);
      hạng vé Tier 1 100.000đ, Tier 2 80.000đ, Tier 3A/3B/3C 60.000đ và thanh toán ví Heovang/chuyển khoản lấy từ bản bổ
      sung (nếu trang không lưu được, nguồn ghi “Khảo sát trình duyệt 18/12/2026, kế hoạch website 1.2”). Mục `Thiếu` cho
      diện tích, sức chứa theo kiểu bố trí, nghệ sĩ được công bố, sự kiện sắp tới.
- [ ] **Step 3:** chạy lại Step 1 → `ĐẠT`.
- [ ] **Step 4: Nhật ký P00-T05** (`Hoàn thành` chỉ khi danh sách không gian đã xác nhận, ngược lại `Bị chặn`), format,
      `check-tracking`, commit.

---

### Task 6: P00-T02 — Ma trận trang mới

**Files:**

- Create: `docs/phase-0/ma-tran-trang.md`
- Modify: `NHAT-KY-TRIEN-KHAI.md`

**Interfaces:**

- Consumes: sitemap và section theo kế hoạch website 2.1, 3.1–3.9; phân loại (Task 3); thuật ngữ EN (Task 3); không gian đề
  xuất (Task 5).
- Produces: `Mã` trang dạng `TR-01`… — Task 7 tham chiếu ở cột “Dùng cho”.

- [ ] **Step 1:** `--only ma-tran-trang.md` → FAIL `Thiếu file`.
- [ ] **Step 2: Viết ma trận**: 13 dòng theo 13 đường dẫn (dòng động là `Động — mẫu`), thêm dòng cho từng không gian đề
      xuất ở Task 5 (slug đề xuất, ghi chú “chờ P00-T05”) và dòng `Hệ thống` cho trang 404, trang xác nhận đơn vé. `Section chính` tóm tắt theo số mục ở kế hoạch website (ví dụ “8 section, KH 3.1”). `Người xác nhận` lấy từ đầu mối duyệt nếu
      đã có, ngược lại `Chưa giao`.
- [ ] **Step 3:** chạy lại Step 1 → `ĐẠT`.
- [ ] **Step 4: Nhật ký P00-T02, format, `check-tracking`, commit.**

---

### Task 7: P00-T06 — Bảng chuyển URL và dữ liệu chờ công ty

**Files:**

- Create: `docs/phase-0/chuyen-url.md`, `docs/phase-0/du-lieu-cho-cong-ty.md`
- Modify: `NHAT-KY-TRIEN-KHAI.md`

**Interfaces:**

- Consumes: `url-cu.txt` (Task 2); phân loại bài cũ (Task 3); mục chưa xác nhận của Task 4–5; `Mã` trang (Task 6).

- [ ] **Step 1:** `node scripts/check-phase-0.mjs --only chuyen-url.md --url-list C:\asp\redriver-entertainment-du-lieu-cu\url-cu.txt`
      và `--only du-lieu-cho-cong-ty.md` → FAIL `Thiếu file`.
- [ ] **Step 2: Viết `chuyen-url.md`**: một dòng cho mỗi URL trong `url-cu.txt`; năm URL cố định theo kế hoạch website
      4.9; `/login` → 410; `/page/dat-ve.ticket`, `/page/lien-he.contact_company`, `/new/tin-tuc.news` → 301 về trang
      tương ứng; `/term-and-condition` → 301 `/vi/terms`; bài cũ theo phân loại Task 3 (Giữ/Viết lại → `/vi/news/{slug-moi}` với slug EN đề xuất; Loại bỏ → 301 `/vi/news`), lý do ở Ghi chú.
- [ ] **Step 3: Viết `du-lieu-cho-cong-ty.md`**: `## Danh sách` gom mọi mục `Chưa xác nhận`/`Mâu thuẫn`/`Thiếu` của Task
      4–5, các nhóm ở kế hoạch website 5.3 (gồm người dịch/hiệu đính tiếng Anh, quyền dùng logo đối tác và ảnh, file gốc 4
      video YouTube, xác nhận 8 bài cũ); `Người phụ trách` là `Chưa giao` khi người dùng chưa nêu. `## Đầu mối duyệt` bốn
      hạng mục; tên lấy từ câu trả lời của người dùng, chưa có thì `Chưa giao`.
- [ ] **Step 4:** chạy lại Step 1 → `ĐẠT` cho cả hai (lệnh đầu không in `BỎ QUA`).
- [ ] **Step 5: Nhật ký P00-T06** (`Hoàn thành` khi đầu mối duyệt có tên; ngược lại `Bị chặn` chờ người dùng nêu đầu mối),
      format, `check-tracking`, commit.

---

### Task 8: Kết thúc Phase 0

**Files:**

- Modify: `NHAT-KY-TRIEN-KHAI.md` (tổng quan, bảng tổng hợp, trạng thái phase, báo cáo kết thúc theo mẫu mục 5)

- [ ] **Step 1: Kiểm tra toàn bộ**

Run: `node --test scripts/check-phase-0.test.mjs`; `node scripts/check-phase-0.mjs --url-list C:\asp\redriver-entertainment-du-lieu-cu\url-cu.txt`;
`npx prettier --check .`  
Expected: cả ba đạt, lệnh thứ hai in `ĐẠT` cho 8 file.

- [ ] **Step 2: Đối chiếu tiêu chí kế hoạch Phase 0** (mọi trang mới có dòng và nguồn; không bịa; có đầu mối và danh sách
      phụ thuộc) và chọn trạng thái phase theo spec mục 4.
- [ ] **Step 3: Ghi báo cáo kết thúc** theo mẫu nhật ký, cập nhật tổng quan, bảng tổng hợp, bộ đếm, bước tiếp theo
      (Phase 1 và Phase 2 có thể bắt đầu).
- [ ] **Step 4:** `node scripts/check-tracking.mjs` đạt; format; commit nhật ký.
- [ ] **Step 5: Tóm tắt trong chat** theo thứ tự Đã làm → Đạt được → Đã kiểm tra → Còn thiếu → Xem tại → Tiếp theo.

---

## Điều chỉnh khi thực hiện (18/12/2026 14:20)

Người dùng chọn giữ dữ liệu và ba hồ sơ do phiên khác lập (đặc tả mục 7). Task 2 (cào, sao chép), Task 3–6 (viết file
riêng) không làm; thay bằng: đổi `check-phase-0` theo file thực tế (TDD), sinh `url-cu.txt` từ `manifest-RE.json`, viết
`chuyen-url-va-du-lieu-cho.md` cho P00-T06, cập nhật nhật ký cho P00-T01 → T06 dựa trên hồ sơ có sẵn, rồi Task 8.
