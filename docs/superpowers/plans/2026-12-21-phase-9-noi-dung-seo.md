# Phase 9 — Nội dung thật, SEO và chuyển dữ liệu: Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (hoặc subagent-driven-development) để thực
> hiện từng task. Các bước dùng checkbox (`- [ ]`).

**Goal:** Hoàn thiện hạ tầng SEO, chuyển URL cũ, công cụ dọn và kiểm tra trước phát hành; dựng bộ demo giống thật ở
development và bản nháp chính sách để người dùng duyệt giao diện trong lúc chờ nội dung thật.

**Architecture:** Quy tắc thuần (bảng chuyển URL, dựng JSON-LD, dựng URL canonical/hreflang) ở `Core`, có unit test, không
Umbraco. `Web` chứa middleware chuyển hướng, endpoint `sitemap.xml`/`robots.txt`, partial `SeoHead`. Nội dung demo và công
cụ dọn là script Node dùng Management API (khuôn của `scripts/seed-noi-dung.mjs`), khóa node xác định, có `--preview`.

**Tech Stack:** .NET 10, Umbraco 17.8.2, xUnit, Razor, Node (`node --test`), PowerShell 7.

**Spec:** `docs/superpowers/specs/2026-12-21-phase-9-noi-dung-seo-design.md`

## Global Constraints

- Nhánh `phase-9` (từ `phase-8`). Không sửa redriverco. Chép từ redriverco thì ghi file và commit nguồn vào nhật ký.
- Không in/ghi bí mật, dữ liệu khách, token, SMTP vào repo, log, nhật ký.
- Ghi vào database dev, tải ảnh, xóa dữ liệu: chạy `--preview`, báo kết quả, **người dùng đồng ý trong chat ngay trước**
  khi chạy thật. Không sửa `DeploymentPolicy` và hành vi chặn lập chỉ mục ở môi trường không phải Production.
- Ảnh cũ chỉ đọc từ `C:\asp\redriver-entertainment-du-lieu-cu`, không đưa vào Git.
- Format mục 4.11; trước mỗi commit có mã: `dotnet test`, `npm run check`, `node --test scripts/*.test.mjs`.
- Sau mỗi nhóm việc: cập nhật checklist Phase 9, bảng tổng hợp, nhật ký; chạy `node scripts/check-tracking.mjs`.
- Không đánh dấu T01–T03 "Hoàn thành"; dùng "Hoàn thành kỹ thuật — chờ nội dung/duyệt".

## Review Focus

1. Mọi dòng bảng Phase 0 cho đúng mã và `Location`; `/login` 410; không chuyển nhầm `/vi`, `/en`, `/umbraco`, `/quan-ly-ve`.
2. Môi trường không phải Production vẫn `noindex` và `robots.txt` chặn hết; canonical không suy từ `Host`.
3. JSON-LD hợp lệ, không có `offers` khi không bán vé hoặc giá chưa có, không có dữ liệu chưa xác nhận.
4. Công cụ xóa mặc định xem trước, chặn Staging/Production, xóa theo khóa xác định.
5. Bộ demo không để chữ "MẪU" trên trang nhưng nhận diện được qua manifest; chưa có gì đưa vào Git ngoài script và tài liệu.

## Thứ tự

T05 → T04 → T06 (công cụ) → T02 → T01 → T03. Lý do: T05/T04 không cần nội dung mới và là phần hoàn chỉnh; T02 chuẩn bị ảnh cho
T01; T03 sau cùng vì chỉ là bản nháp.

---

### Task 0: Bắt đầu phase

- [ ] Ghi vào `NHAT-KY-TRIEN-KHAI.md` mục Phase 9 "Bắt đầu" (giờ Việt Nam), trạng thái phase "Đang thực hiện", task "Chưa
      làm"; cập nhật bảng tổng hợp; `node scripts/check-tracking.mjs`.
- [ ] Rà phụ thuộc Phase 5, 6, 7, 8: đều đã duyệt/đã đẩy (nhật ký). Chạy `dotnet build` và `dotnet test` làm mốc ban đầu; ghi
      kết quả (số test) vào nhật ký.
