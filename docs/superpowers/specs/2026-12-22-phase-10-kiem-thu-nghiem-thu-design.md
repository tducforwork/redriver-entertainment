# Thiết kế Phase 10 — Kiểm thử tổng thể và nghiệm thu

**Ngày:** 22/12/2026. **Trạng thái:** người dùng duyệt hướng thiết kế tóm tắt và việc thêm công cụ kiểm thử 22/12/2026
("Đồng ý"); spec chờ duyệt. **Task:** P10-T01 đến P10-T06.
**Căn cứ:** [kế hoạch website](../../../KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md) mục 4.11 và 5.4,
[kế hoạch Phase 10](../../../KE-HOACH-TRIEN-KHAI.md#phase-10), [báo cáo Phase 9](../../../NHAT-KY-TRIEN-KHAI.md#bao-cao-phase-9),
[quy trình schema](../../van-hanh/quy-trinh-schema.md), [dọn dữ liệu dev](../../van-hanh/don-du-lieu-phat-trien.md).

## 1. Mục đích

Có bằng chứng đo được rằng bản phát hành đạt từng dòng tiêu chuẩn mục 5.4, và biết rõ cái gì chưa đạt, chưa kiểm tra được
hay chờ công ty. Phase này **tìm và ghi lỗi, sửa lỗi nhỏ có test**, không thêm tính năng.

Công ty chưa giao nội dung thật, chính sách đã duyệt, ảnh có quyền dùng và tên miền, nên phase chia hai phần:

| Phần                    | Task          | Kết quả được                                                                      |
| ----------------------- | ------------- | --------------------------------------------------------------------------------- |
| Đo được ngay, trên demo | T01, T02, T03 | Ma trận chức năng, responsive/trình duyệt, hiệu năng đo trên bộ demo ở dev        |
| Hạ tầng và dữ liệu      | T04, T05      | Chất lượng mã, migration trên database trống và có dữ liệu, sao lưu và phục hồi   |
| Chốt                    | T06           | Phân loại tồn đọng, gói release candidate **kỹ thuật**; nghiệm thu chờ người dùng |

Trạng thái cuối phase dự kiến: **Hoàn thành kỹ thuật — chờ nội dung/duyệt** (đúng AGENTS.md). T06 không ghi "Hoàn thành" khi
người dùng chưa nghiệm thu và nội dung thật chưa vào. Kết quả đo trên demo ghi rõ là đo trên demo; phải đo lại nhanh khi có
nội dung thật (Phase 11 hoặc khi công ty giao).

**Không làm:** nội dung thật, triển khai staging/production (Phase 11), tính năng mới (thanh toán, QR, sơ đồ ghế), đổi
baseline 74 task, chạy dọn dữ liệu thật (`clean-dev-data --execute`), sửa redriverco.

**Phải tránh:** báo "đạt" cho mục chưa thử (Safari thật, trình đọc màn hình, điện thoại thật); ghi đè database dev đang
dùng khi diễn tập phục hồi; để dữ liệu khách, bí mật hoặc đơn vé thật vào biên bản; công cụ kiểm thử chạy nhầm vào
Staging/Production; thêm dependency ngoài danh sách đã duyệt.

## 2. Cách làm đã xét

| Cách                                                                                                              | Được                                                               | Mất                                                           |
| ----------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------ | ------------------------------------------------------------- |
| A. Công cụ tự động trong repo (`lighthouse`, `@playwright/test`, `axe-core`) + danh sách thử tay cho phần còn lại | Lặp lại được, có bằng chứng số, chạy lại được khi có nội dung thật | Thêm devDependency, tải trình duyệt Firefox/WebKit ngoài Git  |
| B. Chỉ thử tay, ghi biên bản                                                                                      | Không thêm công cụ                                                 | Không lặp lại, dễ sót, khó chứng minh số đo                   |
| C. Dịch vụ ngoài (BrowserStack, PageSpeed Insights)                                                               | Có Safari thật                                                     | Gửi địa chỉ/website ra ngoài, tốn phí, trái nguyên tắc bí mật |

**Chọn A** (đề xuất; người dùng đồng ý 22/12/2026). Các gói đã được duyệt: `lighthouse`, `@playwright/test`, `axe-core`
(devDependency, gồm Chromium/Firefox/WebKit do Playwright tải về ngoài Git). Gói khác phải hỏi lại. WebKit của Playwright
**không phải Safari**: chỉ dùng để bắt lỗi engine, biên bản ghi rõ "WebKit (Playwright)" và Safari/iPhone thật vẫn là mục
thử tay, "Chưa kiểm tra" nếu không có thiết bị.

## 3. Quy ước chung

- **Môi trường đo:** website development bản **Release** (`dotnet run -c Release`) trên `https://localhost:44397`/cổng đã dùng
  ở Phase 9, database `RedRiverEntDev` (LocalDB). Ghi cấu hình máy (CPU, RAM, phiên bản trình duyệt) vào biên bản, vì số đo
  hiệu năng phụ thuộc máy.
- **Phân loại kết quả:** mỗi dòng ma trận một trong **Đạt / Không đạt / Chưa kiểm tra / Không áp dụng**, kèm bằng chứng
  (lệnh, tệp kết quả, hoặc mô tả bước thử tay). Không dùng "Đạt" khi chưa chạy.
- **Phân loại tồn đọng (T06):** _Chặn phát hành_ (lỗi chức năng, bảo mật, mất dữ liệu, truy cập), _Phải sửa trước công bố_,
  _Sửa sau_, _Chờ công ty_ (nội dung, pháp lý, hạ tầng). Mỗi mục có người chịu trách nhiệm dự kiến và task đích.
- **Sửa lỗi trong phase:** chỉ lỗi _Chặn phát hành_ và lỗi nhỏ đã biết (mục 4.1), mỗi lỗi một commit có test tái hiện. Lỗi
  lớn hơn ghi thành tồn đọng và đề xuất thay đổi phạm vi.
- **Dữ liệu thử:** đơn vé thử, tư vấn thử chỉ ghi vào database dev, dữ liệu giả; biên bản không chứa họ tên, điện thoại,
  email của người thật. Mọi thao tác ghi vào database dev ngoài những gì demo đã có: xem trước, báo, người dùng đồng ý
  ngay trước khi chạy.
- **Công cụ kiểm thử từ chối chạy** nếu địa chỉ đích không phải `localhost`/`127.0.0.1` (khuôn của `clean-dev-data.mjs`),
  trừ khi có cờ ghi rõ và người dùng đồng ý (dùng ở Phase 11, không dùng ở phase này).

## 4. Nội dung từng task

### 4.1. P10-T01 — Ma trận chức năng

Tạo `docs/phase-10/ma-tran-chuc-nang.md`: mỗi dòng gắn với một câu của mục 5.4 hoặc một mục chức năng ở mục 2–3 kế hoạch
website, có cột _Cách kiểm_ (tự động / tay), _Kết quả_, _Bằng chứng_. Nhóm tối thiểu:

| Nhóm                      | Nội dung kiểm                                                                                                                                |
| ------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------- |
| Trang và hai ngôn ngữ     | Mọi trang cố định và động có `/vi`, `/en`; chuyển ngôn ngữ về đúng trang tương ứng; menu, footer, breadcrumb                                 |
| Cập nhật không sửa mã     | Biên tập viên tạo/sửa/xuất bản sự kiện, tin, album, không gian qua Backoffice; thay đổi hiện ra không cần triển khai                         |
| Trạng thái sự kiện        | Sự kiện qua ngày tự thành "Đã tổ chức"; đếm ngược không hiện khi đã qua; sắp tới/đang mở/hết vé/đóng đúng theo dữ liệu                       |
| Đặt chỗ                   | Luồng đủ bước; kiểm tra đầu vào; không bán vượt số lượng khi đặt **đồng thời** (nhiều yêu cầu song song); email xác nhận (SMTP giả); lưu đơn |
| Quản lý vé `/quan-ly-ve`  | Đăng nhập theo quyền, xem/lọc/đổi trạng thái đơn, không lộ dữ liệu cho người không có quyền                                                  |
| Tư vấn                    | Form hợp lệ/không hợp lệ, chống spam đã có, lưu bản ghi, hàng đợi thư, xem trong mục Tư vấn ở Backoffice                                     |
| Tìm kiếm, lọc, phân trang | Danh sách sự kiện/tin/thư viện: lọc, phân trang, không kết quả                                                                               |
| 404, 410, chuyển URL      | Trang 404 hai ngôn ngữ; `check-redirects` đạt lại                                                                                            |
| SEO                       | `check-seo` đạt lại; robots chặn ngoài Production                                                                                            |
| Chạy lại không JS         | Trang đọc được và form gửi được khi tắt script (đã ghi tồn ở các phase trước)                                                                |

**Cách làm:** tự động hóa ở mức hợp lý bằng Playwright (luồng đặt chỗ, tư vấn, chuyển ngôn ngữ, đặt đồng thời), kiểm tay
phần Backoffice. Bộ test Playwright nằm ở `tests/e2e/` (tách khỏi `npm run check` mặc định vì cần website chạy; có lệnh
`npm run test:e2e` riêng và hướng dẫn trong `docs/van-hanh`). Đặt đồng thời kiểm cả bằng test tích hợp phía Ticketing nếu
đã có (xem `TicketingConcurrency` của Phase 8) và bổ sung nếu thiếu.

**Lỗi đã biết, sửa trong T01:** thẻ sự kiện ở danh sách, trang chủ và trang không gian hiện "Sắp mở bán" dù trang chi tiết
"Đang mở đặt chỗ" (Phase 8/9): đưa trạng thái bán từ `TicketCatalog` vào bốn nơi dựng thẻ, có test. Nếu phạm vi sửa lớn hơn
ước tính (đổi hợp đồng giữa Ticketing và Web), dừng, ghi tồn đọng và hỏi người dùng.

### 4.2. P10-T02 — Responsive, trình duyệt, truy cập

- **Kích thước:** 360, 390, 768, 1024, 1440, 1920 px; kiểm tra không cuộn ngang, không cắt chữ, menu, form, lưới thư viện,
  trang sự kiện và đặt chỗ dùng được. Zoom 200% (tương đương viewport 640×… ở 1280 px) không mất chức năng.
- **Trình duyệt tự động (Playwright):** Chromium (Chrome/Edge dùng kênh `chrome`/`msedge` có sẵn), Firefox, WebKit. Chụp màn
  hình theo ma trận kích thước × trang chính × hai ngôn ngữ, lưu **ngoài Git** (`artifacts/phase-10/`, đã có thư mục
  `artifacts`; kiểm tra `.gitignore`), biên bản chỉ ghi số lượng và lỗi.
- **WCAG 2.2 AA:** quét `axe-core` trên các trang chính (và trạng thái có tương tác: menu mở, lightbox, form lỗi, bước đặt
  chỗ); sửa lỗi _Chặn phát hành_; còn lại ghi tồn đọng. Kiểm tay thứ tự Tab, focus nhìn thấy, tương phản trên nền tối,
  `prefers-reduced-motion`, kích thước vùng chạm 24×24 (tiêu chí 2.5.8), mục tiêu không bị che (2.4.11).
- **Chỉ làm tay được, ghi "Chưa kiểm tra" nếu không có điều kiện:** Safari macOS/iOS thật, vuốt ảnh trên điện thoại thật,
  trình đọc màn hình (NVDA trên Windows nếu người dùng có; VoiceOver cần thiết bị Apple). Phase tạo **danh sách thử tay** ở
  `docs/phase-10/danh-sach-thu-tay.md` để người dùng hoặc công ty chạy, kèm cột kết quả để điền.
- **Đầu ra:** `docs/phase-10/kiem-tra-responsive-trinh-duyet.md`, `docs/phase-10/kiem-tra-truy-cap.md`.

### 4.3. P10-T03 — Hiệu năng

- Chạy `lighthouse` (CLI, preset mobile mặc định) với Chrome có sẵn, bản Release, **không bật** debug/logging nặng; mỗi trang
  chạy 3 lần, lấy **trung vị**. Trang chính: Trang chủ, Danh sách và Chi tiết sự kiện, Tin tức (danh sách và bài), Thư viện
  ảnh (danh sách và album), Không gian & Dịch vụ, Liên hệ, bước đặt chỗ; cả `/vi` và `/en` cho Trang chủ và Chi tiết sự kiện.
- **Ngưỡng:** Performance ≥ 90 trên trang chính; LCP ≤ 2,5 giây; CLS ≤ 0,1; INP ≤ 200 ms. Lighthouse không đo INP trực
  tiếp: đo **TBT** làm đại diện và đo INP bằng Playwright (`PerformanceObserver` kiểu `event`) trên tương tác chính (mở menu,
  chọn ngôn ngữ, mở lightbox, chọn hạng vé). Ghi rõ phương pháp.
- **Tối ưu có phạm vi:** ảnh (kích thước, `srcset`, `loading`, định dạng, ảnh LCP không lazy, `fetchpriority`), font
  (`font-display`, preload), CSS/JS (đã đóng gói bằng `build:assets:prod`; kiểm tra nén và cache header), Umbraco/ImageSharp
  (cache ảnh đã cắt). Mỗi thay đổi: đo trước/sau, một commit, có test nếu đổi mã dựng ảnh.
- **Lưu ý đo lường:** ở dev, ảnh demo là ảnh cũ đã nén (Phase 9); số đo với ảnh thật có thể khác. LocalDB, không CDN, không
  HTTP/2 như production. Biên bản ghi các khác biệt này và **không** suy ra số production từ số đo dev. Mục "đo lại trên
  staging/production" chuyển sang Phase 11 (P11).
- **Đầu ra:** `docs/phase-10/kiem-tra-hieu-nang.md` (bảng trước/sau), báo cáo JSON Lighthouse **ngoài Git** (`artifacts/`).
- Nếu trang không đạt do nguyên nhân ngoài phạm vi (ví dụ chờ ảnh thật): ghi _Chờ công ty_ hoặc _Phải sửa trước công bố_, không
  hạ ngưỡng.

### 4.4. P10-T04 — Chất lượng mã và migration

- **Chạy sạch:** `dotnet build -c Release` (0 cảnh báo như baseline), `dotnet test`, `npm run check`, `dotnet format`
  kiểm tra, `node --test scripts/*.test.mjs`, `check-usync`, `check-tracking`; ghi số test so với mốc Phase 9 (Core 279,
  Ticketing 160, script 150). Số test giảm là lỗi phải giải thích.
- **Rà thủ công có phạm vi:** quét bí mật trong Git (`git grep` mẫu khóa/chuỗi kết nối/mật khẩu; kiểm `appsettings*.json`,
  `web.config`, thư mục `uSync` không chứa bí mật), `npm audit`/`dotnet list package --vulnerable` (ghi kết quả, không tự
  nâng phiên bản lớn), kiểm tra tiêu đề bảo mật (CSP/HSTS/`X-Content-Type-Options`...) ở mức cấu hình hiện có.
- **Migration, hai kịch bản trên LocalDB, mỗi kịch bản một database tạm đặt tên rõ (`RedRiverEntMigEmpty`,
  `RedRiverEntMigData`) và xóa sau khi xong:**
  1. **Database trống:** khởi động website mới từ đầu (Umbraco installer không người dùng + `EntertainmentMigrationPlan` +
     EF Core `ticketing`), kiểm tra schema đủ, nhóm quyền, ngôn ngữ, `__EFMigrationsHistory`, uSync nhập đúng; `/vi` trả 200.
  2. **Database có dữ liệu:** khôi phục bản sao của `RedRiverEntDev` (đã có demo, đơn thử) sang tên tạm rồi chạy bản mới;
     dữ liệu đơn, hạng vé, tư vấn, nội dung còn nguyên (đối chiếu số dòng và tổng kiểm tra trước/sau, **không in dữ liệu
     khách**); chạy lại lần hai không đổi gì (idempotent).
  3. **Script idempotent** `dotnet ef migrations script --idempotent` áp lên database trống và database có dữ liệu cho cùng
     kết quả schema; migration đặt vé không đụng `dbo.rrEmailOutbox` (đã có test).
- Chuỗi kết nối chỉ đọc từ cấu hình hiện có/biến môi trường; **không** in ra log hay biên bản. Script mới (nếu cần) ở
  `scripts/` có chế độ xem trước và chặn tên database không thuộc danh sách tạm.
- **Đầu ra:** `docs/phase-10/kiem-tra-chat-luong-ma-migration.md`.

### 4.5. P10-T05 — Sao lưu và phục hồi

- **Phạm vi:** database (Umbraco + `ticketing`, gồm đơn vé) và Media (thư mục `wwwroot/media` hoặc nơi cấu hình), cộng
  `uSync` không cần (đã trong Git).
- **Diễn tập (LocalDB, một bản sao):** `BACKUP DATABASE ... WITH CHECKSUM` → `RESTORE VERIFYONLY` → `RESTORE` sang tên tạm
  (`RedRiverEntDev_Restore`, **không ghi đè** database đang dùng) → khởi động website trỏ vào bản phục hồi → so sánh số dòng
  và đơn vé mẫu → kiểm tra Media (đếm tệp, tổng kiểm tra mẫu) sau khi giải nén bản lưu Media sang thư mục tạm. Ghi **thời
  gian từng bước và tổng** (giây), kích thước bản lưu. Thời gian trên LocalDB và máy dev chỉ là **tham chiếu**, không phải
  RTO production; Phase 11 diễn tập lại trên hạ tầng thật.
- **Quy trình ghi lại:** `docs/van-hanh/sao-luu-phuc-hoi.md` (lệnh, thứ tự, cách kiểm tra, phương án quay lại bản trước,
  tần suất đề xuất, nơi lưu chờ DL hạ tầng). Phần cần quyết định của công ty (nơi lưu, thời hạn giữ, ai chịu trách nhiệm)
  ghi là **chờ công ty**.
- **An toàn:** tệp `.bak` và bản sao Media nằm ngoài Git (`artifacts/` đã bị loại hoặc thư mục tạm của scratchpad), xóa sau
  khi diễn tập hoặc ghi rõ nơi giữ; không đưa vào commit; biên bản không chứa dữ liệu khách.
- **Đầu ra:** `docs/phase-10/dien-tap-sao-luu-phuc-hoi.md`.

### 4.6. P10-T06 — Nghiệm thu và release candidate

- **Bảng đối chiếu mục 5.4:** từng gạch đầu dòng → Đạt / Không đạt / Chưa đạt do chờ công ty / Chưa kiểm tra, kèm đường dẫn
  bằng chứng (từ T01–T05 và Phase 9). Dự kiến: "Không còn nội dung mẫu hoặc dữ liệu chưa xác nhận" **chưa đạt** (còn demo,
  chính sách nháp), "URL cũ", "HTTPS hợp lệ và tự gia hạn" (Phase 11), "sao lưu và quay lại" đạt một phần ở dev.
- **Sổ tồn đọng:** `docs/phase-10/ton-dong.md` phân loại như mục 3, mỗi mục có nguồn, mức độ, đề xuất, task đích (Phase 11
  hoặc công ty).
- **Release candidate kỹ thuật:** nhánh/tag do người dùng quyết (đề xuất tag `rc-1` trên commit cuối của nhánh `phase-10`
  **sau khi người dùng đồng ý**, không tự tạo/đẩy tag); gói đóng gói: bản `dotnet publish -c Release` chạy thử được, cùng
  `ticketing-schema.sql` idempotent, danh sách `uSync/v17`, danh sách cấu hình cần đặt ở môi trường (khóa, không giá trị),
  ghi chú phát hành `docs/van-hanh/ghi-chu-phat-hanh.md` (theo mẫu redriverco, đọc ở
  `C:\asp\redriver-website\docs\van-hanh`; không chạy script của redriverco). Gói nằm ngoài Git; nhật ký ghi băm (hash) và
  kích thước.
- **Nghiệm thu:** biên bản `docs/phase-10/bien-ban-nghiem-thu.md` gồm phạm vi đã/chưa đạt, danh sách tồn đọng, **ô ký/duyệt
  của người dùng** để trống. Người dùng duyệt ở chat; Phase 10 chỉ chuyển "Hoàn thành" khi người dùng nghiệm thu **và**
  tồn đọng _Chặn phát hành_ đã hết. Trạng thái dự kiến: Hoàn thành kỹ thuật — chờ nội dung/duyệt.
- **Quyết định cần người dùng ở cuối phase:** nghiệm thu bản kỹ thuật hay chờ nội dung thật mới nghiệm thu; có tạo tag `rc-1`
  không; chấp nhận tồn đọng nào sang Phase 11.

## 5. Công cụ và thay đổi cấu trúc dự kiến

- `package.json`: devDependency `lighthouse`, `@playwright/test`, `axe-core`; lệnh `test:e2e`, `perf:lighthouse`,
  `check:a11y`. **Không** đưa vào `npm run check` mặc định (cần website chạy); `npm run check` chỉ kiểm tra rằng các script
  tồn tại, đúng cú pháp và test thuần của script chạy được.
- `tests/e2e/` (Playwright config, kiểm thử, tiện ích), `scripts/run-lighthouse.mjs`, `scripts/check-a11y.mjs`, mỗi cái có
  `node --test` cho phần logic thuần (đọc kết quả, ngưỡng, từ chối địa chỉ không an toàn).
- Cài trình duyệt Playwright (`npx playwright install chromium firefox webkit`) tải tệp lớn ngoài Git: **thông báo trước khi
  chạy**, ghi dung lượng vào nhật ký.
- `.gitignore`: `artifacts/phase-10/`, `test-results/`, `playwright-report/`, `*.bak` nếu chưa có.
- CI (`.github/workflows/build.yml`): không thêm bước chạy e2e/Lighthouse ở phase này (cần website + DB); ghi là đề xuất cho
  Phase 11.
- Tài liệu vận hành: `docs/van-hanh/chay-kiem-thu.md` (cách chạy e2e, Lighthouse, a11y ở máy local).

## 6. Ràng buộc chung

- Nhánh `phase-10`, tách từ `phase-9` (chưa gộp vào `main`; người dùng quyết thứ tự gộp). Không sửa redriverco.
- Mỗi thay đổi mã đi kèm test; kiểm tra tương ứng trước mỗi commit (`dotnet test`, `npm run check`, `node --test`).
- Không in/ghi bí mật, dữ liệu khách, token, SMTP, `web.config` máy chủ vào repo, log, nhật ký, bằng chứng.
- Ghi vào database dev ngoài phạm vi đã nêu, ghi đè database/ảnh/đơn vé: xem trước, báo kết quả, người dùng đồng ý ngay trước
  khi chạy thật (CLAUDE.md).
- Format mục 4.11; `node scripts/check-tracking.mjs` sau mỗi lần cập nhật theo dõi; ghi giờ Việt Nam.
- Dừng khi xong phase, báo cáo theo mẫu (Đã làm, Đạt được, Đã kiểm tra, Còn thiếu, Xem tại, Tiếp theo), chờ duyệt.

## 7. Tiêu chí xong Phase 10 (đối chiếu kế hoạch)

| Tiêu chí kế hoạch                            | Dự kiến                                                                                                                           |
| -------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------- |
| Ma trận chức năng chạy, gồm đặt vé và tư vấn | **Đạt trên demo**; phần Backoffice kiểm tay                                                                                       |
| Responsive/trình duyệt, WCAG 2.2 AA          | **Đạt một phần**: Chromium/Firefox/WebKit tự động; Safari, điện thoại, trình đọc màn hình ghi Chưa kiểm tra nếu không có thiết bị |
| Lighthouse mobile ≥ 90, LCP/CLS/INP          | **Đo và tối ưu trên dev**; số production đo lại ở Phase 11                                                                        |
| Format/check, test, migration                | **Đạt** nếu hai kịch bản migration và bộ test đạt                                                                                 |
| Sao lưu và phục hồi, ghi thời gian           | **Đạt ở dev** (tham chiếu); diễn tập hạ tầng thật ở Phase 11                                                                      |
| Nghiệm thu, release candidate                | Gói kỹ thuật và biên bản; **chờ người dùng nghiệm thu và nội dung thật**                                                          |

## 8. Để người thực hiện quyết (sẽ ghi là lựa chọn trong nhật ký)

Cấu trúc thư mục `tests/e2e`; cách tạo database tạm cho migration; số lần chạy Lighthouse và trang nằm trong "trang chính";
mẫu biên bản; công cụ nén Media khi diễn tập sao lưu (ưu tiên `Compress-Archive` có sẵn); tên tag nếu người dùng đồng ý
tạo.
