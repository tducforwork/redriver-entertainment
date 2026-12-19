# Phase 3 Mô hình nội dung, ngôn ngữ và quản trị — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Cấu trúc CMS hai ngôn ngữ, bốn nhóm quyền và luật chặn xuất bản; database trống dựng lại được từ Git.

**Architecture:** uSync giữ cấu trúc (file trong Git là nguồn gốc). Cấu trúc được tạo một lần bằng script gọi Management API,
script để ở scratchpad. Phần uSync không làm được (nhóm người dùng, luật xuất bản) viết bằng C#; cây trang mẫu do script
trong repo dựng.

**Tech Stack:** Umbraco 17.8.2, uSync 17.6.4, .NET theo `global.json`, xUnit, Node 24.

**Spec:** [thiết kế Phase 3](../specs/2026-12-19-phase-3-mo-hinh-noi-dung-design.md). Đọc cả hai.

**Nguồn chép:** `C:\asp\redriver-website` commit `d8fdd6e` (chỉ đọc, không sửa). Đổi `RedRiver.Web|Core` thành
`RedRiver.Entertainment.Web|Core`; ghi file đã chép vào nhật ký.

## Global Constraints

- `vi-VN` mặc định, `en-US`; cả hai bắt buộc. Gốc `/` chuyển về `/vi/`, giữ chuỗi truy vấn.
- uSync chỉ ghi nhóm `Settings`; không sửa file uSync bằng tay; Staging/Production `ExportOnSave = None`, không tự nhập.
- Alias tiếng Anh camelCase, tên hiển thị tiếng Việt. Phase này không tạo Template.
- Không nội dung, media, tài khoản, mật khẩu, token trong Git, log hoặc chat.
- Script gọi API chỉ chạy với `https://localhost:<cổng>`; dữ liệu mẫu ghi rõ `MẪU`.
- Tài khoản thử đọc từ user secrets hoặc sinh ngẫu nhiên, lưu ngoài repo.
- Không xóa database (kể cả `RedRiverEntClean`) khi người dùng chưa đồng ý.
- Format mọi file sửa; mỗi task kết thúc bằng `npm run check` hoặc `./build.ps1` đạt, cập nhật checklist nhật ký, commit
  trên nhánh `phase-3` (không push).

## Review Focus

1. Liên kết vé ngoài kiểu `www.abc.vn`, `javascript:…` hoặc chỉ có khoảng trắng phải bị chặn (Task 5).
2. Chế độ vé, đối tác đọc từ giá trị Umbraco thật (dropdown là mảng JSON, picker là chuỗi `umb://`), không phải chữ trần
   (Task 5).
3. Chạy script seed lần hai không tạo trùng, không ghi đè nội dung đã sửa (Task 6).
4. Script seed bị trỏ vào máy chủ không phải `localhost` phải dừng trước khi gửi mật khẩu (Task 1).
5. Database mới chưa nhập xong uSync mà migration nhóm đã chạy: khởi động không lỗi, đủ bốn nhóm (Task 8).

## Bảng alias (các phase sau dựa vào)

Compositions: `compSeo` (`seoTitle`, `seoDescription`, `seoShareTitle` V; `seoImage`, `seoNoIndex` C), `compUrl`
(`umbracoUrlName` V), `compHero` (`heroTitle`\*, `heroCaption` V; `heroImage`, `heroImageMobile` C), `compCta` (`ctaTitle`,
`ctaText`, `ctaLabel` V; `ctaImage`, `ctaNeed`, `ctaTopic` C).

Khối: `blockStat` (`value`, `label` V; `source`_, `reviewedAt`_ C), `blockSpec` (`label`, `value` V; `source`_,
`reviewedAt`_ C), `blockServiceCard` (`title`_, `text` V; `image` C), `blockImageText` (`title`, `text` V; `image` C),
`blockFaq` (`question`_, `answer`_ V), `blockGalleryItem` (`image`_ C; `caption` V), `blockVideo` (`youtubeUrl`\*, `poster`
C; `title` V).

Trang (`compSeo` + `compUrl` mọi loại; `compHero` mọi loại trừ `homePage`):

