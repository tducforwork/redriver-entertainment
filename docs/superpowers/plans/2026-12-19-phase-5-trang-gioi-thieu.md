# Phase 5 — Trang chủ, Giới thiệu, Không gian & Dịch vụ: Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Bốn loại trang giới thiệu (Trang chủ, Giới thiệu, Tổng quan Không gian, Trang không gian) chạy từ CMS, hai ngôn
ngữ.

**Architecture:** Quy tắc chọn và ẩn hiện là hàm thuần ở `Core`; mỗi trang có một view record và factory ở `Web/Site` như
`EventPageViewFactory`; Razor chép markup bộ mẫu Phase 1. CSS của bộ mẫu đã nằm trong `Frontend/css`.

**Tech Stack:** Umbraco 17, ASP.NET Core Razor, xUnit, TypeScript (esbuild), Node test runner, PowerShell 7.

**Spec:** `docs/superpowers/specs/2026-12-19-phase-5-trang-gioi-thieu-design.md`

## Global Constraints

- Nhánh `phase-5`. Không sửa dự án redriverco.
- Không thêm loại trang hoặc trường CMS mới; thiếu trường thì dừng và hỏi.
- Section không có dữ liệu thì ẩn cả tiêu đề. Liên kết tới trang chưa xuất bản thì bỏ mục đó.
- Thiếu ảnh dùng `media media--empty` hoặc nền tối, không chèn ảnh giả.
- Markup lấy từ `docs/phase-1/prototype/src/pages`; bỏ mọi phần tử `review-note`, `pending`, `data-vi`, `data-en`,
  `data-hide-state`, `data-show-state`.
- Chữ giao diện lấy từ Dictionary. Khóa mới tạo qua Backoffice hoặc Management API để uSync tự ghi file; không sửa file
  uSync bằng tay.
- Liên kết nhập tay chỉ xuất ra khi qua `WebLinks.Http`.
- Đối tác: đã xuất bản, `PublishAllowed`, có logo.
- Mã `need`: `hall`, `vip`, `full-service`, `artist`, `ticket-support`, `general`; trống hoặc lạ thì `general`.
- Giờ sự kiện hiểu là Asia/Bangkok qua `EventRules.Local`; thời điểm hiện tại truyền vào, không đọc đồng hồ trong `Core`.
- Dữ liệu thử ghi rõ “MẪU”/“SAMPLE”; không ghi đè giá trị đã có.
- Format theo mục 4.11: `./scripts/format.ps1` trước mỗi commit.
- Commit kết thúc bằng `Co-Authored-By: Claude Sonnet 5.5 <noreply@anthropic.com>`.

## Chạy website khi kiểm tra

Build: `dotnet build RedRiver.Entertainment.sln -c Release` (dừng website trước). Chạy: `preview_start {name: "rrent"}`
(HTTPS 44397, HTTP 5180). Kiểm tra trang: `./scripts/verify-development.ps1`.

## Review Focus

1. Trang chủ khi không có sự kiện, bài viết, đối tác, không gian nào: chỉ còn mở đầu (và liên hệ nếu có trang), không
   tiêu đề rỗng, không lỗi 500.
2. Bài viết, album, đối tác, không gian nhân viên đã chọn nhưng sau đó gỡ xuất bản hoặc bỏ thùng rác: mục biến mất, ô
   còn lại không vỡ bố cục (1, 2 ô ở “Sự kiện đã tổ chức”).
3. Tên không gian, tiêu đề bài rất dài và trang tiếng Anh ở 360px: không tràn ngang trên ô lưới.
4. Sự kiện đang diễn ra (đã bắt đầu, chưa kết thúc): vẫn là sự kiện nổi bật, không đếm ngược, chưa nằm trong “Đã tổ chức
   tại đây”.
5. Video mở đầu là tệp trình duyệt không phát được hoặc khách bật giảm chuyển động: vẫn thấy ảnh chờ và đọc được chữ.

---

### Task 1: Quy tắc ở Core

**Files:**

- Modify: `src/RedRiver.Entertainment.Core/Events/EventRules.cs`, `src/RedRiver.Entertainment.Core/Site/ContactLinks.cs`
- Create: `src/RedRiver.Entertainment.Core/Content/SectionRules.cs`
- Test: `tests/RedRiver.Entertainment.Core.Tests/EventRulesTests.cs`, `SiteLinksTests.cs`, tạo `SectionRulesTests.cs`

