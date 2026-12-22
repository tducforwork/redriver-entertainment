# Phase 10 — Kiểm thử tổng thể và nghiệm thu: Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development hoặc superpowers:executing-plans
> để thực hiện từng task. Các bước dùng checkbox (`- [ ]`).

**Goal:** Có bằng chứng đo được cho từng dòng tiêu chuẩn mục 5.4 (trên bộ demo ở development), sổ tồn đọng phân loại và
gói release candidate kỹ thuật chờ người dùng nghiệm thu.

**Architecture:** Công cụ kiểm thử là script Node và bộ Playwright chạy trên website development bản Release; phần logic
thuần (từ chối địa chỉ lạ, đọc kết quả, ngưỡng, danh sách database tạm) có `node --test`. Sửa lỗi chỉ ở phạm vi nhỏ đã
biết, có test C#. Kết quả là biên bản trong `docs/phase-10/`; tệp lớn (báo cáo Lighthouse, ảnh chụp, `.bak`) nằm ở
`artifacts/` (đã bị `.gitignore`).

**Tech Stack:** .NET 10, Umbraco 17.8.2, EF Core (schema `ticketing`), xUnit, Node 24 (`node --test`), Playwright,
Lighthouse, axe-core, sqlcmd, LocalDB.

**Spec:** `docs/superpowers/specs/2026-12-22-phase-10-kiem-thu-nghiem-thu-design.md`

## Global Constraints

- Nhánh `phase-10` tách từ `phase-9` (đã chứa spec). Không sửa redriverco; không chạy script của redriverco.
- Gói được thêm: **chỉ** `lighthouse`, `@playwright/test`, `axe-core` (devDependency) và trình duyệt Playwright
  (chromium, firefox, webkit). Gói khác phải hỏi người dùng.
- **Báo trước khi chạy `npx playwright install`** (tải vài trăm MB); ghi dung lượng vào nhật ký.
- Công cụ kiểm thử từ chối địa chỉ không phải `localhost`/`127.0.0.1` (khuôn `assertSafeTarget` của `clean-dev-data.mjs`).
- Database tạm chỉ có tên `RedRiverEntMigEmpty`, `RedRiverEntMigData`, `RedRiverEntDev_Restore`; không bao giờ ghi đè
  `RedRiverEntDev`. Xóa database tạm và `.bak` sau khi ghi biên bản (hoặc ghi rõ nơi giữ).
- Ghi vào database dev ngoài việc đã nêu, ghi đè database/ảnh/đơn vé: xem trước, báo kết quả, **người dùng đồng ý trong
  chat ngay trước khi chạy** (CLAUDE.md).
- Không in/ghi bí mật, chuỗi kết nối, SMTP, dữ liệu khách, `web.config` máy chủ vào repo, log, nhật ký, biên bản.
- Kết quả mỗi dòng: **Đạt / Không đạt / Chưa kiểm tra / Không áp dụng**; không ghi "Đạt" khi chưa chạy. Safari/iPhone thật,
  trình đọc màn hình, điện thoại thật: "Chưa kiểm tra" nếu không có thiết bị. WebKit (Playwright) không phải Safari.
- Số đo hiệu năng ghi rõ là đo trên development/demo; không suy ra số production. Không hạ ngưỡng.
- Format mục 4.11 (`npm run format`); trước mỗi commit mã: `dotnet test`, `npm run check`, `node --test scripts/*.test.mjs`.
- Mốc test Phase 9: Core 279, Ticketing 160, script 150; `check-tracking` 74 task. Số test giảm là lỗi phải giải thích.
- Không tạo hay đẩy tag `rc-1` khi người dùng chưa đồng ý. Không dọn dữ liệu dev thật (`clean-dev-data --execute`).
- Sau mỗi nhóm việc: cập nhật checklist Phase 10, bảng tổng hợp, nhật ký (giờ Asia/Bangkok, UTC+07:00);
  `node scripts/check-tracking.mjs`.
- Không đánh dấu T06 "Hoàn thành" khi người dùng chưa nghiệm thu; dùng "Hoàn thành kỹ thuật — chờ nội dung/duyệt".

## Review Focus