| Alias                    | Trường riêng (khối ≤ số tối đa)                                                                                                                                                          | Con được phép     |
| ------------------------ | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------- |
| `homePage` + `compCta`   | `brandTitle`, `brandSubtitle`, `aboutText`, `heroImage`, `heroImageMobile`, `heroVideo`, `aboutImage`, `stats` (`blockStat` 4), `pastItems` (3), `partners` (12), `newsItems` (3)        | các trang cấp một |
| `aboutPage` + `compCta`  | `positioning`, `capability`, `eventTypes`, `stats` (4), `featuredItems` (6), `partners` (12)                                                                                             | —                 |
| `spacesPage` + `compCta` | `lead`, `services` (`blockServiceCard` 8)                                                                                                                                                | `spacePage`       |
| `spacePage` + `compCta`  | `summary`\*, `description`, `tileImage`, `eventTypes`, `specs` (`blockSpec` 8), `amenities` (`blockServiceCard` 8), `gallery` (`blockGalleryItem`+`blockVideo` 24), `faq` (`blockFaq` 8) | —                 |
| `eventListPage`          | `lead`, `emptyMessage`                                                                                                                                                                   | `eventPage`       |
| `eventPage`              | bảng dưới                                                                                                                                                                                | —                 |
| `newsListPage`           | `lead`, `featuredArticle` (1)                                                                                                                                                            | `articlePage`     |
| `articlePage`            | `summary`_, `body`_, `coverImage`_, `publishedOn`_, `category`\*, `images` (`blockGalleryItem` 12), `relatedEvent`, `relatedSpace`                                                       | —                 |
| `galleryPage`            | `lead`                                                                                                                                                                                   | `albumPage`       |
| `albumPage`              | `coverImage`_, `albumDate`_, `relatedEvent`, `gallery` (60)                                                                                                                              | —                 |
| `contactPage`            | `invitation`, `locations` (3)                                                                                                                                                            | —                 |
| `policyPage`             | `body`_, `updatedOn`_                                                                                                                                                                    | —                 |

`eventPage`: `summary`_, `program`, `rules`, `ageLimit` (V); `startAt`_, `endAt`_, `doorsAt`, `venue`_ (`location` hoặc
`spacePage`), `eventType`_, `posterImage`_, `bannerImage`, `artists` (12), `ticketMode`\*, `externalTicketUrl`,
`noTicketDisplay`, `showCountdown`, `featured`, `album` (C); `faq` (8, V).

Dữ liệu: `dataFolder` (con: bốn loại dưới, `redirectRecord`, `dataFolder`), `location` (`address` V, `mapUrl`), `partner`
(`logo`_, `link`, `publishAllowed`), `artist` (`photo`; `role`, `bio` V), `eventType` (`displayName`_ V),
`redirectRecord` (`oldUrl`_, `newUrl`, `statusCode`_), `siteSettings` (`logo`, `brandName`, `legalName`, `address` V,
`hotline`, `email`, `facebookUrl`, `youtubeUrl`, `groupUrl`, `defaultSeoDescription` V).

Giá trị dropdown cố định: `ticketMode` = `Không bán vé` | `Đặt chỗ trên website` | `Liên kết ngoài`; `noTicketDisplay` =
`Không hiện gì` | `Vào cửa tự do` | `Nút liên hệ`; `ctaNeed` = sáu “Nhu cầu” ở spec 5.1; `category` = ba nhóm ở spec 5.3;
`statusCode` = `301` | `410`. Data Type tự tạo đặt tên tiền tố `RRE `.

---

### Task 1: uSync, kiểm tra cấu trúc và client Management API (P03-T06 nền)

**Files:**

- Modify: `Directory.Packages.props`, `src/RedRiver.Entertainment.Web/RedRiver.Entertainment.Web.csproj`, hai
  `packages.lock.json`, `appsettings{,.Development,.Staging,.Production}.json`, `package.json`, `build.ps1`
- Create: `scripts/check-usync.mjs`, `scripts/check-usync.test.mjs` (chép), `scripts/management-api.mjs`,
  `scripts/management-api.test.mjs`