**Interfaces — Produces:**

- `EventRules.Featured<T>(IEnumerable<T> events, Func<T,bool> featured, Func<T,DateTimeOffset?> start, Func<T,DateTimeOffset?> end, DateTimeOffset now) where T : class` → `T?`
- `EventRules.Held<T>(IEnumerable<T> events, Func<T,DateTimeOffset?> start, Func<T,DateTimeOffset?> end, DateTimeOffset now, int take = 3)` → `IReadOnlyList<T>`
- `ContactLinks.NeedCode(string? choice)` → `string`; `ContactLinks.Topic(string? chosen, string? fallback)` → `string?`
- `SectionRules.PickedOrLatest<T>(IReadOnlyList<T> picked, IEnumerable<T> all, Func<T,DateTime> date, int take)` → `IReadOnlyList<T>`
- `SectionRules.Facts(IEnumerable<(string? Label, string? Value)> items)` → `IReadOnlyList<(string Label, string Value)>`

- [ ] **Step 1: Viết test**

```csharp
// EventRulesTests
private sealed record Item(string Name, DateTimeOffset? Start, DateTimeOffset? End = null, bool Star = false);

private static string? Featured(DateTimeOffset now, params Item[] items) =>
    EventRules.Featured(items, i => i.Star, i => i.Start, i => i.End, now)?.Name;

[Fact]
public void Featured_is_nearest_starred_event_not_yet_ended()
{
    Item plain = new("plain", _start.AddDays(-1), _start.AddDays(5));
    Item later = new("later", _start.AddDays(7), Star: true);
    Item running = new("running", _start, _end, true);
    Assert.Equal("running", Featured(_start.AddMinutes(1), plain, later, running));
    Assert.Equal("later", Featured(_end, plain, later, running));
    Assert.Null(Featured(_start, plain, new Item("no-date", null, Star: true)));
}

[Fact]
public void Held_lists_ended_events_newest_first()
{
    Item old = new("old", _start.AddDays(-30));
    Item recent = new("recent", _start, _end);
    Item future = new("future", _start.AddDays(30));
    Item[] all = [old, recent, future, new("no-date", null)];
    Assert.Equal(["recent", "old"], EventRules.Held(all, i => i.Start, i => i.End, _end).Select(i => i.Name));
    Assert.Equal(["old"], EventRules.Held(all, i => i.Start, i => i.End, _end.AddMinutes(-1)).Select(i => i.Name));
    Assert.Single(EventRules.Held(all, i => i.Start, i => i.End, _end, take: 1));
}

// SiteLinksTests
[Theory]
[InlineData("Thuê hội trường", "hall")]
[InlineData("Thuê phòng VIP", "vip")]
[InlineData("Tổ chức sự kiện trọn gói", "full-service")]
[InlineData("Hợp tác biểu diễn/nghệ sĩ", "artist")]
[InlineData("Đặt vé/hỗ trợ đơn", "ticket-support")]
[InlineData("Thông tin chung", "general")]
[InlineData(null, "general")]
[InlineData("lạ", "general")]
public void Need_code_follows_phase_1(string? choice, string code) => Assert.Equal(code, ContactLinks.NeedCode(choice));

[Fact]
public void Topic_takes_first_valid_slug()
{
    Assert.Equal("grand-hall", ContactLinks.Topic(" grand-hall ", "bar"));
    Assert.Equal("bar", ContactLinks.Topic("Hội trường", "bar"));
    Assert.Null(ContactLinks.Topic(null, null));
}

// SectionRulesTests
[Fact]
public void Picked_items_win_over_latest()
{
    DateTime[] all = [new(2026, 1, 1), new(2026, 3, 1), new(2026, 2, 1), new(2026, 4, 1)];
    Assert.Equal([all[3], all[1], all[2]], SectionRules.PickedOrLatest([], all, d => d, 3));
    Assert.Equal([all[0]], SectionRules.PickedOrLatest([all[0]], all, d => d, 3));
}

[Fact]
public void Facts_need_label_and_value()
{
    var facts = SectionRules.Facts([("Sức chứa", " 500 "), ("Diện tích", ""), (null, "3")]);
    Assert.Equal([("Sức chứa", "500")], facts);
}
```