1. Đặt chỗ **song song** vượt số lượng còn lại: đúng một phần đơn thành công, không bán vượt, đơn lỗi báo rõ (T01).
2. Công cụ kiểm thử/migration/sao lưu chạy nhầm đích (Staging/Production, database lạ, địa chỉ ngoài `localhost`) phải từ
   chối trước khi làm gì (Task 1, 3, 4).
3. Diễn tập phục hồi ghi đè nhầm `RedRiverEntDev`, hoặc để `.bak`/dữ liệu khách vào Git hay biên bản (Task 4).
4. Thẻ sự kiện sai trạng thái bán so với trang chi tiết ở **mọi** nơi dựng thẻ: danh sách, trang chủ, không gian, sự kiện
   liên quan, kể cả chế độ vé khác "đặt trên website" (Task 5).
5. Báo "Đạt" cho mục thực tế chưa chạy hoặc đo ở dev mà bị đọc như số production (mọi biên bản; kiểm ở Task 9).

## Thứ tự

Task 0 → 1 (công cụ) → 2 (T04) → 3 (T05) → 4 (T01 sửa lỗi) → 5 (T01 ma trận/e2e) → 6 (T03) → 7 (T02) → 8 (T06) → 9 (báo cáo).
Lý do: công cụ và nền chất lượng trước; migration/sao lưu độc lập với giao diện; T01 trước T03/T02 vì sửa lỗi thay đổi trang
cần đo; T06 sau cùng.

---

### Task 0: Bắt đầu phase

**Files:** sửa `NHAT-KY-TRIEN-KHAI.md`, `KE-HOACH-TRIEN-KHAI.md` không đổi.

- [ ] `git switch -c phase-10` từ `phase-9`; xác nhận `git status` sạch và spec đã nằm trong lịch sử.
- [ ] Ghi vào nhật ký mục Phase 10: **Bắt đầu** (giờ Việt Nam), trạng thái phase "Đang làm", task "Chưa làm"; cập nhật bảng
      tổng hợp; ghi người dùng đã duyệt spec 22/12/2026.
- [ ] Mốc ban đầu: `dotnet build -c Release`, `dotnet test`, `npm run check`; ghi số test vào nhật ký (so với mốc ở Global
      Constraints). Chạy `node scripts/check-tracking.mjs`.
- [ ] Commit: `P10: ke hoach phase 10 va bat dau`.

### Task 1: Công cụ kiểm thử và cấu hình

**Files:** sửa `package.json`, `package-lock.json`, `.gitignore`; tạo `scripts/test-target.mjs`,
`scripts/test-target.test.mjs`, `tests/e2e/playwright.config.mjs`, `docs/van-hanh/chay-kiem-thu.md`.

**Interfaces:**

- Produces: `assertLocalTarget(baseUrl: string): URL` trong `scripts/test-target.mjs` — ném lỗi nếu hostname không phải
  `localhost`/`127.0.0.1`/`[::1]`; trả `URL` khi hợp lệ. Dùng ở mọi script kiểm thử sau.
- Produces: lệnh npm `test:e2e`, `perf:lighthouse`, `check:a11y` (không nằm trong `npm run check`).

- [ ] Viết test `test-target.test.mjs`: chấp nhận `https://localhost:44397`, `http://127.0.0.1:5180`; từ chối
      `https://example.com`, `https://redriver-entertainment.com.vn`, `https://localhost.evil.com`, chuỗi không phải URL.
      Chạy xác nhận thất bại.
- [ ] Cài `assertLocalTarget`; chạy test đến đạt.
- [ ] **Báo người dùng** dung lượng dự kiến, rồi: `npm i -D lighthouse @playwright/test axe-core` và
      `npx playwright install chromium firefox webkit`. Ghi phiên bản và dung lượng vào nhật ký.
- [ ] `.gitignore` thêm `test-results/`, `playwright-report/`, `*.bak` (giữ `artifacts/`); `git check-ignore -v` xác nhận.
- [ ] `tests/e2e/playwright.config.mjs`: dự án `chromium` (kênh `chrome`), `msedge` (kênh `msedge`), `firefox`, `webkit`;
      `baseURL` đọc từ biến `E2E_BASE_URL` (mặc định `https://localhost:44397`) qua `assertLocalTarget`;
      `ignoreHTTPSErrors` chỉ bật cho `localhost`; thư mục kết quả ngoài Git.