**Interfaces:**

- Produces: `assertLocalhost(baseUrl: string): URL`; `connect({ baseUrl, email, password }): Promise<Api>` với
  `Api.request(method, path, body?) -> { status, data, headers }` (path tính từ `/umbraco/management/api/v1`);
  `readAdminSecrets(): { email, password }` từ user secrets; lệnh `npm run check:usync`.

- [ ] **Step 1: Test client**

```js
test("chỉ nhận https://localhost", () => {
  assert.equal(assertLocalhost("https://localhost:44397").port, "44397");
  for (const url of [
    "http://localhost:5180",
    "https://localhost.example.com",
    "https://staging.example.com",
    "https://x@example.com",
  ])
    assert.throws(() => assertLocalhost(url));
});
```

- [ ] **Step 2:** `node --test scripts/management-api.test.mjs` → FAIL (chưa có module).
- [ ] **Step 3:** Viết `management-api.mjs`: `connect` gọi `assertLocalhost` trước mọi request; đăng nhập
      `security/back-office/login`, rồi OAuth authorization code + PKCE (`client_id=umbraco-back-office`, redirect
      `/umbraco/oauth_complete`), giữ cookie. Không log mật khẩu, cookie, token. Chạy Node với `--use-system-ca`.
- [ ] **Step 4:** Test → PASS.
- [ ] **Step 5:** Chép `check-usync.mjs` và test, đổi đường dẫn web; thêm script `check:usync`, thêm vào `check` và một
      bước `Invoke-Step` trong `build.ps1` sau “Kiem tra TypeScript”.
- [ ] **Step 6:** Thêm package `uSync` 17.6.4; cấu hình: chung `ExportOnSave=Settings`, `ImportAtStartup=None`,
      `ExportAtStartup=None`, `ImportOnFirstBoot=false`, `DictionaryHandler.Group=Settings`; Development
      `ImportOnFirstBoot=true` (nhóm Settings) và `UmbracoApplicationUrl=https://localhost:44397`; Staging/Production
      `ExportOnSave=None`. `dotnet restore --force-evaluate`.
- [ ] **Step 7:** `./build.ps1` đạt; chạy `scripts/start-admin.ps1`, gọi `connect` rồi `GET /user/current` → 200 (thử thật
      luồng đăng nhập; nếu không đạt, sửa client trước khi làm task sau). `dotnet list package --vulnerable` sạch.
- [ ] **Step 8:** Commit `P03-T06: uSync, check-usync va client Management API`.

### Task 2: Ngôn ngữ, Dictionary và chuyển `/` (P03-T04)

**Files:**

- Modify: `src/RedRiver.Entertainment.Web/Program.cs`, `scripts/verify-development.ps1`
- Create (uSync ghi): `uSync/v17/Languages/*`, `uSync/v17/Dictionary/*`
- Create (ngoài repo): `<scratchpad>/schema/01-ngon-ngu.mjs`

**Interfaces:**

- Consumes: `connect`, `readAdminSecrets`.
- Produces: khóa Dictionary `Nav.{About,Spaces,Events,News,Gallery,Contact}`,
  `TicketStatus.{Soon,Open,SoldOut,Past,None}`, `Button.*`, `Form.*`, `Message.*`.

- [ ] **Step 1:** Thêm kiểm tra vào `verify-development.ps1`: `GET /?a=1` không theo chuyển hướng trả 302,
      `Location` = `/vi/?a=1`. Chạy → FAIL.
- [ ] **Step 2:** `app.MapGet("/", …)` như `Program.cs` redriverco, đặt trước `UseUmbraco`. Chạy lại → PASS.
- [ ] **Step 3:** Script tạo `vi-VN` (mặc định, bắt buộc), `en-US` (bắt buộc; đổi ngôn ngữ cài sẵn, không để thừa
      `en-US` mặc định) và Dictionary. Chữ hai ngôn ngữ lấy nguyên từ cặp `data-vi`/`data-en` của
      `docs/phase-1/prototype/src/{partials,pages}`; phạm vi: menu, header, footer, breadcrumb, nút, năm nhãn trạng thái vé,
      nhãn và thông báo form đặt chỗ, trạng thái rỗng và lỗi.