- [ ] **Step 2: Chạy `dotnet test tests/RedRiver.Entertainment.Core.Tests`** — Expected: lỗi biên dịch vì thiếu các hàm.
- [ ] **Step 3: Cài đặt theo chữ ký ở trên.** `NeedCode` so khớp đúng sáu chuỗi của Data Type “RRE Nhu cầu”; `Topic` dùng
      regex slug và giới hạn 80 ký tự sẵn có.
- [ ] **Step 4: Chạy lại** — Expected: PASS toàn bộ.
- [ ] **Step 5: Commit** `P05: quy tac su kien noi bat, da to chuc, nhu cau lien he`.

### Task 2: Dữ liệu mẫu

**Files:**

- Modify: `scripts/seed-noi-dung.mjs`, `scripts/seed-noi-dung.test.mjs`

**Interfaces — Produces:** các đường dẫn mẫu mà Task 4–7 kiểm: `/spaces/grand-hall/` đủ mọi phần; `/spaces/bar/`,
`/spaces/vip-rooms/`, `/spaces/equipment/` chỉ có mô tả ngắn; bài `sample-article`, album `sample-album` (gắn
`sample-event-past`), sự kiện `sample-past` tại Hội trường lớn và đánh dấu `featured` cho `sample-concert`.

- [ ] **Step 1: Viết test**

```js
test("blockList: mỗi ngôn ngữ một giá trị, expose đủ hai", () => {
  const list = blockList("blockStat", [{ label: ["Sức chứa", "Capacity"], value: ["MẪU 1", "SAMPLE 1"] }]);
  const [block] = list.contentData;
  assert.equal(block.contentTypeKey, typeId("blockStat"));
  assert.deepEqual(
    block.values.filter((v) => v.alias === "label").map((v) => v.culture),
    ["vi-VN", "en-US"],
  );
  assert.equal(list.layout["Umbraco.BlockList"][0].contentKey, block.key);
  assert.deepEqual(
    list.expose.map((e) => e.culture),
    ["vi-VN", "en-US"],
  );
});

test("fillEmpty chỉ điền trường trống", () => {
  const node = SEED_NODES.find((n) => n.slug === "grand-hall");
  const summary = { alias: "summary", culture: "vi-VN", segment: null, value: "đã sửa" };
  const filled = fillEmpty({ values: [summary] }, node);
  assert.equal(filled.values.find((v) => v.alias === "summary" && v.culture === "vi-VN").value, "đã sửa");
  assert.ok(filled.values.some((v) => v.alias === "specs"));
  assert.equal(fillEmpty(filled, node), null);
});

test("một không gian đủ phần, các không gian khác gần trống", () => {
  const space = (slug) => valuesFor(SEED_NODES.find((n) => n.slug === slug)).map((v) => v.alias);
  for (const alias of ["description", "eventTypes", "specs", "amenities", "gallery", "faq", "ctaNeed"])
    assert.ok(space("grand-hall").includes(alias), alias);
  for (const alias of ["description", "specs", "gallery", "faq"]) assert.ok(!space("bar").includes(alias), alias);
});
```

- [ ] **Step 2: `npm run test:scripts`** — Expected: FAIL (`blockList`, `fillEmpty` chưa export).
- [ ] **Step 3: Cài đặt.**
  - `export function blockList(elementAlias: string, items: object[]): object` — giá trị mảng `[vi, en]` thành hai giá trị
    theo culture, giá trị đơn thành `culture: null`; khóa khối sinh ổn định bằng `nodeId`.
  - `export function fillEmpty(document, node): object | null` — thêm cặp alias + culture chưa có hoặc rỗng.
  - `add()` nhận thêm `images: { alias: tênẢnh }`, được `ensureImage` rồi điền trước khi tạo hoặc bổ sung.
  - `completeSeeded` áp `fillEmpty` cho node trang, giữ quy tắc chỉ xuất bản lại khi node đang xuất bản sạch.
  - Nội dung: Hội trường lớn (đủ phần: 2 thông số có `source`/`reviewedAt`, 3 tiện ích, 2 ảnh và 1 video, 2 câu hỏi,
    `ctaNeed` “Thuê hội trường”); Trang chủ (dòng phụ, đoạn và ảnh giới thiệu, 1 con số, `pastItems` = bài và album mẫu,
    `partners` để trống); Giới thiệu (định vị, loại sự kiện, năng lực, 1 con số, sự kiện tiêu biểu); Tổng quan (đoạn dẫn,
    2 dịch vụ); album mẫu.
