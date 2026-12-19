# Phase 4 Giao diện chung và trang mẫu Sự kiện — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Website hai ngôn ngữ có layout giống redriverco, thành phần dùng lại và trang Chi tiết sự kiện chạy từ CMS.

**Architecture:** CSS/TS chép từ bộ mẫu Phase 1, gộp bằng `scripts/build-assets.mjs` có sẵn. Mỗi loại trang có một
template Umbraco dùng chung một layout. Quy tắc hiển thị là hàm thuần trong `Core` có unit test; Web chỉ đọc nội dung,
dựng view model và vẽ.

**Tech Stack:** Umbraco 17.8.2, uSync 17.6.4, .NET theo `global.json`, xUnit, Razor, TypeScript + esbuild, Node 24.

**Spec:** [thiết kế Phase 4](../specs/2026-12-19-phase-4-giao-dien-chung-design.md). Đọc cả hai.

**Nguồn chép:** `docs/phase-1/prototype/src` và `C:\asp\redriver-website` commit `d8fdd6e` (chỉ đọc). Đổi namespace
`RedRiver.Web|Core` thành `RedRiver.Entertainment.Web|Core`; ghi file đã chép vào nhật ký.

## Global Constraints

- `vi-VN` mặc định, `en-US`; URL `/vi`, `/en`. Chữ giao diện lấy từ Dictionary, kể cả `aria-label`, lightbox, đếm ngược.
- Trường trống (hotline, email, địa chỉ, mạng xã hội, liên kết tập đoàn) thì ẩn cả dòng và nút. Không có ghi chú duyệt,
  nhãn “Chờ xác nhận” hay số liệu tự đặt.
- Liên kết nhập tay chỉ xuất ra khi là `http(s)`.
- Giờ sự kiện hiểu là Asia/Bangkok (UTC+07:00); quy tắc nhận `now` làm tham số.
- Chỉ liên kết trang đã xuất bản ở đúng ngôn ngữ và có template.
- uSync không sửa bằng tay: template, Dictionary tạo qua Management API (script một lần để ở scratchpad) rồi để uSync ghi.
  Template chỉ gán cho loại trang trong thư mục `Trang` (`check:usync` chặn loại khác).
- Script chỉ chạy với `https://localhost:<cổng>`; dữ liệu mẫu ghi rõ `MẪU`; không nội dung, media, mật khẩu trong Git.
- Không xóa database khi người dùng chưa đồng ý.
- Format mọi file sửa; cuối mỗi task `./build.ps1` đạt, cập nhật checklist nhật ký, commit trên `phase-4` (không push).

## Review Focus

1. Sự kiện không có giờ mở cửa (Umbraco trả `DateTime` mặc định): không được hiện “00:00” hay năm 0001 (Task 2).
2. Liên kết vé ngoài sửa thành `javascript:…` hoặc bỏ trống sau khi đã xuất bản: không sinh liên kết, khối vé còn nút Liên
   hệ (Task 2).
3. Trang chưa xuất bản bản tiếng Anh: bộ chọn EN về `/en/`, menu EN không liệt kê trang đó (Task 4).
4. Địa điểm, nghệ sĩ, album được chọn đã gỡ xuất bản hoặc bỏ vào thùng rác: phần đó ẩn, trang không lỗi 500 (Task 7).
5. Sự kiện thiếu hết ảnh, tên rất dài, ở 360px: không tràn ngang, banner nền tối (Task 7).

---

### Task 1: Mã giao diện và bộ gộp (P04-T01)

**Files:**

- Create: `src/RedRiver.Entertainment.Web/Frontend/{css,ts,fonts,brand}/**`, `Frontend/tsconfig.json`
- Modify: `scripts/build-assets.mjs` (chép `fonts/`, `brand/` vào `wwwroot/assets`), `scripts/build-assets.test.mjs`,
  `docs/phase-1/nguon-ke-thua.md` (mục “Phase 4”)
- Create: `scripts/frontend-logic.test.mjs`

**Interfaces:**

- Produces: `/assets/site.css`, `/assets/site.js`, `/assets/fonts/*`, `/assets/brand/*`. Hook DOM giữ như bộ mẫu
  (`data-countdown-start`, `data-gallery` + `data-close`, `data-previous`, `data-next`, `data-mega`, `data-preview`).