- [ ] **Step 4:** Kiểm tra: `GET /language` đúng hai ngôn ngữ, cờ mặc định/bắt buộc đúng; mọi mục Dictionary đủ hai giá
      trị; file xuất hiện trong `uSync/v17`; `npm run check:usync` đạt.
- [ ] **Step 5:** Commit `P03-T04: hai ngon ngu, Dictionary, chuyen / ve /vi`.

### Task 3: Data Type, Compositions và khối (P03-T02)

**Files:** Create (ngoài repo) `<scratchpad>/schema/02-khoi.mjs`; uSync ghi `DataTypes/*`, `ContentTypes/{comp,block}*`.

**Interfaces:** Produces bốn composition, bảy element type theo bảng alias; Data Type Block List cho từng cặp (loại khối,
số tối đa) trong bảng.

- [ ] **Step 1:** Script tạo thư mục loại `Phần ghép`, `Khối`; Data Type (rich text giới hạn: đậm, nghiêng, H2, H3, danh
      sách, liên kết; media picker một ảnh có điểm lấy nét; dropdown; Block List), composition, element type. Trường V đặt
      `variesByCulture`; khối biến thể ở cấp khối. Script bỏ qua thứ đã có.
- [ ] **Step 2:** Kiểm tra: chạy lần hai tạo 0 mục; mỗi Data Type Block List đọc lại đúng danh sách khối và `max`;
      `npm run check:usync` (chưa tính model) không báo thư mục hay template.
- [ ] **Step 3:** Commit `P03-T02: compositions, element types, data types`.

### Task 4: Loại trang, dữ liệu dùng chung và model (P03-T01, T03 phần cấu trúc)

**Files:** Create (ngoài repo) `<scratchpad>/schema/03-trang.mjs`; uSync ghi `ContentTypes/*`; sinh
`src/RedRiver.Entertainment.Web/Models/Generated/*.generated.cs`.

**Interfaces:** Produces mọi loại trang và dữ liệu theo bảng alias; model `RedRiver.Entertainment.Web.Models`.

- [ ] **Step 1:** Script tạo thư mục `Trang`, `Dữ liệu`; loại, trường, picker lọc đúng loại (`venue`, `partners`,
      `artists`…), con được phép, `homePage` và `dataFolder`, `siteSettings` được tạo ở gốc; `eventPage` và loại dữ liệu
      không có template.
- [ ] **Step 2:** `POST /models-builder/build`, rồi `npm run check:usync` → PASS (model khớp uSync), `dotnet build` 0 lỗi.
- [ ] **Step 3:** Đối chiếu section ở kế hoạch website mục 3 với trường: ghi bảng vào
      `docs/phase-3/doi-chieu-section.md` (section → trường hoặc “tự động”/“phase sau”); không còn dòng trống.
- [ ] **Step 4:** `./build.ps1` đạt; commit `P03-T01: document types va model`.

### Task 5: Luật chặn xuất bản (P03-T01, spec 5.4)

**Files:**

- Create: `src/RedRiver.Entertainment.Core/Content/{ContentAliases,PublishRules,PickerValues}.cs`,
  `src/RedRiver.Entertainment.Web/Content/PublishGuard.cs`,
  `tests/RedRiver.Entertainment.Core.Tests/{PublishRulesTests,PickerValuesTests}.cs`

**Interfaces:**

- Produces: `PublishRules.EventTimes(DateTime? start, DateTime? end, DateTime? doors): string?`,
  `PublishRules.ExternalTicket(string? mode, string? url): string?`,
  `PublishRules.PartnersNotAllowed(IEnumerable<(string Name, bool Allowed)>): string?` (null là hợp lệ);
  `PickerValues.Documents(string?): IReadOnlyList<Guid>`, `PickerValues.DropdownSingle(string?): string?`.

- [ ] **Step 1: Test**