- [ ] **Step 4: `npm run test:scripts`** — Expected: PASS.
- [ ] **Step 5: Chạy trên máy local** (website đang chạy):
      `node --use-system-ca scripts/seed-noi-dung.mjs --publish` — Expected: tạo album, điền trường trống, không lỗi HTTP.
      Chạy lần hai — Expected: `tạo 0 node`, `điền ... cho 0 node`.
- [ ] **Step 6: Commit** `P05: du lieu mau cho trang gioi thieu`.

### Task 3: Thành phần dùng chung và lỗi nhỏ Phase 4

**Files:**

- Create: `src/RedRiver.Entertainment.Web/Site/ContentViews.cs`,
  `Views/Partials/Components/{CtaBand,PartnerGrid,Stats}.cshtml`
- Modify: `Site/{ComponentViews,EventPageView}.cs`, `Views/_Components.cshtml`,
  `Views/Partials/Components/{EventCard,GalleryGrid,PageBanner}.cshtml`, `Frontend/ts/lightbox.ts`, `uSync/v17/Dictionary`
- Test: `scripts/verify-development.ps1`

**Interfaces — Produces:**

```csharp
public sealed record FactView(string Label, string Value);
public sealed record PartnerView(string Name, ImageView Logo, string? Url);
public sealed record LinkTileView(string Title, string Url, string? Text, ImageView? Image);
public sealed record ServiceView(string Title, string? Text, ImageView? Image);
public sealed record CtaView(string Title, string? Text, string ButtonLabel, string Url, ImageView? Image);
public sealed record EventCardView(string Title, string Url, DateTimeOffset Start, string Venue,
    TicketBadge Badge, ImageView? Image, string Culture);
public sealed record BannerView(string Title, ImageView? Image, SiteContext Site, ImageView? MobileImage = null);

public static class ContentViews
{
    public static IReadOnlyList<EventPage> Events(SiteContext site);      // đã xuất bản, truy cập được
    public static IReadOnlyList<ArticlePage> Articles(SiteContext site);
    public static IReadOnlyList<LinkTileView> SpaceTiles(SiteContext site);   // ảnh TileImage, trống thì HeroImage
    public static NewsCardView? Story(IPublishedContent item, string culture); // ArticlePage hoặc AlbumPage
    public static IReadOnlyList<PartnerView> Partners(IEnumerable<IPublishedContent>? items, string culture);
    public static IReadOnlyList<FactView> Facts(BlockListModel? blocks);      // BlockStat và BlockSpec
    public static IReadOnlyList<ServiceView> Services(BlockListModel? blocks);
    public static IReadOnlyList<GalleryItemView> Gallery(BlockListModel? blocks);
    public static IReadOnlyList<FaqView> Faq(BlockListModel? blocks);
    public static CtaView? Cta(ICompCta page, SiteContext site, string fallbackTitle, string fallbackLabel, string? fallbackTopic = null);
}
```

`Cta` trả null khi `site.Contact` null; liên kết dựng bằng `ContactLinks.Build(url, NeedCode(page.CtaNeed), Topic(page.CtaTopic, fallbackTopic))`.

Khóa Dictionary mới (vi / en): `Home.PastEvents` “Sự kiện đã tổ chức” / “Past events”; `Home.Partners` “Đối tác” /
“Partners”; `Home.Shortcuts` “Lối tắt” / “Shortcuts”; `About.Who` “Red River Entertainment là ai” / “Who we are”;
`About.EventTypes` “Loại sự kiện phục vụ” / “Events we host”; `About.Capability` “Năng lực” / “Capabilities”;
`About.Featured` “Sự kiện tiêu biểu” / “Featured events”.

- [ ] **Step 1: Thêm kiểm tra vào `verify-development.ps1`** (sau khối `/_thanh-phan`):