- [ ] Thêm ba lệnh npm; viết `docs/van-hanh/chay-kiem-thu.md` (khởi động website bằng `preview_start`/`rrent`, chạy từng lệnh,
      nơi lưu kết quả).
- [ ] `npm run check` đạt (kiểm tra cả `format:check`); commit: `P10: cong cu kiem thu (lighthouse, playwright, axe)`.

### Task 2 (P10-T04): Chất lượng mã và migration

**Files:** tạo `scripts/check-migration.mjs`, `scripts/check-migration.test.mjs`,
`docs/phase-10/kiem-tra-chat-luong-ma-migration.md`.

**Interfaces:**

- Produces: `assertTempDatabase(name: string): void` — chỉ chấp nhận `RedRiverEntMigEmpty`, `RedRiverEntMigData`; ném lỗi với
  `RedRiverEntDev`, tên có `prod`/`stag`, tên rỗng.
- Produces: `check-migration.mjs --scenario empty|data [--execute]` — mặc định xem trước (in kế hoạch, không tạo gì).

- [ ] Chạy sạch và ghi số: `dotnet build -c Release` (0 cảnh báo), `dotnet test`, `npm run check`, `dotnet format --verify-no-changes`,
      `node --test scripts/*.test.mjs`.
- [ ] Quét bí mật: `git grep -nIE "(password|pwd|secret|apikey|connectionstring)\s*[=:]\s*\S+"` trên mã, cấu hình, `uSync`;
      xem từng kết quả (không in giá trị vào biên bản); `dotnet list package --vulnerable --include-transitive` và
      `npm audit --omit=dev`; ghi kết quả, không nâng phiên bản lớn.
- [ ] Viết test cho `assertTempDatabase` (các trường hợp trên); chạy xác nhận thất bại, cài, chạy đến đạt.
- [ ] Cài `check-migration.mjs`: tạo database tạm bằng `sqlcmd`; **empty:** khởi động website bản Release với chuỗi kết
      nối tạm qua biến môi trường (không ghi ra file), chờ `/vi` trả 200, kiểm tra schema `dbo` + `ticketing` có đủ bảng,
      `__EFMigrationsHistory` có `InitialTicketing`, nhóm quyền và hai ngôn ngữ tồn tại; **data:** `BACKUP` `RedRiverEntDev`
      sang tệp tạm rồi `RESTORE` thành `RedRiverEntMigData`, chạy website, đối chiếu số dòng các bảng đơn, hạng vé, tư vấn,
      node trước/sau, chạy lại lần hai không đổi. Không in dữ liệu khách; dọn database và tệp tạm ở `finally`.
- [ ] Chạy `--scenario empty` và `--scenario data` ở chế độ xem trước, báo người dùng, rồi chạy `--execute` sau khi được
      đồng ý. Thêm: `dotnet ef migrations script --idempotent` áp lên database trống và database có dữ liệu cho cùng schema.
- [ ] Viết biên bản; `npm run check`; commit: `P10-T04: kiem tra chat luong ma va migration`. Cập nhật nhật ký/checklist.

### Task 3 (P10-T05): Sao lưu và phục hồi

**Files:** tạo `scripts/rehearse-backup.mjs`, `scripts/rehearse-backup.test.mjs`, `docs/van-hanh/sao-luu-phuc-hoi.md`,
`docs/phase-10/dien-tap-sao-luu-phuc-hoi.md`.

**Interfaces:**

- Produces: `assertRestoreTarget(name: string): void` — chỉ chấp nhận `RedRiverEntDev_Restore`.
- Produces: `rehearse-backup.mjs [--execute]` in bảng bước × thời gian (giây) và kích thước; mặc định xem trước.