- [ ] **Step 1:** Thêm test: `buildAssets` sinh `site.css`, `site.js`, `fonts/plusjakartasans.ttf`,
      `brand/redriver-logo-horizontal.png`; `site.css` không chứa `.review-note`. `frontend-logic.test.mjs` lặp ba ca
      `countdownParts` của `prototype-logic.test.mjs` trên bản chép ở `Frontend/ts`.
- [ ] **Step 2:** `node --test scripts/build-assets.test.mjs scripts/frontend-logic.test.mjs` → FAIL (thiếu file).
- [ ] **Step 3:** Chép mã; bỏ `prototype.ts`, `booking.ts`, `contact-prefill.ts`, `css/components/prototype.css`,
      `booking-form.css`; `main.ts` không gọi `initBooking`. Sửa `lightbox.ts`, `drawer.ts`, `mega.ts` chỉ ở chỗ còn chữ
      tiếng Việt cố định: đọc từ `data-*`.
- [ ] **Step 4:** Test ở Step 2 PASS; `npm run check:ts` không lỗi; `./build.ps1` đạt. Commit.

### Task 2: Quy tắc hiển thị trong Core (P04-T03, T04)

**Files:**

- Create: `src/RedRiver.Entertainment.Core/Events/{EventRules,EventDates}.cs`,
  `src/RedRiver.Entertainment.Core/Site/{WebLinks,ContactLinks}.cs`
- Test: `tests/RedRiver.Entertainment.Core.Tests/{EventRulesTests,EventDatesTests,SiteLinksTests}.cs`

**Interfaces — Produces:**

```csharp
namespace RedRiver.Entertainment.Core.Events;
public enum TicketMode { None, Website, External }
public enum NoTicketDisplay { Hidden, FreeEntry, Contact }
public enum TicketBadge { Past, NoTicket, Soon, External }
public enum TicketBlock { Hidden, Ended, FreeEntry, Contact, External }
public sealed record EventInput(DateTimeOffset Start, DateTimeOffset? End, string? TicketMode, string? NoTicketDisplay,
    string? ExternalUrl, bool ShowCountdown);
public sealed record EventState(bool IsPast, TicketBadge Badge, TicketBlock Block, string? TicketUrl,
    DateTimeOffset? CountdownTo);
public static class EventRules
{
    public static DateTimeOffset? Local(DateTime value);   // default → null; còn lại gắn +07:00
    public static EventState Evaluate(EventInput input, DateTimeOffset now);
    public static IReadOnlyList<T> Upcoming<T>(IEnumerable<T> events, Func<T, DateTimeOffset?> start,
        Func<T, DateTimeOffset?> end, DateTimeOffset now, int take = 3);
}
public static class EventDates { public static string Full(DateTimeOffset value, string culture);
                                 public static string Time(DateTimeOffset value, string culture); }

namespace RedRiver.Entertainment.Core.Site;
public static class WebLinks { public static string? Http(string? url); public static string? Phone(string? number); }
public static class ContactLinks { public static string Build(string contactUrl, string need, string? topic); }
```

Chuỗi CMS: chế độ vé `Không bán vé` / `Đặt chỗ trên website` / `Liên kết ngoài`; khi không bán vé `Không hiện gì` /
`Vào cửa tự do` / `Nút liên hệ`. Giá trị trống hoặc lạ → `None`, `Hidden`.

- [ ] **Step 1: Viết test** (`Start` = `2027-01-16T20:00+07:00`, `End` = `22:00`):