```powershell
Assert-Page ($parts.Content -match 'data-label="[^"]+"') 'Hop xem anh thieu ten.'
Assert-Page ($parts.Content -notmatch '·\s*</p>') 'The su kien thua dau cham giua.'
Assert-Page ($partsEn.Content -match 'class="event-card__meta">[^<]*(Jan|January)') 'The su kien sai ngon ngu.'
```

Thêm một thẻ có `Venue` rỗng vào `_Components.cshtml` (tham số thứ 7 là culture của trang).

- [ ] **Step 2: Build, chạy website, chạy verify** — Expected: FAIL “Hop xem anh thieu ten.”
- [ ] **Step 3: Cài đặt.** Chuyển `AlbumItems`, `ToGalleryItem`, phần FAQ, `FirstText`, `NonEmpty` từ
      `EventPageViewFactory` sang `ContentViews`. `EventCard` dùng `Model.Culture`, chỉ in “·” khi có địa điểm, thêm lớp
      `event-card--past` khi nhãn đã qua. `GalleryGrid` thêm `data-label` (khóa `Gallery`); `lightbox.ts` đặt
      `aria-label` cho dialog. `PageBanner` dùng `<picture>` khi có ảnh mobile (`media="(max-width: 47.99rem)"`);
      `BannerView.For` lấy `HeroImageMobile`. `CtaBand`, `PartnerGrid`, `Stats` theo `cta-band`, đối tác và `stats` của
      `gioi-thieu.html`. Tạo khóa Dictionary.
- [ ] **Step 4: Build, chạy verify, `npm run check:usync`** — Expected: PASS.
- [ ] **Step 5: Commit** `P05: thanh phan dung chung va sua loi nho Phase 4`.

### Task 4: Trang không gian (P05-T04)

**Files:**

- Create: `Site/SpacePageView.cs`; Modify: `Views/spacePage.cshtml`; Test: `scripts/verify-development.ps1`

**Interfaces:**

- Consumes: `ContentViews`, `EventRules.Held`, `EventPageViewFactory.ToCard`.
- Produces: `SpacePageViewFactory.Create(SpacePage page, SiteContext site, DateTimeOffset now, string ctaTitle, string ctaLabel)`
  → `SpacePageView(BannerView Banner, IHtmlEncodedString? Description, IReadOnlyList<string> EventTypes,
IReadOnlyList<FactView> Specs, IReadOnlyList<ServiceView> Amenities, IReadOnlyList<GalleryItemView> Gallery,
IReadOnlyList<EventCardView> Held, IReadOnlyList<FaqView> Faq, CtaView? Cta)`.

Thứ tự và `id` section theo spec mục 6: `thong-so`, `tien-ich`, `anh-khong-gian`, `da-to-chuc-tai-day`, `faq-khong-gian`.
`ctaTitle`, `ctaLabel` mặc định là Dictionary `Button.EnquireSpace`; topic mặc định là đoạn cuối đường dẫn trang.

- [ ] **Step 1: Thêm kiểm tra**