- [ ] Test `assertRestoreTarget`: từ chối `RedRiverEntDev`, `master`, tên lạ; chấp nhận `RedRiverEntDev_Restore`. Thất bại → cài → đạt.
- [ ] Cài script: `BACKUP DATABASE ... WITH CHECKSUM, COMPRESSION` → `RESTORE VERIFYONLY` → `RESTORE ... WITH MOVE` sang
      `RedRiverEntDev_Restore` → khởi động website trỏ vào bản phục hồi, `/vi` trả 200 → so số dòng và một đơn vé mẫu (chỉ
      đếm/hash, không in họ tên, điện thoại, email); Media: `Compress-Archive` thư mục media, giải nén sang thư mục tạm,
      đếm tệp và so tổng kiểm tra mẫu. Đo thời gian từng bước.
- [ ] Xem trước, báo người dùng, chạy `--execute` sau khi được đồng ý. Xóa database phục hồi, `.bak` và thư mục tạm, hoặc ghi
      rõ nơi giữ.
- [ ] `sao-luu-phuc-hoi.md`: lệnh, thứ tự, cách kiểm tra, phương án quay lại bản trước, tần suất đề xuất; nơi lưu, thời hạn giữ,
      người chịu trách nhiệm ghi **chờ công ty**. Biên bản ghi thời gian là tham chiếu ở dev, không phải RTO production.
- [ ] `npm run check`; commit: `P10-T05: dien tap sao luu va phuc hoi`. Cập nhật nhật ký/checklist.

### Task 4 (P10-T01): Sửa nhãn thẻ sự kiện

**Files:** sửa `src/RedRiver.Entertainment.Web/Site/EventListPageView.cs`, `HomePageView.cs`, `SpacePageView.cs`,
`EventPageView.cs` (phần dùng chung), `Views/Partials/Components/EventCard.cshtml` nếu cần; test ở
`tests/RedRiver.Entertainment.Core.Tests/` (hoặc nơi chứa hàm chọn `TicketBadge`).

**Interfaces:**

- Consumes: `ITicketCatalog.GetAsync(EventRef, DateTimeOffset, CancellationToken): Task<TicketCatalogView?>` và ánh xạ
  `Phase(TicketCatalogView?) → BookingPhase?` ở `EventPageView`.
- Produces: hàm dựng thẻ nhận thêm `BookingPhase? phase` và dùng cùng quy tắc với trang chi tiết (`EventRules.WithBooking`);
  tìm hàm hiện tại bằng `grep TicketBadge.Soon`. Gọi `ITicketCatalog` một lần cho cả danh sách (không N+1 trên mỗi thẻ nếu
  catalog hỗ trợ lấy theo lô; nếu không, ghi lại và chấp nhận với số thẻ nhỏ).

- [ ] Viết test thất bại với dữ liệu: sự kiện chế độ "đặt trên website" có `OpenFromUtc` trong quá khứ và còn vé →
      `TicketBadge.Open`; chưa đến giờ mở → `Soon`; hết vé → `SoldOut`; đã qua → `Past`; chế độ liên kết ngoài → `External`
      (không bị ảnh hưởng); không bán vé → `None`; sự kiện chưa có cấu hình bán vé (catalog `null`) → giữ hành vi cũ.
- [ ] Chạy test xác nhận thất bại đúng lý do (thẻ hiện `Soon`).
- [ ] Đưa trạng thái bán vào cả bốn nơi dựng thẻ (danh sách, trang chủ, trang không gian, sự kiện liên quan/khác nếu có);
      chạy test đến đạt.
- [ ] Kiểm tra thủ công trên website dev: sự kiện `new-year-gala` (đặt trên website) hiện "Đang mở đặt chỗ" ở thẻ danh sách
      và trang chủ như trang chi tiết; ghi vào biên bản T01.
- [ ] `dotnet test`, `npm run check`, `npm run lint:razor`; commit: `P10-T01: the su kien dung trang thai ban ve`.
      Nếu sửa vượt phạm vi (đổi hợp đồng Ticketing–Web), dừng, ghi tồn đọng và hỏi người dùng.

### Task 5 (P10-T01): Ma trận chức năng và kiểm thử e2e

