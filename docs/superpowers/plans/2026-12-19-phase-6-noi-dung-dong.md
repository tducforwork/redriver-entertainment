# Phase 6 — Sự kiện, Tin tức và Thư viện ảnh: Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Danh sách Sự kiện, danh sách Tin tức, bài viết, Thư viện ảnh và album chạy từ CMS, hai ngôn ngữ.

**Architecture:** Quy tắc đọc URL, lọc, sắp, phân trang, mục lục là hàm thuần ở `Core`; mỗi trang một view record và
factory ở `Web/Site`; Razor chép markup bộ mẫu Phase 1. Tin tức tìm bằng Examine như redriverco.

**Tech Stack:** Umbraco 17, ASP.NET Core Razor, Examine, xUnit, TypeScript (esbuild), PowerShell 7.

**Spec:** `docs/superpowers/specs/2026-12-19-phase-6-noi-dung-dong-design.md`

## Global Constraints

- Nhánh `phase-6`. Không sửa redriverco. Nguồn sao chép: redriverco `9a80ed4`, ghi trong nhật ký.
- Không thêm loại trang hoặc trường CMS mới; thiếu thì dừng và hỏi.
- Chỉ lấy trang qua `SiteContextFactory.IsRoutable(page, culture)`.
- Lọc và phân trang chạy ở máy chủ, không cần script. Tham số lạ bị bỏ; trang vượt giới hạn về trang gần nhất; `q` tối đa
  100 ký tự.
- 9 thẻ mỗi trang (Sự kiện, Tin tức). Album không phân trang.
- Mã nhóm tin: `activities` = "Hoạt động", `events` = "Sự kiện đã tổ chức", `knowledge` = "Kiến thức tổ chức sự kiện".
- Markup lấy từ `docs/phase-1/prototype/src/pages` (`su-kien`, `tin-tuc`, `bai-viet`, `thu-vien`, `album`); bỏ
  `review-note`, `pending`, `data-vi`, `data-en`, `data-hide-state`, `data-show-state`.
- Chữ giao diện lấy từ Dictionary. Khóa mới tạo qua Backoffice hoặc Management API để uSync tự ghi file.
- `Core` không đọc đồng hồ. Giờ sự kiện qua `EventRules.Local`.
- Dữ liệu thử ghi "MẪU"/"SAMPLE"; không ghi đè giá trị đã có.
- Format theo mục 4.11; chạy `dotnet test` trước mỗi commit có mã C#.

## Review Focus

1. URL sửa tay (`page=abc`, `page=0`, `page=999`, `tab=x`, `type=<không có>`): trang mở bình thường (Task 1).
2. `q` chỉ có dấu câu, rất dài hoặc chứa HTML: không lỗi, chữ được mã hóa, không kết quả (Task 1, 3).
3. Loại sự kiện chưa xuất bản ở ngôn ngữ đang xem: không hiện trong bộ lọc, sự kiện vẫn hiện (Task 2).
4. Bài có hai tiêu đề trùng chữ hoặc tiêu đề rỗng: id mục lục không trùng (Task 1).
5. Đổi ngôn ngữ khi đang lọc hoặc tìm: giữ tham số hợp lệ, không chèn tham số lạ vào liên kết (Task 2).

---

### Task 1: Quy tắc ở Core

**Files:**

- Create: `src/RedRiver.Entertainment.Core/Site/{SearchText,ArticleOutline,Paged,QueryUrl}.cs`
- Create: `src/RedRiver.Entertainment.Core/News/{NewsQuery,NewsList}.cs`
- Create: `src/RedRiver.Entertainment.Core/Events/EventList.cs`
- Test: `tests/RedRiver.Entertainment.Core.Tests/{SearchTextTests,ArticleOutlineTests,NewsListTests,EventListTests}.cs`

**Interfaces (Produces):**