```csharp
var t = new DateTime(2027, 1, 16, 20, 0, 0);
Assert.NotNull(PublishRules.EventTimes(t, t, null));              // kết thúc không sau bắt đầu
Assert.NotNull(PublishRules.EventTimes(t, t.AddHours(2), t.AddMinutes(1)));
Assert.Null(PublishRules.EventTimes(t, t.AddHours(2), t));
Assert.Null(PublishRules.EventTimes(t, t.AddHours(2), null));
foreach (var bad in new[] { null, "", "  ", "www.abc.vn", "/ve", "javascript:alert(1)", "ftp://abc.vn" })
    Assert.NotNull(PublishRules.ExternalTicket("Liên kết ngoài", bad));
Assert.Null(PublishRules.ExternalTicket("Liên kết ngoài", "https://ticketbox.vn/a"));
Assert.Null(PublishRules.ExternalTicket("Không bán vé", null));
Assert.Contains("B", PublishRules.PartnersNotAllowed([("A", true), ("B", false)]));
Assert.Equal("Liên kết ngoài", PickerValues.DropdownSingle("[\"Liên kết ngoài\"]"));
Assert.Null(PickerValues.DropdownSingle("[]"));
var id = Guid.NewGuid();
Assert.Equal([id], PickerValues.Documents($"umb://document/{id:N},rac,"));
```

- [ ] **Step 2:** `dotnet test` → FAIL.
- [ ] **Step 3:** Viết luật (thông báo tiếng Việt), rồi `PublishGuard` theo mẫu redriverco trên
      `ContentPublishingNotification`: `eventPage` kiểm giờ và liên kết; `homePage`, `aboutPage` kiểm `partners`
      (`publishAllowed`).
- [ ] **Step 4:** Test → PASS. Trên database dev, xuất bản qua API một sự kiện và một trang vi phạm từng lỗi → HTTP 400
      có thông báo; lưu nháp vẫn được.
- [ ] **Step 5:** Commit `P03-T01: chan xuat ban su kien va doi tac khong hop le`.

### Task 6: Cây trang mẫu (P03-T03, T04)

**Files:** Create `scripts/seed-noi-dung.mjs`, `scripts/seed-noi-dung.test.mjs`.

**Interfaces:**

- Consumes: `connect`, `readAdminSecrets`, bảng alias.
- Produces: `SEED_NODES` (mảng `{ id, parentId, type, nameVi, nameEn, slug }`, `id` GUID cố định);
  `plan(existingIds: Set<string>): Node[]` trả các node còn thiếu theo thứ tự cha trước con; `SITE_SETTINGS_ID`.

- [ ] **Step 1: Test:** `plan(new Set())` trả đủ node, mọi `parentId` đứng trước con; `plan(allIds)` rỗng; `id` và cặp
      (`parentId`, `slug`) không trùng; slug khớp kế hoạch website mục 2.2 (`about`, `spaces`, `spaces/{grand-hall,vip-rooms,
bar,equipment}`, `events`, `news`, `gallery`, `contact`, `privacy`, `terms`).
- [ ] **Step 2:** `node --test scripts/seed-noi-dung.test.mjs` → FAIL; viết script; → PASS.
- [ ] **Step 3:** Script tạo node còn thiếu (lưu nháp hai ngôn ngữ, dữ liệu ghi `MẪU`, gồm một `location`, `eventType`,
      `artist`, `eventPage`), gắn hostname `/vi`, `/en` cho trang chủ. Node đã có thì không đụng.
- [ ] **Step 4:** Chạy hai lần: lần hai tạo 0. Qua API: tạo `eventPage` dưới `newsListPage` bị từ chối; URL node dữ liệu
      trả 404; xuất bản trang thiếu bản tiếng Anh bị chặn; sửa nháp trang đã xuất bản không đổi bản xuất bản.
- [ ] **Step 5:** Commit `P03-T03: script dung cay trang mau`.

### Task 7: Nhóm quyền và thông báo duyệt (P03-T05)

**Files:**

- Create: `src/RedRiver.Entertainment.Core/Security/EditorialRoles.cs`,
  `src/RedRiver.Entertainment.Web/Migrations/EntertainmentMigrationPlan.cs`,
  `tests/RedRiver.Entertainment.Core.Tests/EditorialRolesTests.cs`