**Files:** tạo `docs/phase-10/ma-tran-chuc-nang.md`, `tests/e2e/pages.spec.mjs`, `tests/e2e/language.spec.mjs`,
`tests/e2e/booking.spec.mjs`, `tests/e2e/consult.spec.mjs`, `tests/e2e/lists.spec.mjs`; sửa
`tests/RedRiver.Entertainment.Ticketing.Tests/ConcurrencyTests.cs` nếu thiếu ca song song.

**Interfaces:**

- Consumes: `playwright.config.mjs` và `assertLocalTarget` (Task 1); bộ demo: sự kiện `new-year-gala` (đặt trên website) và
  các sự kiện demo ở `scripts/demo-content`.
- Produces: `npm run test:e2e` chạy được trên Chromium; ma trận liệt kê mỗi dòng mục 5.4 với cột Cách kiểm, Kết quả, Bằng chứng.

- [ ] Lập ma trận theo các nhóm ở mục 4.1 của spec (trang và hai ngôn ngữ; cập nhật không sửa mã; trạng thái sự kiện; đặt
      chỗ; `/quan-ly-ve`; tư vấn; lọc/phân trang; 404/410; SEO; không JS), mỗi dòng gắn một câu mục 5.4.
- [ ] Test `pages.spec`: mọi URL trong sitemap (`/sitemap.xml`) trả 200 ở hai ngôn ngữ, có một `<h1>`, không lỗi console.
      `language.spec`: nút đổi ngôn ngữ ở Trang chủ, danh sách và Chi tiết sự kiện dẫn đúng trang tương ứng.
- [ ] Test `booking.spec`: luồng đặt chỗ đủ bước với dữ liệu giả; trường sai bị chặn; mã đơn hiển thị; email vào hàng đợi
      (SMTP giả, kiểm bảng hàng đợi bằng đếm, không đọc nội dung khách). **Song song:** gửi N yêu cầu đồng thời vào hạng vé
      còn M < N chỗ: đúng M chỗ thành công, tổng không vượt M, các yêu cầu còn lại nhận thông báo hết chỗ. Nếu
      `ConcurrencyTests.cs` chưa có ca tương đương ở tầng Ticketing, thêm ca đó trước (thất bại → đạt).
- [ ] Test `consult.spec`: form hợp lệ lưu và có bản ghi; thiếu trường, email sai bị chặn; chống spam đã có vẫn chặn; tắt
      JavaScript vẫn gửi được. `lists.spec`: lọc, phân trang, không kết quả ở sự kiện/tin/thư viện.
- [ ] Phần chỉ kiểm tay: Backoffice (tạo/sửa/xuất bản sự kiện, tin, album, không gian), đăng nhập `/quan-ly-ve` theo quyền,
      sự kiện qua ngày tự thành "Đã tổ chức" và đếm ngược biến mất (dùng sự kiện demo đã qua). Ghi từng bước và kết quả.
      Ghi vào database dev ngoài bộ demo: xem trước, báo, chờ đồng ý.
- [ ] Chạy lại `check-redirects.mjs`, `check-seo.mjs` trên website; ghi kết quả vào ma trận.
- [ ] Chạy `npm run test:e2e`; điền kết quả/bằng chứng vào ma trận (Đạt/Không đạt/Chưa kiểm tra); lỗi _Chặn phát hành_ sửa
      mỗi lỗi một commit có test; còn lại vào sổ tồn đọng (Task 8).
- [ ] `npm run check`; commit: `P10-T01: ma tran chuc nang va kiem thu e2e`. Cập nhật nhật ký/checklist (T01 không "Hoàn thành"
      nếu còn dòng Không đạt/Chưa kiểm tra vì nội dung hoặc thiết bị).

### Task 6 (P10-T03): Hiệu năng

**Files:** tạo `scripts/run-lighthouse.mjs`, `scripts/run-lighthouse.test.mjs`, `tests/e2e/inp.spec.mjs`,
`docs/phase-10/kiem-tra-hieu-nang.md`; sửa mã/CSS/view theo kết quả đo.

**Interfaces:**

- Consumes: `assertLocalTarget`; danh sách trang chính từ sitemap (Trang chủ, danh sách và chi tiết sự kiện, tin tức và bài,
  thư viện và album, Không gian & Dịch vụ, Liên hệ, bước đặt chỗ; hai ngôn ngữ cho Trang chủ và Chi tiết sự kiện).