- `SearchText.Fold/Tokens/Term/IndexValue/Slug`, `ArticleOutline.Build(string? html, IEnumerable<string> reservedIds)`
  trả `Outline(Html, Headings)`, `Heading(Id, Text, Level)`, `ShowContents`: chép nguyên từ redriverco.
- `Paged<T>(Items, Page, TotalPages)` và `Paged<T>.Slice(IReadOnlyList<T> all, int page, int size)`: chép nguyên.
- `QueryUrl.Build(string baseUrl, params (string Key, string? Value)[] pairs)`: bỏ giá trị null, mã hóa giá trị.
- `QueryUrl.Page(string? value)`: số nguyên dương, ngược lại 1.
- `NewsQuery(string? Category, string? Search, int Page)`, `Parse(category, search, page)`, `HasFilter`,
  `Url(baseUrl, page = 1)` theo thứ tự `category`, `q`, `page`.
- `ArticleFacts(int Id, string Title, DateTime Date, string? Category, int? EventId, int? SpaceId)`;
  `NewsList.CategoryCode(string? cmsValue)`, `CategoryCodes`, `Filter(articles, query, IReadOnlySet<int>? hits)`,
  `Featured(articles, int? chosenId)` (bài chọn, không có thì mới nhất), `Related(current, all, count)`.
- `EventListQuery(bool Past, string? Type, int Page)`, `Parse(tab, type, page, IReadOnlyCollection<string> types)`,
  `Url(baseUrl, page = 1)` theo thứ tự `tab`, `type`, `page`.
- `EventFacts(int Id, DateTimeOffset? Start, DateTimeOffset? End, string? Type)`;
  `EventList.Filter(IEnumerable<EventFacts>, EventListQuery, DateTimeOffset now)`, dùng `EventRules.Upcoming/Held` với
  `take = int.MaxValue`.

- [ ] **Step 1: Viết test**

```csharp
// EventListTests
[Fact] Ongoing_event_stays_upcoming_until_end()   // now = End - 1 phút: Past=false có, Past=true không; now = End: ngược lại
[Fact] Missing_start_is_left_out()
[Fact] Upcoming_ascends_and_past_descends()
[Theory] Bad_parameters_fall_back("x", "nope", "abc")  // Past=false, Type=null, Page=1; page "0" và "-1" cũng 1
[Fact] Url_keeps_tab_and_type_and_omits_page_one() // "/e?tab=past&type=concert"; page 2 thêm "&page=2"
// NewsListTests
[Fact] Cms_category_maps_to_code()                // "Hoạt động" -> "activities"; "lạ" -> null
[Fact] Search_is_trimmed_and_cut_at_100()
[Fact] Featured_falls_back_to_newest()            // chosenId null hoặc không có trong danh sách
[Fact] Related_prefers_same_event_or_space_then_category_and_never_fills() // tối đa 3, bỏ chính nó, bỏ khác nhóm
[Fact] Slice_clamps_page_999_to_last()
// SearchTextTests
[Fact] Fold_removes_vietnamese_marks()            // "Đêm Nhạc" -> "dem nhac"
[Fact] Punctuation_only_has_no_tokens()           // "?!<>" -> rỗng
// ArticleOutlineTests
[Fact] Duplicate_and_empty_headings_get_unique_ids() // hai "<h2>Giá vé</h2>" -> "gia-ve", "gia-ve-2"; "<h2> </h2>" bỏ qua
[Fact] Contents_shows_from_three_headings()
```

- [ ] **Step 2:** `dotnet test tests/RedRiver.Entertainment.Core.Tests` — Expected: lỗi biên dịch vì thiếu kiểu.
- [ ] **Step 3:** Cài đặt theo Interfaces.
- [ ] **Step 4:** Chạy lại lệnh trên — Expected: PASS toàn bộ.
- [ ] **Step 5:** Commit `P06: quy tac loc, phan trang, muc luc va tim khong dau`.

### Task 2: Danh sách Sự kiện (P06-T01)