```csharp
Assert.Equal(TicketBadge.Past, At("22:00").Badge);          Assert.Equal(TicketBlock.Ended, At("22:00").Block);
Assert.False(At("21:59").IsPast);                           Assert.Null(At("20:00").CountdownTo);
Assert.Equal(Start, At("19:59").CountdownTo);               // ShowCountdown = false → null
// Không bán vé: ba lựa chọn → Hidden, FreeEntry, Contact; nhãn NoTicket
// Đặt chỗ trên website → Soon + Contact
// Liên kết ngoài "https://ve.example/x" → External, TicketUrl giữ nguyên
// "javascript:alert(1)", "www.abc.vn", "  ", null → Block = Contact, TicketUrl = null
Assert.Null(EventRules.Local(default));
// End = null → đã qua khi now >= Start
// Upcoming: bỏ sự kiện đã kết thúc, sắp theo giờ bắt đầu tăng, tối đa 3, bỏ mục thiếu giờ bắt đầu
Assert.Equal("20:00 thứ Bảy 16/01/2027", EventDates.Full(Start, "vi-VN"));
Assert.Equal("8:00 PM Saturday 16 Jan 2027", EventDates.Full(Start, "en-US"));
Assert.Equal("/vi/contact/?need=ticket-support&topic=sample-concert",
    ContactLinks.Build("/vi/contact/", "ticket-support", "sample-concert"));
// topic null hoặc không khớp ^[a-z0-9]+(-[a-z0-9]+)*$ (≤ 80) → bỏ tham số topic
Assert.Equal("tel:+842412345678", WebLinks.Phone("+84 24 1234 5678"));   // trống → null
```

- [ ] **Step 2:** `dotnet test tests/RedRiver.Entertainment.Core.Tests` → FAIL (chưa có kiểu).
- [ ] **Step 3:** Viết các lớp theo chữ ký trên; `ExternalMode` dùng lại `PublishRules.ExternalMode`; chữ thứ, tháng ghi
      trong `EventDates`, không phụ thuộc culture của máy chủ. `Phone` theo `SiteLinks.Phone` của redriverco.
- [ ] **Step 4:** `dotnet test` PASS; `./build.ps1` đạt. Commit.

### Task 3: Template, Dictionary và dữ liệu mẫu (P04-T01)

**Files:**

- Create (uSync ghi): `uSync/v17/Templates/*.config`, `Views/<alias>.cshtml` cho `homePage`, `aboutPage`, `spacesPage`,
  `spacePage`, `eventListPage`, `eventPage`, `newsListPage`, `articlePage`, `galleryPage`, `albumPage`, `contactPage`,
  `policyPage`; `uSync/v17/Dictionary/*.config` cho nhãn thiếu
- Modify: `uSync/v17/ContentTypes/*.config` (uSync ghi), `scripts/seed-noi-dung.mjs`, `scripts/seed-noi-dung.test.mjs`

**Interfaces:**

- Produces: alias template trùng alias loại; `templateId(alias: string): string`;
  `withTemplate(document, templateId): object | null` (null khi đã có template);
  `publishSeeded(api): Promise<number>`; cờ dòng lệnh `--publish`. Node mẫu mới: `sample-event-website`
  (`sample-website`), `sample-event-external` (`sample-external`, `https://example.com/ve`), `sample-event-past`
  (`sample-past`, năm 2026, “Không bán vé” + “Vào cửa tự do”), `sample-event-bare` (chỉ trường bắt buộc trừ ảnh, tên dài).
  `sample-event` giữ chế độ “Không bán vé”.

- [ ] **Step 1: Test** `bodyFor(trang).template.id === templateId(alias)`; node dữ liệu `template === null`;
      `withTemplate` không đổi `values`, trả null khi đã có; `publishSeeded` chỉ publish node trong `SEED_NODES` chưa xuất bản,
      cả hai culture, bỏ qua `partner`. `npm run test:scripts` → FAIL.
- [ ] **Step 2:** Tạo template (nội dung tạm: chỉ `@inherits`), gán allowed + default, thêm nhãn Dictionary; sinh lại model
      nếu `check:usync` yêu cầu.
- [ ] **Step 3:** Sửa script seed. `posterImage` là trường bắt buộc: seed tải một ảnh tạm của bộ mẫu
      (`prototype/assets/img/san-khau-bieu-dien.jpg`) vào Media của máy local nếu chưa có; sự kiện `bare` để nháp nếu không
      xuất bản được vì thiếu poster, và kiểm trường hợp thiếu ảnh bằng cách xóa media ở Task 7.
- [ ] **Step 4:** `npm run test:scripts`, `npm run check:usync` PASS; chạy seed `--publish` hai lần, lần hai tạo 0 và
      publish 0; `./build.ps1` đạt. Commit.

### Task 4: Layout dùng chung (P04-T01)

**Files:**