- Modify: `scripts/seed-noi-dung.mjs`

**Interfaces:**

- Produces: `EditorialRoles.{Editor,Reviewer,TicketManager,TicketViewer,All}` alias `rrEditor`, `rrReviewer`,
  `rrTicketManager`, `rrTicketViewer`; plan `RedRiver.Entertainment.Web`, bước `rre-user-groups-1`.

- [ ] **Step 1: Test:** `All` đúng bốn alias; `Editor` không có `Publish`, `Unpublish`, `Delete`, `Move`; hai nhóm vé có
      `Sections` và `Permissions` rỗng; không nhóm nào có `Permissions`, `CultureAndHostnames`, `PublicAccess`. → FAIL.
- [ ] **Step 2:** Chép `EditorialRoles.cs` và `CreateEditorialUserGroups` từ redriverco, bỏ `Consult`, thêm hai nhóm vé
      (không gán nút gốc nội dung, media). Test → PASS. Nếu Umbraco từ chối nhóm không có khu vực: dừng, báo người dùng.
- [ ] **Step 3:** Seed đặt quyền theo node trên `SITE_SETTINGS_ID`: `rrEditor`, `rrReviewer` chỉ `Read`; chạy lại không
      đổi gì.
- [ ] **Step 4:** Tạo bốn tài khoản thử (mật khẩu ngẫu nhiên, chỉ giữ ở scratchpad), thử qua API: biên tập viên xuất bản,
      gỡ, xóa → 403; biên tập viên và người duyệt lưu `siteSettings` → 403; nhóm vé đọc nội dung, media, người dùng → 403.
      Ghi bảng kết quả vào `docs/phase-3/ma-tran-quyen.md`.
- [ ] **Step 5:** Thông báo: đặt `Umbraco__CMS__Global__Smtp__DeliveryMethod=SpecifiedPickupDirectory` và thư mục ở
      scratchpad bằng biến môi trường cho lần chạy; người duyệt đăng ký “update” ở Tin tức, biên tập viên lưu → có một file
      email. Ghi kết quả cùng file trên.
- [ ] **Step 6:** Commit `P03-T05: nhom quyen va thu quy trinh duyet`.

### Task 8: Nghiệm thu, tài liệu và báo cáo (P03-T06)

**Files:** Create `docs/van-hanh/quy-trinh-schema.md`, `docs/phase-3/bien-ban-kiem-tra.md`; Modify
`docs/van-hanh/dung-local.md`, `NHAT-KY-TRIEN-KHAI.md`, `KE-HOACH-WEBSITE-RED-RIVER-ENTERTAINMENT.md` (mục 4.4: FAQ là
khối trong trang).

- [ ] **Step 1:** Database trống `RedRiverEntRebuild`: truyền chuỗi kết nối bằng biến môi trường cho riêng lần chạy (không
      chạy `Initialize-Development.ps1 -Database`). Đợi log uSync first boot; kiểm số ngôn ngữ, Data Type, loại, Dictionary
      bằng database dev; đủ bốn nhóm; log khởi động không có lỗi. Khởi động lại và Report/Import lần hai: 0 thay đổi, `git
status` sạch.
- [ ] **Step 2:** Chạy bảy mục nghiệm thu ở spec mục 7, ghi từng kết quả vào biên bản; mục chưa kiểm được ghi rõ.
- [ ] **Step 3:** Viết quy trình schema theo bản redriverco (đổi cấu trúc, database mới, triển khai, đặt quyền
      `siteSettings` trên máy chủ); cập nhật hướng dẫn local (seed, uSync); ghi thay đổi phạm vi FAQ ở nhật ký mục 6.
- [ ] **Step 4:** `./build.ps1` đạt; cập nhật checklist, bảng tổng hợp, báo cáo kết thúc phase theo mẫu;
      `node scripts/check-tracking.mjs` đạt. Phase chỉ “Hoàn thành” sau lượt CI (hỏi người dùng trước khi push).
- [ ] **Step 5:** Commit `P03-T06: nghiem thu va bao cao Phase 3`.