**Files:**

- Create: `Web/Site/EventListPageView.cs`, `Web/Site/PagerView.cs`, `Web/Views/Partials/Components/Pager.cshtml`
- Modify: `Web/Views/eventListPage.cshtml`, `Web/Site/SiteContextFactory.cs`, `Frontend/css/pages/{events-list,news}.css`,
  uSync Dictionary (qua API)
- Create: `Core/Site/QueryUrl.Keep` trong `QueryUrl.cs`; Test: `Core.Tests/QueryUrlTests.cs`

**Interfaces:**

- Consumes: Task 1; `EventPageViewFactory.ToCard`, `ContentViews.Events(site)`.
- Produces: `PagerView(string Position, string? PreviousUrl, string? NextUrl, IReadOnlyList<PagerLink> Pages)`,
  `PagerView.From<T>(Paged<T>, Func<int, string> url, string pageLabel)` trả null khi một trang;
  `QueryUrl.Keep(IEnumerable<KeyValuePair<string, string>> request)` chỉ giữ `tab`, `type`, `category`, `q`, `page`.

- [ ] **Step 1:** Test `Keep_drops_unknown_parameters`: `tab=past&utm=x&q=a b` thành `?tab=past&q=a%20b`. Chạy, thấy lỗi,
      cài đặt, chạy PASS.
- [ ] **Step 2:** `SiteContextFactory.ToLanguage` nối `QueryUrl.Keep(...)` của request hiện tại khi ngôn ngữ kia có trang
      (inject `IHttpContextAccessor`).
- [ ] **Step 3:** Factory và view theo spec mục 4. Mã loại = `SearchText.Slug(type.Name)` (tên mặc định, không theo ngôn
      ngữ); bộ lọc chỉ gồm loại đã xuất bản, hiện khi ≥ 2. Dùng `Event.Upcoming`, `Event.Past`, `Event.All`,
      `Event.NoneUpcoming`, `Button.ViewAllPastEvents` (hoặc khóa đúng tên đang có), `Button.ClearFilters`.
- [ ] **Step 4:** `dotnet build` và mở `/vi/events/`, `/en/events/?tab=past`, `/vi/events/?page=999&tab=x` — Expected: 200,
      đúng tab.
- [ ] **Step 5:** Commit `P06-T01: danh sach su kien`.

### Task 3: Danh sách Tin tức và Examine (P06-T02, T04)

**Files:**

- Create: `Web/Site/{NewsListPageView,NewsSearch,NewsSearchComposer}.cs`
- Modify: `Web/Views/newsListPage.cshtml`, `Frontend/css/pages/news.css`, Dictionary
- Test: thủ công trên trình duyệt (chỉ mục cần Umbraco chạy)

**Interfaces:**

- Consumes: Task 1, `PagerView` (Task 2), `NewsCardView`.
- Produces: `NewsSearch.Find(string text, string culture)` trả `IReadOnlySet<int>?` (null = chỉ mục lỗi);
  `NewsSearch.Field(culture)` = `rreSearch_{culture thường}`; `ArticleViews.Facts(ArticlePage, culture)` trả
  `ArticleFacts` (đặt trong `NewsListPageView.cs`, Task 4 dùng lại).

- [ ] **Step 1:** Chép `NewsSearch` và `NewsSearchFields` từ redriverco; trường ghép từ `nodeName_{culture}` và
      `summary_{culture}`.
- [ ] **Step 2:** Factory và view theo spec 5.1; khóa mới `News.All`, `News.Category.Activities`,
      `News.Category.Events`, `News.Category.Knowledge`, `News.SearchDown`, `News.Empty` (vi và en).
- [ ] **Step 3:** Dựng lại chỉ mục External trong Backoffice, thử `q=dem nhac` và `q=đêm nhạc` — Expected: cùng kết quả;
      `q=<script>` — Expected: thông báo không có kết quả, chữ hiện nguyên trong ô tìm.