- [ ] Commit spec, plan, nhật ký: `P09: dac ta va ke hoach phase 9`.

### Task 1 (P09-T05): Chuyển URL cũ

**Files:** tạo `src/RedRiver.Entertainment.Core/Site/LegacyRedirects.cs`, `src/RedRiver.Entertainment.Web/Site/LegacyRedirectMiddleware.cs`
(+ đăng ký ở `Program.cs` trước `UseUmbraco`), `tests/RedRiver.Entertainment.Core.Tests/LegacyRedirectsTests.cs`,
`scripts/check-redirects.mjs`, `scripts/check-redirects.test.mjs`.

- [ ] Đọc bảng ở `docs/phase-0/chuyen-url-va-du-lieu-cho.md` và `url-cu.txt`; xem cách `Core` tổ chức mã (`Site/`) và
      `NotFoundContentFinder` để không xung đột với 404.
- [ ] Viết test thất bại: mỗi dòng bảng (theo dữ liệu hằng trong test), hoa/thường, dấu `/` cuối, có chuỗi truy vấn,
      đường dẫn không thuộc bảng (`/vi/about`, `/umbraco`, `/quan-ly-ve`, `/media/x.jpg`) trả "không khớp", `/login` →
      Gone. Chạy xác nhận thất bại.
- [ ] Cài `LegacyRedirects.Resolve(string path)` trả `NotMatched | Redirect(location, 301) | Gone`; chạy test đến đạt.
- [ ] Middleware: chỉ GET/HEAD; 301 với `Location` tương đối `/vi/...`; 410 với trang HTML ngắn có liên kết về `/vi/` và
      `X-Robots-Tag: noindex`; không đọc/ghi log đường dẫn kèm chuỗi truy vấn.
- [ ] `scripts/check-redirects.mjs`: tham số địa chỉ website và `--url-list`; đọc bảng từ cùng nguồn dữ liệu với test (không
      chép tay hai nơi: sinh từ tài liệu Phase 0 hoặc từ một tệp JSON dùng chung — chọn và ghi nhật ký); gọi không theo
      chuyển hướng, so mã và `Location`, thêm kiểm tra điểm đến trả 200; thoát mã khác 0 nếu có dòng sai. Test bằng máy chủ
      HTTP giả.
- [ ] Chạy website dev (`preview_start`), chạy `check-redirects.mjs` với `url-cu.txt`; lưu bảng kết quả (không có dữ liệu
      khách) vào `docs/phase-9/kiem-tra-chuyen-url.md`. Nếu đích `/vi/spaces/bar` hay `/vi/spaces/vip-rooms` chưa xuất bản
      ở dev thì ghi rõ và kiểm lại sau Task 5.
- [ ] Format, `dotnet test`, `node --test`, commit: `P09-T05: chuyen URL cu`.

### Task 2 (P09-T04): SEO

**Files:** sửa `Views/Partials/Layout/SeoHead.cshtml`, `Site/SiteContext.cs`; tạo `Core/Site/Seo/` (dựng canonical, hreflang,
JSON-LD), `Web/Site/SitemapEndpoint.cs`, `Web/Site/RobotsEndpoint.cs` (hoặc sửa `Program.cs`), test ở `Core.Tests`,
`scripts/check-seo.mjs`.

- [ ] Rà `SeoHead.cshtml`, `layout.cshtml`, `SiteContext`, `LanguageSwitch`, `ICompSeo`, các `*PageView`; liệt kê cái
      đã có/thiếu vào nhật ký. Xác định khóa cấu hình tên miền gốc (`PublicBaseUrl` hiện thuộc phần đặt vé: nếu dùng chung
      thì đặt lại tên/nhóm cho rõ nghĩa mà không phá cấu hình hiện có, hoặc thêm `Seo:PublicBaseUrl`).
- [ ] Test thất bại cho dựng URL tuyệt đối từ đường dẫn tương đối và cấu hình (không dùng `Host`); cặp hreflang vi/en
      và `x-default`; thiếu bản dịch thì không phát hreflang cho ngôn ngữ đó.