```powershell
$sections = 'thong-so', 'tien-ich', 'anh-khong-gian', 'da-to-chuc-tai-day', 'faq-khong-gian'
foreach ($language in 'vi', 'en') {
    $hall = Get-Page "/$language/spaces/grand-hall/"
    Assert-Page ($hall.StatusCode -eq 200) "$language hall khong tra 200."
    foreach ($id in $sections) { Assert-Page ($hall.Content -match "id=`"$id`"") "$language hall thieu $id." }
    Assert-Page ($hall.Content -match "/$language/contact/\?need=hall&(amp;|#x26;)topic=grand-hall") "$language hall sai lien he."
    Assert-Page ($hall.Content -match 'sample-past') "$language hall thieu su kien da to chuc."
    $bar = Get-Page "/$language/spaces/bar/"
    Assert-Page ($bar.StatusCode -eq 200) "$language bar khong tra 200."
    foreach ($id in $sections) { Assert-Page ($bar.Content -notmatch "id=`"$id`"") "$language bar hien phan rong $id." }
    Assert-Page ($bar.Content -match 'need=general&(amp;|#x26;)topic=bar') "$language bar sai lien he."
}
```

- [ ] **Step 2: Chạy verify** — Expected: FAIL “vi hall thieu thong-so.”
- [ ] **Step 3: Cài đặt** view theo `khong-gian-chi-tiet.html`.
- [ ] **Step 4: Build, chạy verify** — Expected: PASS.
- [ ] **Step 5: Commit** `P05-T04: trang khong gian`.

### Task 5: Tổng quan Không gian & Dịch vụ (P05-T03)

**Files:**

- Create: `Site/SpacesPageView.cs`; Modify: `Views/spacesPage.cshtml`; Test: `scripts/verify-development.ps1`

**Interfaces:**

- Produces: `SpacesPageViewFactory.Create(SpacesPage page, SiteContext site, string ctaTitle, string ctaLabel)` →
  `SpacesPageView(BannerView Banner, string? Lead, IReadOnlyList<LinkTileView> Spaces, IReadOnlyList<ServiceView> Services,
CtaView? Cta)`.

- [ ] **Step 1: Thêm kiểm tra** — với mỗi ngôn ngữ, `<main>` của `/spaces/` có đủ bốn liên kết `grand-hall`, `vip-rooms`,
      `bar`, `equipment`, có `id="dich-vu-di-kem"` và `class="cta-band"`.
- [ ] **Step 2: Chạy verify** — Expected: FAIL thiếu liên kết.
- [ ] **Step 3: Cài đặt** theo `khong-gian.html` (`sector-cards`, `service-list`).
- [ ] **Step 4: Build, chạy verify** — Expected: PASS. Mở header: bảng menu rộng liệt kê đúng bốn trang.
- [ ] **Step 5: Commit** `P05-T03: tong quan khong gian va dich vu`.

### Task 6: Giới thiệu (P05-T02)

**Files:**

- Create: `Site/AboutPageView.cs`; Modify: `Views/aboutPage.cshtml`; Test: `scripts/verify-development.ps1`

**Interfaces:**

- Produces: `AboutPageViewFactory.Create(AboutPage page, SiteContext site, string ctaTitle, string ctaLabel)` →
  `AboutPageView(BannerView Banner, IHtmlEncodedString? Positioning, IReadOnlyList<string> EventTypes,
IHtmlEncodedString? Capability, IReadOnlyList<FactView> Stats, IReadOnlyList<NewsCardView> Featured,
IReadOnlyList<PartnerView> Partners, CtaView? Cta)`.

Loại sự kiện hiện `DisplayName` theo ngôn ngữ, trống thì tên node. Section `id`: `loai-su-kien`, `nang-luc`, `tieu-bieu`,
`doi-tac`.

- [ ] **Step 1: Thêm kiểm tra** — với mỗi ngôn ngữ, `/about/` có `loai-su-kien`, `nang-luc`, `tieu-bieu`, liên kết
      `sample-article`, đúng một `h1`, và không có `id="doi-tac"` (đối tác mẫu chưa được công bố).
- [ ] **Step 2: Chạy verify** — Expected: FAIL thiếu `loai-su-kien`.
- [ ] **Step 3: Cài đặt** theo `gioi-thieu.html`.
- [ ] **Step 4: Build, chạy verify** — Expected: PASS.
- [ ] **Step 5: Commit** `P05-T02: trang gioi thieu`.

### Task 7: Trang chủ (P05-T01)

**Files:**

- Create: `Site/HomePageView.cs`, `Frontend/ts/hero-video.ts`
- Modify: `Views/homePage.cshtml`, `Views/layout.cshtml` (lớp `home` cho body, trừ 404), `Frontend/ts/main.ts`
- Test: `scripts/verify-development.ps1`

**Interfaces:**

- Consumes: `ContentViews`, `EventRules.{Featured,Upcoming}`, `SectionRules.PickedOrLatest`.
- Produces: `HomePageViewFactory.Create(HomePage page, SiteContext site, DateTimeOffset now, string ctaTitle, string ctaLabel)`
  → `HomePageView(HeroView Hero, IReadOnlyList<EventCardView> Upcoming, AboutTeaserView? About,
IReadOnlyList<LinkTileView> Spaces, IReadOnlyList<NewsCardView> Past, IReadOnlyList<PartnerView> Partners,
IReadOnlyList<NewsCardView> News, CtaView? Cta)`;
  `HeroView(string Title, string? Subtitle, ImageView? Image, ImageView? MobileImage, string? VideoUrl,
EventCardView? Featured, DateTimeOffset? CountdownTo, string? EventListUrl)`;
  `AboutTeaserView(IHtmlEncodedString? Text, ImageView? Image, IReadOnlyList<FactView> Stats, string? Url)`.

`CountdownTo` lấy từ `EventRules.Evaluate` của sự kiện nổi bật. Section `id`: `sap-dien-ra`, `gioi-thieu-ngan`,
`khong-gian-dich-vu`, `da-to-chuc`, `doi-tac`, `tin-moi`. “Đã tổ chức” dùng `mosaic--feature`; tin mới dùng `news__item`
(chỉ ảnh, ngày, tiêu đề, mô tả ngắn). `hero-video.ts` export `initHeroVideo(): void`: khi `!switchedOff()` thì chèn
`<video muted loop autoplay playsinline>` từ `data-hero-video`; lỗi tải thì gỡ video, giữ ảnh.

- [ ] **Step 1: Thêm kiểm tra**

```powershell
foreach ($language in 'vi', 'en') {
    $main = [regex]::Match((Get-Page "/$language/").Content, '(?s)<main.*</main>').Value
    foreach ($id in 'sap-dien-ra', 'gioi-thieu-ngan', 'khong-gian-dich-vu', 'da-to-chuc', 'tin-moi') {
        Assert-Page ($main -match "id=`"$id`"") "$language trang chu thieu $id."
    }
    Assert-Page ($main -notmatch 'id="doi-tac"') "$language trang chu hien doi tac chua duoc cong bo."
    Assert-Page ($main -match 'class="hero__event"' -and $main -match 'sample-concert') "$language thieu su kien noi bat."
    Assert-Page ([regex]::Matches($main, 'data-countdown-start="2026').Count -eq 0) "$language co dem nguoc da qua."
    Assert-Page ($main -notmatch 'MẪU — nội dung thử|SAMPLE — test content') "$language trang chu hien toan van bai viet."
}
```

- [ ] **Step 2: Chạy verify** — Expected: FAIL “vi trang chu thieu sap-dien-ra.”
- [ ] **Step 3: Cài đặt** theo `trang-chu.html`; giữ nhánh 404 hiện có của view.
- [ ] **Step 4: `npm run check:ts`, build, chạy verify** — Expected: PASS.
- [ ] **Step 5: Commit** `P05-T01: trang chu`.

### Task 8: Kiểm tra nhóm trang và đóng phase (P05-T05)

**Files:**

- Create: `docs/phase-5/bien-ban-kiem-tra.md`, `docs/phase-5/anh/*.jpg`
- Modify: `NHAT-KY-TRIEN-KHAI.md`, `docs/van-hanh/dung-local.md` nếu lệnh đổi

- [ ] **Step 1: `./build.ps1`** (website đã dừng) — Expected: “Tat ca buoc kiem tra bat buoc da dat.”
- [ ] **Step 2: `./scripts/verify-development.ps1`** — Expected: các dòng PASS.
- [ ] **Step 3: Luồng xuất bản qua Management API** (sửa mô tả ngắn Hội trường lớn rồi khôi phục): lưu nháp thì `/vi`,
      `/en` không đổi; xuất bản thì đổi cả hai; gỡ xuất bản `sample-article` thì biến khỏi Trang chủ, Giới thiệu; khôi
      phục. — Expected: đúng như mô tả.
- [ ] **Step 4: Trình duyệt** — bốn loại trang, VI/EN, rộng 360, 390, 768, 1024, 1440, 1920: `scrollWidth <= innerWidth`;
      bàn phím qua ô lưới và hộp xem ảnh; chụp ảnh đại diện; thử năm mục Review Focus.
- [ ] **Step 5: Ghi biên bản, cập nhật checklist, bảng tổng hợp, báo cáo phase** (trạng thái “Hoàn thành kỹ thuật — chờ
      nội dung/duyệt”, nêu DL-04, 07, 11–15), chạy `node scripts/check-tracking.mjs` — Expected: PASS.
- [ ] **Step 6: Commit** `P05-T05: bien ban kiem tra va dong phase 5`.

Sau Task 8: một lượt rà soát độc lập cả nhánh, sửa lỗi nghiêm trọng và quan trọng, báo cáo trong chat và chờ duyệt.
Không push hoặc mở pull request khi chưa được yêu cầu.