- Produces: `median(values: number[]): number` và `evaluate(metrics, thresholds): { pass: boolean, failures: string[] }` trong
  `run-lighthouse.mjs`, ngưỡng: performance ≥ 90, LCP ≤ 2500 ms, CLS ≤ 0,1, TBT ghi nhận làm đại diện INP; INP đo ở
  `inp.spec.mjs` ≤ 200 ms.

- [ ] Test `median` (lẻ/chẵn/một phần tử) và `evaluate` (đúng ngưỡng biên: 90 đạt, 89 không; LCP 2500 đạt, 2501 không; CLS
      0,1 đạt, 0,11 không); thất bại → cài → đạt.
- [ ] Cài `run-lighthouse.mjs`: chạy Lighthouse CLI (mobile mặc định, Chrome có sẵn) 3 lần mỗi trang, lấy trung vị, lưu JSON
      vào `artifacts/phase-10/lighthouse/`, in bảng và thoát mã khác 0 nếu có trang không đạt.
- [ ] `inp.spec.mjs`: `PerformanceObserver` kiểu `event` trên tương tác chính (mở menu, đổi ngôn ngữ, mở lightbox, chọn hạng
      vé); ghi giá trị lớn nhất.
- [ ] Chạy với website bản Release (`rrent`), ghi cấu hình máy và phiên bản Chrome; lập bảng **trước**.
- [ ] Tối ưu theo bảng, mỗi thay đổi đo trước/sau và một commit: ảnh LCP không lazy + `fetchpriority`, `srcset`/kích thước
      ảnh, `font-display`/preload, nén và cache header, cache ảnh đã cắt. Đổi mã dựng ảnh phải có test.
- [ ] Trang không đạt do ngoài phạm vi (ảnh thật, hạ tầng): ghi tồn đọng (_Chờ công ty_/_Phải sửa trước công bố_), không hạ
      ngưỡng. Biên bản nêu khác biệt dev (không CDN, LocalDB, HTTP/1.1) và chuyển đo lại sang Phase 11.
- [ ] `npm run check`; commit: `P10-T03: do va toi uu hieu nang`. Cập nhật nhật ký/checklist.

### Task 7 (P10-T02): Responsive, trình duyệt, truy cập

**Files:** tạo `tests/e2e/responsive.spec.mjs`, `tests/e2e/a11y.spec.mjs`, `scripts/check-a11y.mjs`,
`scripts/check-a11y.test.mjs`, `docs/phase-10/kiem-tra-responsive-trinh-duyet.md`, `docs/phase-10/kiem-tra-truy-cap.md`,
`docs/phase-10/danh-sach-thu-tay.md`; sửa CSS/view theo lỗi.

**Interfaces:**

- Produces: `summarizeViolations(results: AxeResults[]): { blocking: Violation[], other: Violation[] }` trong
  `check-a11y.mjs` — `blocking` là mức `serious`/`critical`; `other` là phần còn lại.

- [ ] Test `summarizeViolations` với dữ liệu giả: hai mức `critical`/`serious` vào `blocking`, `moderate`/`minor` vào `other`;
      danh sách rỗng trả hai mảng rỗng. Thất bại → cài → đạt.
- [ ] `responsive.spec`: với 360, 390, 768, 1024, 1440, 1920 px × trang chính × `/vi`, `/en` × `chromium`, `firefox`,
      `webkit` (và `msedge` ở một số kích thước): không cuộn ngang (`scrollWidth ≤ clientWidth`), menu/form/lưới thư viện/
      lightbox/đặt chỗ dùng được; zoom 200% (viewport tương đương 640 px ở 1280) không mất chức năng. Chụp ảnh vào
      `artifacts/phase-10/screens/` (ngoài Git).
- [ ] `a11y.spec` + `check-a11y.mjs`: quét `axe-core` (thẻ `wcag2a`, `wcag2aa`, `wcag21aa`, `wcag22aa`) trên trang chính và
      trạng thái tương tác (menu mở, lightbox, form lỗi, bước đặt chỗ); sửa mọi lỗi `blocking`; còn lại vào sổ tồn đọng.