- [ ] Test thất bại cho từng loại JSON-LD: `Organization`, `BreadcrumbList`, `Article`, `Event` (kể cả: không bán vé → không có
      `offers`; giá 0 vẫn có `offers` hợp lệ khi sự kiện miễn phí đặt chỗ; hết vé → `SoldOut`; ngày có múi giờ +07:00).
      Tuần tự hóa bằng `System.Text.Json`, không nối chuỗi tay; escape `</script>`.
- [ ] Cài phần thuần; nối vào `SeoHead.cshtml` (canonical, hreflang, Open Graph, Twitter Card, ảnh chia sẻ theo thứ tự ưu tiên
      của spec mục 5) và khối JSON-LD theo loại trang. Giữ nguyên `robots` noindex cho 404 và `seoNoIndex`.
- [ ] `sitemap.xml`: duyệt cây đã xuất bản hai ngôn ngữ, loại `seoNoIndex`/trang xác nhận/tìm kiếm; `lastmod` từ ngày cập
      nhật; kèm `xhtml:link`. Test thuần cho phần chọn trang và dựng XML.
- [ ] `robots.txt`: Production = cho phép, chặn `/umbraco`, `/quan-ly-ve`, trang xác nhận đơn, có `Sitemap:`; môi trường khác
      giữ hành vi hiện tại. Test cho hai nhánh.
- [ ] `scripts/check-seo.mjs`: với địa chỉ website, kiểm tra mỗi trang trong sitemap có `<title>`, `description`, canonical
      trỏ về chính nó, hreflang đối xứng, `og:image` trả 200, JSON-LD phân tích được và đúng loại; báo bảng đạt/không đạt.
      Test bằng máy chủ giả.
- [ ] Chạy trên website dev (môi trường Development: vẫn `noindex` và `Disallow: /`; xác nhận), lưu kết quả vào
      `docs/phase-9/kiem-tra-seo.md`. Ghi rõ: kiểm tra Production (cho phép lập chỉ mục) chỉ làm được bằng test/cấu hình
      giả vì chưa có môi trường Production.
- [ ] Format, test đầy đủ, commit: `P09-T04: thiet lap SEO`.

### Task 3 (P09-T06, công cụ): Dọn dữ liệu và kiểm tra trước phát hành

**Files:** tạo `scripts/demo-manifest.mjs` (danh sách khóa demo, dùng chung), `scripts/clean-dev-data.mjs` (+ `.test.mjs`),
`scripts/check-release-content.mjs` (+ `.test.mjs`), `docs/van-hanh/don-du-lieu-phat-trien.md`.

- [ ] Khảo sát cái cần dọn: node `MẪU`/`SAMPLE` của `seed-noi-dung.mjs`, đơn/hạng vé thử (`docs/phase-8`), tư vấn thử
      (Phase 7), tài khoản Backoffice thử (đọc nhật ký Phase 7, 8: tên, không mật khẩu). Ghi danh sách vào tài liệu vận hành,
      không kèm dữ liệu khách.
- [ ] Test thất bại cho `clean-dev-data`: mặc định chỉ xem trước (không gọi API ghi); `--execute` bị từ chối trên địa chỉ
      không phải `localhost`/môi trường không phải Development; xóa theo khóa trong manifest; có bước xác nhận cuối; ghi nhật
      ký kết quả không chứa dữ liệu khách. Sau đó cài.
- [ ] Phần xóa dữ liệu vé/tư vấn thử qua SQL: dùng `sqlcmd`/chuỗi kết nối từ cấu hình dev; chỉ xóa theo khóa đã đánh dấu; chạy
      trong giao dịch; có `--preview` hiện số dòng. Không đọc/ghi chuỗi kết nối ra log.
- [ ] Test thất bại cho `check-release-content` (đầu vào giả): còn khóa demo → fail; còn chữ MẪU/SAMPLE/"Demo — chưa xác nhận" →
      fail; ảnh thiếu alt → fail; trường chờ điền chưa điền → fail; sạch → pass. Cài.
- [ ] **Không chạy `--execute` ở phase này.** Chạy `--preview` trên dev để lấy số liệu (sau khi người dùng đồng ý nếu cần
      đọc API), lưu số lượng (không dữ liệu khách) vào nhật ký.