- Create: `Web/Site/{SiteContext,SiteContextFactory,SiteComposer}.cs`, `Views/layout.cshtml`,
  `Views/Partials/Layout/{Header,LanguageSwitch,MegaMenu,MenuItem,MobileMenu,MobileMenuItem,Footer,HotlineButton,Breadcrumb,SeoHead}.cshtml`,
  `Views/Partials/Components/PageBanner.cshtml`
- Modify: 11 view trang (trừ `eventPage`), `Views/_ViewImports.cshtml`, `Web/Program.cs` nếu cần static file,
  `scripts/verify-development.ps1`

**Interfaces:**

- Consumes: `WebLinks`, nhãn Dictionary, `/assets/*`.
- Produces: `SiteContextFactory.Create(IPublishedContent current): SiteContext`; `SiteContext { Current, Culture, Home,
Settings, HomeUrl, Menu, Contact, Policies, Languages, Breadcrumbs }` như redriverco; `bool IsRoutable(page, culture)`;
  view trang đặt `Layout = "layout.cshtml"`; `PageBanner` nhận `BannerView(string Title, MediaWithCrops? Image,
MediaWithCrops? ImageMobile, SiteContext Site)`.

- [ ] **Step 1:** Thêm vào `verify-development.ps1` (bỏ qua có thông báo nếu `/vi/` trả 404 vì chưa seed):
      `/vi/` và `/en/` 200; `/vi/about/` có đúng một `<h1`, có `class="bar"`, `footer`; liên kết `lang="en"` trỏ
      `/en/about/`; không có chuỗi `tel:` khi hotline trống; không có “Chờ xác nhận”.
- [ ] **Step 2:** Chạy → FAIL (trang trống).
- [ ] **Step 3:** Dựng markup theo `partials/header.html`, `footer.html` của bộ mẫu và partial redriverco cùng tên. Menu:
      trang con của Trang chủ trừ `ContactPage`, `PolicyPage`; chỉ `SpacesPage` mở bảng menu, ảnh theo `tileImage`.
      `SeoHead`: `<title>`, mô tả, `robots noindex` khi `seoNoIndex`.
- [ ] **Step 4:** Script PASS. Thử tay: gỡ xuất bản bản EN của “Giới thiệu” → menu EN mất mục đó, VI sang EN về `/en/`;
      xuất bản lại. `npm run lint:razor`, `./build.ps1` đạt. Commit.

### Task 5: Trang 404 (P04-T01)

**Files:**

- Create: `Web/Site/NotFoundContentFinder.cs` (`IContentLastChanceFinder`), `Views/Partials/Layout/NotFound.cshtml`
- Modify: `Web/Site/SiteComposer.cs`, `scripts/verify-development.ps1`

- [ ] **Step 1:** Thêm kiểm: `/vi/khong-co/` và `/en/khong-co/` trả **404**, có header, nhãn `State.NotFoundTitle` đúng
      ngôn ngữ, nút về trang chủ cùng ngôn ngữ. Chạy → FAIL.
- [ ] **Step 2:** Viết finder theo tài liệu Umbraco 17; ngôn ngữ theo tiền tố đường dẫn, mặc định `vi-VN`.
- [ ] **Step 3:** Script PASS; `./build.ps1` đạt. Commit.

### Task 6: Thành phần dùng lại (P04-T02)

**Files:**

- Create: `Web/Site/ComponentViews.cs`,
  `Views/Partials/Components/{EventCard,TicketBadge,Countdown,NewsCard,GalleryGrid,DarkSection}.cshtml`,
  `Web/Site/ComponentsController.cs`, `Views/_Components.cshtml`
- Modify: `scripts/verify-development.ps1`

**Interfaces — Produces:**
`EventCardView(string Title, string Url, DateTimeOffset Start, string Venue, TicketBadge Badge, ImageView? Image)`;
`NewsCardView(string Title, string Url, DateTime Date, string Summary, ImageView? Image)`;
`GalleryItemView(ImageView? Image, string Caption, string? VideoUrl)`; `ImageView(string Url, int Width, int Height,
string Alt)`; partial `TicketBadge` nhận `TicketBadge`, `Countdown` nhận `DateTimeOffset`, `GalleryGrid` nhận
`IReadOnlyList<GalleryItemView>` (lightbox có sẵn trong `lightbox.ts`, video tải khi nhấn bằng `video.ts`).