- [ ] Kiểm tay có ghi bước: thứ tự Tab, focus nhìn thấy, tương phản trên nền tối, `prefers-reduced-motion`, vùng chạm ≥ 24×24
      (2.5.8), mục tiêu không bị che khi focus (2.4.11).
- [ ] `danh-sach-thu-tay.md`: Safari macOS/iOS, vuốt ảnh trên điện thoại thật, NVDA/VoiceOver, kèm cột kết quả để người dùng
      hoặc công ty điền; mọi dòng "Chưa kiểm tra" nếu không có thiết bị.
- [ ] `npm run check`; commit: `P10-T02: kiem tra responsive, trinh duyet va truy cap`. Cập nhật nhật ký/checklist.

### Task 8 (P10-T06): Nghiệm thu và release candidate

**Files:** tạo `docs/phase-10/ton-dong.md`, `docs/phase-10/bien-ban-nghiem-thu.md`, `docs/van-hanh/ghi-chu-phat-hanh.md`.

- [ ] Đọc mẫu ghi chú phát hành ở `C:\asp\redriver-website\docs\van-hanh` (chỉ đọc); soạn `ghi-chu-phat-hanh.md` cho dự án này
      (đổi namespace, ghi nguồn file và commit redriverco vào nhật ký).
- [ ] `ton-dong.md`: gom tồn đọng từ Task 2–7 và báo cáo Phase 9; phân loại _Chặn phát hành_ / _Phải sửa trước công bố_ /
      _Sửa sau_ / _Chờ công ty_; mỗi mục có nguồn, mức độ, đề xuất, task đích (Phase 11 hoặc công ty).
- [ ] `bien-ban-nghiem-thu.md`: bảng đối chiếu từng gạch đầu dòng mục 5.4 → Đạt / Không đạt / Chờ công ty / Chưa kiểm tra, kèm
      đường dẫn bằng chứng (đặc biệt "Không còn nội dung mẫu" = chưa đạt, "HTTPS", "sao lưu"); **ô duyệt của người dùng để trống**.
- [ ] Đóng gói kỹ thuật ngoài Git (`artifacts/phase-10/rc/`): `dotnet publish -c Release` chạy thử `/vi` 200, cùng
      `ticketing-schema.sql` (idempotent), danh sách `uSync/v17`, danh sách **khóa** cấu hình cần đặt ở môi trường (không
      giá trị). Ghi băm và kích thước vào nhật ký.
- [ ] Quét lại mục 5 Review Focus: không có "Đạt" cho mục chưa chạy, không có chuỗi kết nối/dữ liệu khách trong `docs/phase-10`
      (`git grep`).
- [ ] Hỏi người dùng (ở báo cáo): nghiệm thu bản kỹ thuật hay chờ nội dung thật; có tạo tag `rc-1` không; chấp nhận tồn đọng
      nào sang Phase 11.
- [ ] `npm run check`; commit: `P10-T06: ton dong, bien ban nghiem thu va goi release candidate`.

### Task 9: Báo cáo kết thúc phase

**Files:** sửa `NHAT-KY-TRIEN-KHAI.md`.

- [ ] Cập nhật checklist Phase 10 (T01–T05 trạng thái thật; T06 Hoàn thành kỹ thuật — chờ nội dung/duyệt), bảng tổng hợp,
      bộ đếm, mục "Tổng quan mới nhất" (kể cả sửa lại dòng "Chưa làm T03–T07" của Phase 8 nếu còn lệch so với 7/7).
- [ ] Viết "Báo cáo kết thúc Phase 10" theo mẫu: Đã làm, Đạt được, Đã kiểm tra (bảng cách kiểm, kết quả, bằng chứng), Còn
      thiếu, Xem tại, Tiếp theo; nêu rõ phần Chưa kiểm tra và thay đổi so với kế hoạch.
- [ ] `node scripts/check-tracking.mjs`, `npm run check`, `dotnet test`; commit: `P10: bao cao ket thuc phase 10`.
- [ ] Tóm tắt trong chat, **dừng và chờ người dùng duyệt**; không bắt đầu Phase 11.