- [ ] **Step 4:** Commit `P06-T02: danh sach tin tuc va tim kiem`.

### Task 4: Bài viết (P06-T03)

**Files:**

- Create: `Web/Site/ArticlePageView.cs`
- Modify: `Web/Views/articlePage.cshtml`, `Frontend/css/pages/news.css`, Dictionary

**Interfaces:** Consumes `ArticleOutline`, `NewsList.Related`, `ArticleViews.Facts`, `ContentViews.Gallery/Story`,
`GalleryGrid`, `copy.ts` (`button[data-copy]` cạnh `[role=status][data-done]`).

- [ ] **Step 1:** Factory và view theo spec 5.2. Sự kiện và không gian liên quan chỉ khi truy cập được.
- [ ] **Step 2:** Build, mở một bài mẫu hai ngôn ngữ — Expected: mục lục khi ≥ 3 tiêu đề, nút sao chép chạy, liên kết
      đúng ngôn ngữ.
- [ ] **Step 3:** Commit `P06-T03: trang bai viet`.

### Task 5: Thư viện ảnh và album (P06-T05)

**Files:**

- Create: `Web/Site/{GalleryPageView,AlbumPageView}.cs`
- Modify: `Web/Views/{galleryPage,albumPage}.cshtml`, `Frontend/ts/lightbox.ts`, `Frontend/css/pages/gallery.css`
- Create: `Frontend/ts/swipe.ts`; Test: `scripts/frontend-logic.test.mjs`

**Interfaces:** Produces `swipeStep(dx: number, dy: number): -1 | 0 | 1` — |dx| ≥ 40 và |dx| > |dy|; vuốt trái là 1
(ảnh sau), vuốt phải là -1.

- [ ] **Step 1:** Test `swipeStep`: `(-60,5)=1`, `(60,5)=-1`, `(30,0)=0`, `(50,80)=0`. Chạy `npm run test:scripts`, thấy
      lỗi, cài đặt, chạy PASS; gọi từ `lightbox.ts` qua pointer events cảm ứng.
- [ ] **Step 2:** Danh sách và album theo spec mục 6; album sắp `albumDate` giảm dần; rỗng dùng `Gallery.NoAlbums`,
      `Gallery.EmptyAlbum`.
- [ ] **Step 3:** `npm run check:ts && npm run build:assets` — Expected: không lỗi; thử ảnh lớn trên trình duyệt.
- [ ] **Step 4:** Commit `P06-T05: thu vien anh va album`.

### Task 6: Nội dung mẫu, kiểm tra và báo cáo (P06-T06)

**Files:**

- Modify: `scripts/seed-noi-dung.mjs` (và test của nó nếu đổi hàm), `NHAT-KY-TRIEN-KHAI.md`, `KE-HOACH-TRIEN-KHAI.md`
  (nếu có bộ đếm)
- Create: `docs/phase-6/bien-ban-kiem-tra.md`, `docs/phase-6/anh/`

- [ ] **Step 1:** Thêm node MẪU: đủ 10 sự kiện sắp tới, loại sự kiện thứ hai, 10 bài trải ba nhóm (một bài có ba tiêu đề
      và gắn sự kiện), một album rỗng, một sự kiện kết thúc sát giờ thử. Chạy seed trên `RedRiverEntDev` với `--publish`.
- [ ] **Step 2:** Chạy ma trận spec mục 7 trên trình duyệt; lưu ảnh; ghi kết quả thật vào biên bản, mục chưa thử ghi
      "Chưa kiểm tra".
- [ ] **Step 3:** `./build.ps1` và `npm run check` — Expected: PASS.
- [ ] **Step 4:** Cập nhật checklist P06, bảng tổng hợp, báo cáo theo mẫu; `node scripts/check-tracking.mjs` PASS.
- [ ] **Step 5:** Commit `P06-T06: bien ban kiem tra va bao cao`.