- [ ] Format, test, commit: `P09-T06: cong cu don du lieu va kiem tra truoc phat hanh`.

### Task 4 (P09-T02): Media demo

**Files:** tạo `scripts/prepare-demo-images.ps1` (hoặc `.mjs`), `scripts/demo-images.mjs` (bảng ảnh → tên, chú thích, alt VI/EN,
điểm lấy nét, chủ đề), test cho bảng, tài liệu `docs/phase-9/anh-demo.md`.

- [ ] Đọc `phan-loai-anh-RE-2026-12-03.csv` (cột `lyDo`, `muc`, `trang`); chọn ảnh mức A đủ cho: hero trang chủ, giới thiệu, 4
      không gian, 6 poster sự kiện, 5–6 ảnh bài, 2–3 album. Ghi bảng chọn vào `demo-images.mjs` (tên tệp nguồn, mô tả, alt
      VI/EN ≤ 125 ký tự, caption, điểm lấy nét x/y, nhóm).
- [ ] Test cho bảng: mọi ảnh có alt VI và EN; điểm lấy nét trong [0,1]; tên tệp nguồn tồn tại (bỏ qua nếu không có thư mục dữ liệu cũ,
      để CI không phụ thuộc).
- [ ] Công cụ nén: kiểm tra `System.Drawing`/.NET có sẵn; ưu tiên không thêm gói (nếu cần gói, hỏi người dùng). Nén vào thư
      mục tạm của scratchpad (không vào repo): cạnh dài ≤ 2400 px, JPEG ~82, bỏ EXIF GPS. Báo kích thước trước/sau.
- [ ] Mở rộng script tải ảnh (khuôn `ensureImage` trong `seed-noi-dung.mjs`): thư mục Media `Demo`, đặt alt, caption (nếu
      loại Image có trường), điểm lấy nét theo thuộc tính Image Crop. Kiểm tra trường có thật ở `uSync/v17/MediaTypes/image.config`
      trước; thiếu trường thì dừng và hỏi (không tự thêm loại).
- [ ] Chạy `--preview` (danh sách ảnh sẽ tải, tổng dung lượng); báo người dùng; **chờ đồng ý** trước khi tải thật.
- [ ] Format, test, commit: `P09-T02: anh demo, nen, alt, diem lay net`.

### Task 5 (P09-T01): Nội dung demo

**Files:** tạo `scripts/seed-demo.mjs` (dùng `management-api.mjs`, `blockList`, `nodeId` từ `seed-noi-dung.mjs`; xuất từ module
nếu chưa xuất), `scripts/demo-content/*.mjs` (văn bản VI/EN theo trang), `scripts/seed-demo.test.mjs`, cập nhật
`demo-manifest.mjs`.

- [ ] Viết nội dung VI trước rồi EN cho: trang chủ (hero, giới thiệu, số liệu có `source: "Demo — chưa xác nhận"`), Giới
      thiệu, Không gian & Dịch vụ + 4 không gian (thông số, tiện ích, thư viện, FAQ), Liên hệ (địa điểm tầng 6 Sông Hồng
      Gamuda), ~6 sự kiện (đủ chế độ vé; ngày tương lai, một sự kiện đã qua có album), 5–6 bài tin (ba nhóm; `publishedOn`
      cố định), 2–3 album, đối tác/nghệ sĩ/loại sự kiện. Ghi dữ liệu số là giả định xem bố cục.
- [ ] Test thất bại: khóa node duy nhất và xác định; mỗi trang có đủ trường VI và EN; không có chuỗi "MẪU"/"SAMPLE" trong
      văn bản hiển thị; tên bài/sự kiện không trùng slug; ảnh tham chiếu có trong bảng Task 4; mọi khóa nằm trong manifest.
- [ ] Cài `seed-demo.mjs`: cập nhật node cố định hiện có (khác `seed-noi-dung` là chỉ điền chỗ trống) và tạo node demo mới;
      `--preview` (không ghi), `--publish`, `--replace-samples` (xóa node MẪU theo khóa; chỉ khi có trong `--preview` và người
      dùng đồng ý).