- [ ] **Step 1:** Kiểm: `GET /_thanh-phan` ở Development trả 200, có `ticket-badge--` đủ bốn loại và `data-gallery`. Chạy →
      FAIL.
- [ ] **Step 2:** Viết partial theo markup bộ mẫu (`components.html`); controller trả 404 khi không phải Development, dữ
      liệu mẫu cố định, ảnh trống dùng `media--empty`.
- [ ] **Step 3:** Script PASS; chạy với `ASPNETCORE_ENVIRONMENT=Staging` (cấu hình thử local) `/_thanh-phan` trả 404;
      lightbox mở, đóng bằng Esc, trả focus. `./build.ps1` đạt. Commit.

### Task 7: Trang Chi tiết sự kiện (P04-T03, T04)

**Files:**

- Create: `Web/Site/EventPageView.cs`, `Views/Partials/Components/TicketPanel.cshtml`
- Modify: `Views/eventPage.cshtml`, `Web/Site/SiteComposer.cs`, `scripts/verify-development.ps1`

**Interfaces:**

- Consumes: `EventRules`, `EventDates`, `ContactLinks`, `WebLinks`, `SiteContext`, các `*View` và partial của Task 4, 6.
- Produces: `EventPageViewFactory.Create(EventPage page, SiteContext site, DateTimeOffset now): EventPageView`;
  `EventCardView? ToCard(EventPage page, string culture, DateTimeOffset now)` (Phase 6 dùng lại).

- [ ] **Step 1:** Kiểm trên năm sự kiện mẫu, cả `/vi` và `/en`:
  - `sample-concert`: nhãn “Không bán vé”, có đếm ngược chỉ khi `showCountdown`, không có “00:00” ở dòng trống;
  - `sample-website`: “Sắp mở bán” + liên kết `need=ticket-support&topic=sample-website`;
  - `sample-external`: liên kết `https://example.com/ve` có `target="_blank"` và `rel="noopener"`;
  - `sample-past`: “Đã diễn ra”, không có `data-countdown-start`, không có nút mua;
  - `sample-bare`: 200, không có `<h2` của phần trống, không có `<img` trong banner.

  Chạy → FAIL.

- [ ] **Step 2:** Dựng view theo `su-kien-chi-tiet.html`, đúng thứ tự và quy tắc ẩn ở spec mục 6. Banner: `bannerImage ??
posterImage`. Mọi nội dung được chọn chỉ lấy khi đã xuất bản ở culture đang xem. “Sự kiện khác” lấy anh em cùng cha,
      bỏ chính nó, qua `EventRules.Upcoming`.
- [ ] **Step 3:** Script PASS. Thử tay: gỡ xuất bản nghệ sĩ mẫu và bỏ ảnh poster vào thùng rác → phần đó ẩn, trang vẫn
      200; khôi phục. `./build.ps1` đạt. Commit.

### Task 8: Kiểm luồng xuất bản, giao diện và đóng phase (P04-T05, T06)

**Files:**

- Create: `docs/phase-4/bien-ban-kiem-tra.md`, `docs/phase-4/anh/*`
- Modify: `NHAT-KY-TRIEN-KHAI.md`, `docs/van-hanh/dung-local.md` (chạy seed `--publish`)

- [ ] **Step 1:** Trong Backoffice (người dùng đăng nhập sẵn, hoặc Management API nếu chưa): sửa tóm tắt, lưu nháp → web
      không đổi; xem trước bản nháp mở đúng template; xuất bản → cả `/vi`, `/en` đổi; bộ chọn VI/EN mở đúng sự kiện.
- [ ] **Step 2:** Đo tràn ngang trang sự kiện, trang thành phần, 404 ở 360, 390, 768, 1024, 1440, 1920, cả VI/EN
      (`scrollWidth <= clientWidth`). Bàn phím: skip link, mega menu, menu mobile, lightbox. Chụp ảnh so header với redriverco
      ở 1440 và 390.
- [ ] **Step 3:** Ghi biên bản (đạt / không đạt / chưa kiểm tra), checklist, báo cáo Phase 4 theo mẫu;
      `node scripts/check-tracking.mjs`, `./build.ps1` đạt. Commit. Đẩy nhánh chỉ khi người dùng đồng ý.