- [ ] Hạng vé demo cho sự kiện "Đặt chỗ trên website": chọn cách (script SQL idempotent hoặc gọi Ticketing), khóa theo
      `ContentKey` demo; thêm vào `demo-manifest`/`clean-dev-data` để dọn được.
- [ ] Chạy `--preview`, báo người dùng số node tạo/sửa/xóa; **chờ đồng ý** rồi chạy thật trên database dev; xuất bản; mở
      từng trang trong trình duyệt (`/vi/...` và `/en/...`, màn hình hẹp, dấu tiếng Việt); chụp ảnh vào `docs/phase-9/`
      (không có dữ liệu khách). Chạy lại `check-redirects.mjs` và `check-seo.mjs` trên nội dung demo.
- [ ] Thử đặt vé trên một sự kiện demo (SMTP giả như Phase 8) để chắc luồng vẫn chạy; đơn thử thuộc nhóm dữ liệu dọn ở T06.
- [ ] Format, test, commit: `P09-T01: bo noi dung demo`.

### Task 6 (P09-T03): Bản nháp chính sách

**Files:** `scripts/demo-content/policies.mjs` (VI/EN), cập nhật `seed-demo.mjs` để điền trang `privacy`, `terms`;
`docs/phase-9/chinh-sach-cho-duyet.md` (danh sách ô chờ công ty).

- [ ] Rà dữ liệu thực tế website thu thập (form tư vấn Phase 7, đơn vé Phase 8, cookie/phân tích thực tế trong mã) để bản nháp
      đúng với hệ thống, không liệt kê thứ không có.
- [ ] Soạn nháp VI rồi EN: bảo mật (gồm dữ liệu đặt vé, ô chờ: pháp nhân DL-03, thời hạn lưu, email liên hệ), điều khoản,
      mục hủy/đổi vé trong điều khoản (ô chờ: hạn, phí). Ô chờ ghi rõ trong văn bản nháp theo kiểu trung tính; thêm vào
      [danh sách dữ liệu chờ](../../phase-0/chuyen-url-va-du-lieu-cho.md) nếu chưa có mã (đặt mã mới DL-xx, không đổi mã cũ).
- [ ] Test: trang `privacy` và `terms` có nội dung VI và EN, `updatedOn` có; `check-release-content` báo các ô chờ.
- [ ] Chạy preview/seed (đồng ý trước), xem trang, ghi vào `docs/phase-9/chinh-sach-cho-duyet.md` những gì công ty phải
      duyệt. Không tuyên bố đã duyệt.
- [ ] Format, test, commit: `P09-T03: ban nhap chinh sach`.

### Task 7: Kiểm thử tổng và báo cáo

- [ ] `dotnet build`, `dotnet test`, `npm run check`, `node --test scripts/*.test.mjs`, `node scripts/check-tracking.mjs`;
      chạy `check-redirects`, `check-seo` trên website dev đang chạy. Ghi kết quả thật (số test, số URL), không ghi "đạt"
      khi chưa chạy.
- [ ] `check-release-content` trên dev: **dự kiến không đạt** (còn demo). Ghi đúng kết quả vào báo cáo.
- [ ] Review nhanh theo Review Focus (code-review nếu người dùng muốn); sửa lỗi tìm thấy.
- [ ] Cập nhật nhật ký: báo cáo kết thúc Phase 9 theo mẫu (Đã làm, Đạt được, Đã kiểm tra, Còn thiếu, Xem tại, Tiếp theo),
      trạng thái "Hoàn thành kỹ thuật — chờ nội dung/duyệt"; bảng tổng hợp; bước tiếp theo (Phase 10 ở phiên riêng; công ty giao
      nội dung thật → chạy `clean-dev-data` rồi nhập nội dung thật rồi `check-release-content`).
- [ ] Format, commit: `P09: bao cao ket thuc phase 9` (Phase 9 chỉ có T01–T06; mục này không phải task mới trong baseline).
- [ ] **Dừng**, tóm tắt trong chat và chờ người dùng duyệt (không tự sang Phase 10).
