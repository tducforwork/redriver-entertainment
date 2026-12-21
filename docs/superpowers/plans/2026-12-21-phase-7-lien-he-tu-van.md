# Phase 7 — Liên hệ và form tư vấn: Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Khách gửi yêu cầu tư vấn từ trang Liên hệ; yêu cầu lưu trước, email gửi sau qua hàng đợi dùng chung; nhân viên
xử lý trong mục "Tư vấn" của Backoffice.

**Architecture:** Quy tắc kiểm tra, chọn người nhận, thử lại, lọc là hàm thuần ở `Core` (có unit test, nhận giờ làm
tham số). `Web` chứa lớp SQL (NPoco), controller, worker nền, SMTP và giao diện Backoffice, chép có chọn lọc từ redriverco.
Hàng đợi email không biết gì về tư vấn để Phase 8 dùng lại.

**Tech Stack:** Umbraco 17, ASP.NET Core, NPoco qua `IUmbracoDatabaseFactory`, xUnit, TypeScript (esbuild), web component
Backoffice (`@umbraco-cms/backoffice`), PowerShell 7.

**Spec:** `docs/superpowers/specs/2026-12-21-phase-7-lien-he-tu-van-design.md`

## Global Constraints

- Nhánh `phase-7`. Không sửa redriverco, không dùng chung database. Nguồn sao chép: redriverco `9a80ed4`; ghi file nguồn
  trong nhật ký. Đổi namespace `RedRiver.*` thành `RedRiver.Entertainment.*`.
- **Mã nhu cầu là mã đã có ở `ContactLinks.NeedCode` (Phase 4–5):** `hall`, `vip`, `full-service`, `artist`,
  `ticket-support`, `general`. Spec mục 4.1 ghi sáu mã khác; plan này sửa spec cho khớp mã đang dùng trên liên kết, và
  nhật ký ghi đính chính. Không tự đổi mã trên liên kết.
- `Project Ticketing` không tham chiếu Umbraco. `Core` không đọc đồng hồ và không tham chiếu Umbraco.
- Không thêm loại trang CMS. Thiếu trường thì dừng và hỏi.
- Công tắc `Consult:AcceptSubmissions` mặc định **tắt**; chỉ bật ở `appsettings.Development.json`.
- Giới hạn: thân yêu cầu 65536 byte; tần suất 10 lượt / 10 phút theo IP; thử lại 1, 5, 30 phút (tối đa 4 lần gửi).
- SMTP chỉ ở cấu hình máy chủ. Không in, không ghi vào repo hay log: SMTP, tên, email, điện thoại, nội dung khách. Log chỉ
  có id, mã kết quả, loại lỗi.
- Thao tác ghi vào database dev ngoài dữ liệu thử "MẪU"/"SAMPLE", hoặc gửi email thật, phải được người dùng đồng ý trong
  chat ngay trước khi chạy. Thử SMTP bằng máy chủ giả cục bộ.
- Format theo mục 4.11 kế hoạch website; `dotnet test` và `npm run check` trước mỗi commit có mã.

## Review Focus

1. Có điện thoại, không có email (và ngược lại): gửi được; thiếu cả hai: lỗi trường (Task 1).
2. Xuống dòng trong họ tên, chủ đề, email: bị loại, không chèn được tiêu đề email (Task 1, 4).
3. Nhấn gửi hai lần, tải lại sau khi gửi, hai tab dùng cùng `key`: chỉ một bản ghi (Task 2, 3).
4. SMTP lỗi hoặc tắt: yêu cầu vẫn lưu, khách thấy xác nhận, Backoffice cảnh báo, thử lại được (Task 2, 4, 6).
5. Hai tiến trình cùng nhận một email: chỉ một gửi (Task 2, 3).
6. `?topic=`, `?need=` lạ, quá dài hoặc chứa HTML: bỏ qua, không lộ ra trang (Task 5).
7. Biên tập viên, Người duyệt, nhóm vé gọi API Tư vấn: 403 và không thấy khu vực (Task 6).

---

## Cấu trúc file

| File                                                                                                                                                 | Việc                                      |
| ---------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------- |
| `Core/Consult/{ConsultNeeds,ConsultForm,ConsultModels,ConsultSubmission,ConsultRecipients,ConsultFilter,ConsultMail,IConsultStore,IConsultAdmin}.cs` | Quy tắc tư vấn, chép và sửa từ redriverco |
| `Core/Mail/{EmailStatus,EmailRetry,OutboxMessage,IEmailOutbox,IMailSender,EmailDispatcher}.cs`                                                       | Hàng đợi email chung                      |
| `Web/Consult/*` (Rows, Store, Intake, Gate, RateLimiter, Options, Worker, Mailer, Controllers, Composer, Policy)                                     | Hạ tầng                                   |
| `Web/Migrations/EntertainmentMigrationPlan.cs`                                                                                                       | Thêm bước bảng và nhóm quyền              |
| `Web/Views/contactPage.cshtml`, `Web/Site/ContactPageView.cs`, `Frontend/ts/contact.ts`, `Frontend/css/pages/contact.css`                            | Trang Liên hệ                             |
| `Web/Backoffice/consult/*`, `scripts/build-assets.mjs`                                                                                               | Mục "Tư vấn"                              |
| `tests/RedRiver.Entertainment.Core.Tests/*`                                                                                                          | Unit test                                 |
| `docs/phase-7/bien-ban-kiem-tra.md`                                                                                                                  | Biên bản                                  |

---

### Task 1: Quy tắc tư vấn ở Core (P07-T02, T03 phần kiểm tra)

**Files:**

- Create: `src/RedRiver.Entertainment.Core/Consult/{ConsultNeeds,ConsultModels,ConsultForm,ConsultRecipients,ConsultFilter}.cs`
- Test: `tests/RedRiver.Entertainment.Core.Tests/{ConsultFormTests,ConsultRecipientsTests,ConsultFilterTests}.cs`

**Interfaces (Produces):**

- `ConsultNeeds.Codes` = `["hall","vip","full-service","artist","ticket-support","general"]`; `ConsultNeeds.IsValid(string?)`.
- `ConsultInput(Name, Organisation, Email, Phone, Need, Topic, PreferredDate, Guests, Message, Consent, Culture, Source, Key, Trap)` — mọi trường `string?` trừ `Consent` là `bool`.
- `ConsultDraft(Guid Key, string ContentHash, string Name, string? Organisation, string? Email, string? Phone, string Need, string? Topic, DateOnly? PreferredDate, int? Guests, string Message, string Culture, string? Source)`.
- `ConsultCheck(IReadOnlyDictionary<string,string> Errors, ConsultDraft? Draft, bool IsTrapped)`.
- `ConsultForm.Check(ConsultInput input, DateOnly today) : ConsultCheck`; mã lỗi `required|long|short|format|range`. `ConsultForm.IsEmail(string)`, `LineLimit = 150`.
- `ConsultStatus { New, InProgress, Done, Spam }` (`Core/Consult/ConsultModels.cs`).
- `ConsultRecipients.For(RecipientSettings, string need) : IReadOnlyList<string>`; `RecipientSettings(string? General, IReadOnlyDictionary<string,string?> Needs)`; `Split`, `Invalid`.
- `ConsultFilter(ConsultStatus? Status, string? Need, DateOnly? From, DateOnly? To, string? Search, int Page)` với `Parse(...)`, giới hạn 20 dòng mỗi trang.

- [ ] **Step 1: Viết test.** Dùng `today = new DateOnly(2026, 12, 21)`.

```csharp
// ConsultFormTests
[Fact] Email_only_is_valid()
[Fact] Phone_only_is_valid()
[Fact] Neither_email_nor_phone_reports_required_on_both()   // Errors["email"]=="required" và Errors["phone"]=="required"
[Theory] Rejects_line_break_in_single_line_fields("Name","Topic","Email","Organisation")  // "a\r\nBcc: x" => format
[Theory] Phone_formats("+84 912.345-678" ok; "123" short; "abc" format; 16 chữ số long)
[Fact] Unknown_need_is_format_error()
[Theory] Date_rules("2026-12-20" range; "2026-12-21" ok; "2031-12-22" range; "21/12/2026" format)
[Theory] Guests_rules("0" range; "100001" range; "abc" format; "250" ok)
[Fact] Message_length_10_to_2000()
[Fact] Missing_consent_is_required_error()
[Fact] Trap_filled_sets_IsTrapped_and_no_draft()
[Fact] Invalid_key_guid_is_required_error()
[Fact] Same_content_gives_same_hash_and_different_key_does_not_change_hash()
[Fact] Culture_other_than_vi_en_falls_back_to_vi()
[Fact] Source_keeps_path_only_and_drops_query_and_foreign_host()
// ConsultRecipientsTests (giữ hành vi redriverco)
[Fact] Need_list_replaces_general_not_merges()
[Fact] No_general_means_no_recipients()
[Fact] Split_dedups_case_insensitive_and_skips_non_emails()
// ConsultFilterTests
[Fact] Parse_drops_unknown_status_and_need_and_clamps_page()
```

- [ ] **Step 2: Chạy `dotnet test tests/RedRiver.Entertainment.Core.Tests --filter Consult`.** Mong đợi: lỗi biên dịch/FAIL.
- [ ] **Step 3: Cài đặt** chép từ redriverco `RedRiver.Core/Consult/{ConsultForm,ConsultModels,ConsultRecipients,ConsultFilter}.cs`, đổi `Area` thành `Need`, thêm `PreferredDate`, `Guests`, và `today` làm tham số. Băm nội dung (SHA-256, chuẩn hóa khoảng trắng, chữ thường) gồm họ tên, email, điện thoại, nhu cầu, nội dung; không gồm `Key`.
- [ ] **Step 4: Chạy lại test.** Mong đợi: PASS.
- [ ] **Step 5: Commit** `P07-T02: quy tac kiem tra va chon nguoi nhan o Core`.

---

### Task 2: Hàng đợi email dùng chung ở Core (P07-T04 phần quy tắc)

**Files:**

- Create: `src/RedRiver.Entertainment.Core/Mail/{EmailStatus,EmailRetry,OutboxMessage,IEmailOutbox,IMailSender,EmailDispatcher}.cs`
- Create: `src/RedRiver.Entertainment.Core/Consult/ConsultMail.cs`
- Test: `tests/RedRiver.Entertainment.Core.Tests/{EmailRetryTests,EmailDispatcherTests,ConsultMailTests}.cs`

**Interfaces (Produces):**

- `EmailStatus { Pending, Sending, Sent, Failed }`.
- `EmailRetry.MaxAttempts == 4`; `AfterFailure(int attempts, DateTime nowUtc) : (EmailStatus Status, DateTime? NextUtc)` — `attempts` 1..3 → `Pending` sau 1, 5, 30 phút; từ 4 → `Failed`.
- `OutboxMessage(Guid Id, string Kind, Guid Reference, IReadOnlyList<string> To, string? ReplyTo, string Subject, string Body, string? Html)`; `OutboxJob(OutboxMessage Message, int Attempts)`.
- `IEmailOutbox`: `ClaimAsync(DateTime nowUtc, TimeSpan lease, CancellationToken) : Task<OutboxJob?>` (nhận việc có khóa), `MarkSentAsync(Guid id, DateTime nowUtc, ct)`, `MarkFailureAsync(Guid id, EmailStatus status, DateTime? nextUtc, string errorCode, ct)`.
- `IMailSender.SendAsync(OutboxMessage, CancellationToken)`.
- `EmailDispatcher(IEmailOutbox, IMailSender, TimeProvider)`: `RunOnceAsync(ct) : Task<bool>` (true nếu có việc); `ErrorCode(Exception) : string` chỉ trả tên loại lỗi.
- `ConsultMail.Compose(ConsultDraft draft, IReadOnlyList<string> to, string backofficeUrl, string needLabel) : MailDraft` — `MailDraft(To, ReplyTo, Subject, Body, Html)`; `ReplyTo` chỉ khi email khách hợp lệ; tiêu đề một dòng, cắt 150 ký tự; HTML mã hóa mọi trường khách.

- [ ] **Step 1: Viết test.**

```csharp
[Theory] EmailRetry_schedule(1→+1m, 2→+5m, 3→+30m, 4→Failed, 5→Failed)
[Fact] Dispatcher_sends_marks_Sent_and_returns_true()
[Fact] Dispatcher_returns_false_when_queue_empty()
[Fact] Dispatcher_failure_schedules_retry_with_error_code_only()   // MarkFailureAsync nhận "SmtpException", không có nội dung thư
[Fact] Dispatcher_fourth_failure_marks_Failed()
[Fact] Dispatcher_does_not_catch_cancellation()
[Fact] ConsultMail_subject_has_no_line_breaks_even_when_topic_does()
[Fact] ConsultMail_html_encodes_script_in_message()
[Fact] ConsultMail_reply_to_only_when_email_valid()
[Fact] ConsultMail_body_has_need_date_and_guests_when_present()
```

Dùng `FakeOutbox`, `FakeSender` tự viết trong file test; giờ dùng `FakeTimeProvider` nếu gói đã có, không thì lớp tự viết.

- [ ] **Step 2: Chạy** `dotnet test tests/RedRiver.Entertainment.Core.Tests --filter "Email|ConsultMail"`. Mong đợi: FAIL.
- [ ] **Step 3: Cài đặt** chép có chọn lọc `EmailRetry`, `ConsultDispatcher` (tách phần tư vấn ra), `ConsultMail`, `ConsultMailHtml`; bỏ `IConsultMailer` thay bằng `IMailSender`.
- [ ] **Step 4: Chạy lại.** Mong đợi: PASS.
- [ ] **Step 5: Commit** `P07-T04: hang doi email dung chung o Core`.

---

### Task 3: Bảng, migration và lớp lưu trữ SQL (P07-T04)

**Files:**

- Create: `src/RedRiver.Entertainment.Web/Consult/{ConsultRows,SqlConsultStore,SqlConsultStore.Admin,SqlEmailOutbox,ConsultSettingsStore}.cs`
- Create: `src/RedRiver.Entertainment.Core/Consult/{IConsultStore,IConsultAdmin,ConsultSubmission}.cs`
- Modify: `src/RedRiver.Entertainment.Web/Migrations/EntertainmentMigrationPlan.cs`

**Interfaces:**

- Consumes: `ConsultDraft`, `ConsultFilter`, `ConsultStatus`, `OutboxMessage`, `IEmailOutbox` (Task 1–2).
- Produces:
  - `SubmitOutcome { Created, Duplicate }`; `ConsultSubmission(IConsultStore, TimeProvider).SubmitAsync(ConsultDraft draft, OutboxMessage? mail, CancellationToken) : Task<SubmitOutcome>` chỉ gọi `CreateAsync` với giờ hiện tại.
  - `IConsultStore.CreateAsync(ConsultDraft draft, DateTime nowUtc, OutboxMessage? mail, CancellationToken) : Task<SubmitOutcome>` — **một giao dịch** ghi `rrConsultRequest` và `rrEmailOutbox`; `Key` hoặc băm nội dung trùng trong 10 phút trả `Duplicate`, không ghi gì.
  - `IConsultAdmin`: `ListAsync(ConsultFilter, ct) : Task<ConsultPage>`, `GetAsync(Guid, ct)`, `SetStatusAsync(Guid, ConsultStatus, string? note, string actor, DateTime nowUtc, ct)`, `ResendAsync(Guid, nowUtc, ct)` (đặt email lỗi về `Pending`, `Attempts` về 0), `PendingFailures(ct) : Task<int>`.
  - `ConsultSettingsStore.GetAsync/SaveAsync(RecipientSettings)` — một dòng JSON ở `rrConsultSettings`.
  - `SqlEmailOutbox : IEmailOutbox` — `ClaimAsync` nhận việc bằng một câu `UPDATE ... OUTPUT` có điều kiện (`Pending` và đến hạn, hoặc `Sending` đã quá hạn khóa), nên hai tiến trình không nhận cùng một dòng.
- Bước migration mới `To<CreateConsultTables>("rre-consult-1")` và `To<CreateConsultAccess>("rre-consult-2")` (nhóm ở Task 6, thêm ở đó).
- Chỉ mục duy nhất `UX_rrConsultRequest_key`; chỉ mục `IX_rrEmailOutbox_status_next`.

- [ ] **Step 1: Viết bước migration và lớp hàng (NPoco).** Cột theo spec mục 5; tên bảng hằng `Name` trong từng lớp hàng. Ngày dự kiến kiểu `date`, null được.
- [ ] **Step 2: Viết `SqlConsultStore`, `SqlEmailOutbox`, `ConsultSettingsStore`.** Dùng `IUmbracoDatabaseFactory.CreateDatabase()` và `BeginTransaction()`; mọi tham số qua NPoco, không nối chuỗi.
- [ ] **Step 3: Build.** `dotnet build -c Debug` Mong đợi: 0 lỗi, 0 cảnh báo mới.
- [ ] **Step 4: Chạy ứng dụng ở dev** (`scripts/start.ps1` hoặc `preview_start` theo `.claude/launch.json`) để migration chạy; truy vấn `sys.tables` và `sys.indexes` trên `RedRiverEntDev` xác nhận có ba bảng và hai chỉ mục. Ghi kết quả vào biên bản.
- [ ] **Step 5: Thử khóa và giao dịch** bằng tập lệnh SQL tạm (không commit): chèn hai dòng cùng `key` → lỗi duy nhất; hai lần `ClaimAsync` liên tiếp cho cùng một dòng → lần hai null. Ghi kết quả vào biên bản.
- [ ] **Step 6: Commit** `P07-T04: bang tu van, hang doi email, migration`.

---

### Task 4: Endpoint, chống spam, worker và SMTP (P07-T02, T03, T04)

**Files:**

- Create: `src/RedRiver.Entertainment.Web/Consult/{ConsultOptions,ConsultGate,ConsultRateLimiter,ConsultIntake,ContactApiController,ContactSurfaceController,SmtpMailSender,EmailWorker,ConsultComposer}.cs`
- Modify: `src/RedRiver.Entertainment.Web/appsettings.json`, `appsettings.Development.json`
- Test: `tests/RedRiver.Entertainment.Core.Tests/ConsultRateLimiterTests.cs` (nếu `ConsultRateLimiter` đặt ở `Core`; không thì thử qua curl ở Step 5)

**Interfaces:**

- Consumes: `IConsultStore`, `ConsultForm.Check`, `ConsultMail.Compose`, `ConsultRecipients.For`, `EmailDispatcher`, `ConsultSettingsStore`.
- Produces:
  - `POST /api/contact` (form-urlencoded hoặc multipart): `201 {"ok":true}` | `400 {"ok":false,"errors":{"email":"required",…}}` | `403` | `413` | `429` | `503 {"ok":false,"code":"closed"}`.
  - `POST /umbraco/surface/ContactSurface/Submit` cho trường hợp tắt script; thành công chuyển hướng về trang Liên hệ với `TempData["ConsultSent"]`; lỗi dựng lại trang với `HttpContext.Items["ConsultResult"]`.
  - `ConsultOptions { bool AcceptSubmissions; RecipientsOptions Recipients; int WorkerSeconds = 15; int PermitLimit = 10; int WindowMinutes = 10 }`, mục `Consult`.
  - `ConsultIntake.ProcessAsync(HttpContext) : Task<IntakeResult>` theo thứ tự: công tắc → tần suất → kích thước và kiểu form → antiforgery → trường mồi → kiểm tra → lưu.

- [ ] **Step 1: Chép và đổi tên** các lớp Web từ redriverco (`ConsultIntake`, `ConsultGate`, `ConsultRateLimiter`, `ContactApiController`, `ContactSurfaceController`, `ConsultComposer`), đổi `Area` thành `Need`, `ContactPage` thành loại trang đã có trong `Web/Models`. Bỏ `MailSettingsService`, `RedRiverEmailSender`, `MailSecrets`.
- [ ] **Step 2: `SmtpMailSender : IMailSender`** dùng `Umbraco.Cms.Core.Mail.IEmailSender` có sẵn của Umbraco (đọc `Umbraco:CMS:Global:Smtp`); `Reply-To` đặt khi có. Không ghi nội dung thư vào log.
- [ ] **Step 3: `EmailWorker : BackgroundService`** chỉ chạy khi `IRuntimeState.Level == RuntimeLevel.Run`, lặp `EmailDispatcher.RunOnceAsync`, ngủ `WorkerSeconds`; lỗi một lượt chỉ ghi `ErrorCode`.
- [ ] **Step 4: Cấu hình.** `appsettings.json`: `Consult:AcceptSubmissions=false`, `Recipients.General` trống. `appsettings.Development.json`: `AcceptSubmissions=true`, SMTP trỏ máy chủ giả `localhost:2525` (không bí mật). Chạy `node scripts/appsettings.test.mjs` nếu có test cấu hình.
- [ ] **Step 5: Thử bằng curl** ở dev, bốn ca: hợp lệ (201 và có một dòng + một email `Pending`); thiếu cả email lẫn điện thoại (400 kèm hai lỗi); `trap` có giá trị (201 nhưng không có dòng mới); không mã antiforgery (403). Gửi 11 lượt liên tiếp: lượt 11 là 429. Ghi kết quả vào biên bản.
- [ ] **Step 6: Thử worker** với máy chủ SMTP giả cục bộ (tập lệnh trong thư mục scratchpad, không commit): bật thì email thành `Sent`; tắt thì `Pending` kèm `nextUtc` 1 phút sau, rồi 5, 30, rồi `Failed`; yêu cầu vẫn còn nguyên. Cho phép rút ngắn thời gian bằng sửa trực tiếp `nextUtc` trên dòng thử.
- [ ] **Step 7: Commit** `P07-T02/T03/T04: endpoint, chong spam, worker gui email`.

---

### Task 5: Trang Liên hệ (P07-T01)

**Files:**

- Create: `src/RedRiver.Entertainment.Web/Site/ContactPageView.cs`
- Modify: `src/RedRiver.Entertainment.Web/Views/contactPage.cshtml`, `Frontend/css/pages/contact.css` (nếu thiếu kiểu cho form), `Frontend/ts/main.ts`
- Create: `src/RedRiver.Entertainment.Web/Frontend/ts/contact.ts`
- Create: khóa Dictionary mới trong `uSync/v17/Dictionary/` (qua Management API hoặc Backoffice để uSync tự ghi file): `Contact.Need.hall`, `.vip`, `.full-service`, `.artist`, `.ticket-support`, `.general`, `Contact.Error.required|long|short|format|range|rate|closed|generic`, `Contact.ViewMap`, `Contact.MapLink`.
- Test: `tests/RedRiver.Entertainment.Core.Tests/ContactLinksTests.cs` (mở rộng nếu đã có)

**Interfaces:**

- Consumes: `ContactLinks.NeedCode/Build/Topic` (đã có), `ConsultNeeds.Codes`, `SiteContextFactory`.
- Produces: `ContactPageView.For(IPublishedContent page, SiteContext site, IntakeResult? previous, IFormCollection? echo, bool sent)` với `Need` (đã chọn sẵn, lấy từ `?need=` nếu nằm trong `ConsultNeeds.Codes`, ngược lại `general`), `Topic` (qua `ContactLinks.Topic`, tên hiển thị tra từ trang không gian/sự kiện theo `urlSegment` ở máy chủ, không tìm thấy thì trống), `Key` (Guid mới), danh sách địa điểm, thông tin từ `siteSettings`.
- `initContact()` trong `contact.ts`: gửi bằng `fetch("/api/contact")` kèm mã antiforgery; lỗi theo trường gắn vào ô và `aria-describedby`; khóa nút khi đang gửi; thành công thì thay form bằng thông báo `Contact.Sent` và `focus` vào đó. Không chạy script thì form gửi thẳng về trang.

- [ ] **Step 1: Viết test** `Topic_ignores_html_long_and_uppercase_values()` và `NeedCode_unknown_is_general()` nếu chưa có.
- [ ] **Step 2: Dựng view** theo `docs/phase-1/prototype/src/pages/lien-he.html`: banner, `invitation`, form, thông tin chung, danh sách địa điểm, khung bản đồ. Bỏ `review-note`, `data-vi`, `data-en`, `data-hide-state`, `data-show-state`. Chữ lấy từ Dictionary.
- [ ] **Step 3: Bản đồ.** Dùng `map.ts` có sẵn: nút `Contact.ViewMap` gắn iframe khi nhấn; thêm `<noscript>` hoặc liên kết `Contact.MapLink` mở tab mới.
- [ ] **Step 4: Viết `contact.ts`** theo mô tả trên, chép phần có thể từ redriverco `Frontend/ts/contact.ts`; đăng ký `initContact()` trong `main.ts`.
- [ ] **Step 5: `npm run check` và `dotnet test`.** Mong đợi: đạt.
- [ ] **Step 6: Thử trên trình duyệt** (`/vi/contact`, `/en/contact`): gửi hợp lệ, từng lỗi trường, giữ dữ liệu đã nhập, tắt script, `?need=hall&topic=<mã có thật>`, `?topic=<script>`, `?need=zzz`. Ghi vào biên bản.
- [ ] **Step 7: Commit** `P07-T01: trang Lien he va form tu van`.

---

### Task 6: Mục "Tư vấn" trong Backoffice (P07-T05)

**Files:**

- Create: `src/RedRiver.Entertainment.Web/Consult/{ConsultManagementController,ConsultAccessPolicy}.cs`
- Create: `src/RedRiver.Entertainment.Web/Backoffice/consult/{umbraco-package.json,api.ts,labels.ts,dashboard.element.ts,detail.element.ts,recipients.element.ts}`, `Backoffice/tsconfig.json`
- Modify: `src/RedRiver.Entertainment.Core/Security/EditorialRoles.cs` (thêm `Consult`, `ConsultSection = "RedRiver.Entertainment.Section.Consult"`, đưa vào `All`)
- Modify: `src/RedRiver.Entertainment.Web/Migrations/EntertainmentMigrationPlan.cs` (bước `rre-consult-2`), `scripts/build-assets.mjs`, `package.json` (thêm `@umbraco-cms/backoffice` và `check:ts` cho Backoffice)
- Test: `tests/RedRiver.Entertainment.Core.Tests/EditorialRolesTests.cs` (mở rộng)

**Interfaces:**

- Consumes: `IConsultAdmin`, `ConsultSettingsStore`, `ConsultFilter`.
- Produces API (nhóm `redriver/consult`, chính sách `RrConsultAccess`): `GET requests`, `GET requests/{id}`, `PUT requests/{id}/status` (kèm ghi chú), `POST requests/{id}/resend`, `GET recipients`, `PUT recipients` (từ chối địa chỉ sai kèm `Invalid`). **Không có DELETE.**
- `EditorialRoles.Consult = new("rrConsult","Tiếp nhận tư vấn","icon-message",[ConsultSection],[])`.
- Gói mở rộng `RedRiver.Entertainment.Consult`: section "Tư vấn" (điều kiện `Umb.Condition.SectionUserPermission`), hai dashboard "Yêu cầu" và "Người nhận", build ra `wwwroot/App_Plugins/RedRiverEntertainmentConsult/`.

- [ ] **Step 1: Viết test.**

```csharp
[Fact] Consult_role_has_only_consult_section_and_no_document_permissions()
[Fact] Editor_Reviewer_and_ticket_roles_do_not_have_consult_section()
[Fact] All_contains_consult_role_once()
```

- [ ] **Step 2: Chạy** `dotnet test --filter EditorialRoles`. Mong đợi: FAIL, rồi thêm vai trò, PASS.
- [ ] **Step 3: Viết controller và chính sách**, chép từ redriverco `ConsultManagementController` và `ConsultAccessPolicy`, bỏ `DELETE`, đổi namespace và tên section. Đăng ký handler dạng singleton như redriverco.
- [ ] **Step 4: Migration `rre-consult-2`** tạo nhóm `rrConsult` và thêm khu vực cho nhóm quản trị (chép `CreateConsultAccess`); chạy lại ứng dụng ở dev.
- [ ] **Step 5: Giao diện Backoffice.** Chép `api.ts`, `labels.ts`, `dashboard.element.ts`, `detail.element.ts` từ redriverco, đổi "lĩnh vực" thành "nhu cầu", thêm cột ngày dự kiến, số khách, lọc theo khoảng ngày và cảnh báo email lỗi. Viết `recipients.element.ts` mới (hộp thư chung và một ô cho mỗi nhu cầu, hiện lỗi địa chỉ sai). Không chép `mail-settings`.
- [ ] **Step 6: Build.** `npm run build:assets`, `npm run check:ts`, `npm run check`. Mong đợi: đạt, có `consult.js` ở `App_Plugins/RedRiverEntertainmentConsult`.
- [ ] **Step 7: Thử quyền ở dev** bằng Management API (`scripts/management-api.mjs`) hoặc trình duyệt với bốn tài khoản thử "MẪU" (Biên tập viên, Người duyệt, Tiếp nhận tư vấn, Quản trị): hai người đầu 403 và không thấy khu vực; hai người sau xem, lọc, đổi trạng thái, thử gửi lại, sửa người nhận. Xóa tài khoản thử sau khi xong (hỏi người dùng trước khi tạo). Ghi vào biên bản.
- [ ] **Step 8: Commit** `P07-T05: muc Tu van trong Backoffice`.

---

### Task 7: Kiểm thử tích hợp, biên bản và đóng phase (P07-T06)

**Files:**

- Create: `docs/phase-7/bien-ban-kiem-tra.md` (và ảnh nếu có)
- Modify: `NHAT-KY-TRIEN-KHAI.md`, `KE-HOACH-TRIEN-KHAI.md` (chỉ nếu bảng trạng thái nằm ở đây), `docs/superpowers/specs/2026-12-21-phase-7-lien-he-tu-van-design.md` (sửa mã nhu cầu mục 4.1)

- [ ] **Step 1: Ma trận thử** trên máy dev, mỗi ca ghi lệnh hoặc thao tác và kết quả thật: chỉ email; chỉ điện thoại; thiếu cả hai; từng lỗi trường (vi và en); gửi lặp (nhấn hai lần, tải lại sau khi gửi, cùng `key`); trường mồi; vượt 10 lượt; thân quá 64 KB; thiếu antiforgery; SMTP tắt rồi bật; hai worker cùng chạy (hai tiến trình) không gửi trùng; công tắc `AcceptSubmissions=false` trả 503; tắt script; màn hình hẹp; bàn phím.
- [ ] **Step 2: Kiểm tra log** không chứa tên, email, điện thoại, nội dung của dữ liệu thử.
- [ ] **Step 3: Chạy toàn bộ:** `dotnet test`, `npm run check`, `node --test scripts/*.test.mjs`, `node scripts/check-tracking.mjs`. Ghi số liệu thật vào biên bản; ca nào chưa chạy ghi "Chưa kiểm tra" và lý do.
- [ ] **Step 4: Dọn dữ liệu thử** (chỉ các dòng "MẪU" do mình tạo ở dev; hỏi người dùng trước khi xóa).
- [ ] **Step 5: Sửa spec mục 4.1** cho khớp mã nhu cầu thật; cập nhật nhật ký: trạng thái Phase 7 và P07-T01 đến T06 ("Hoàn thành kỹ thuật — chờ nội dung/duyệt" nếu thiếu nội dung chữ trang Liên hệ), bảng tổng hợp, nguồn redriverco đã chép (file và commit `9a80ed4`), báo cáo kết thúc phase theo mẫu (Đã làm, Đạt được, Đã kiểm tra, Còn thiếu, Xem tại, Tiếp theo), tồn đọng.
- [ ] **Step 6: Commit** `P07-T06: bien ban kiem tra va bao cao ket thuc phase`. Dừng, chờ người dùng duyệt; không bắt đầu Phase 8.

---

## Tự rà soát

- **Phủ spec:** mục 3 (Task 5), 4 (Task 1, 4, 5), 5 (Task 2, 3, 4), 6 (Task 4 cấu hình, Task 6 người nhận), 7 (Task 6), 8 (Task 1–7), 9 (Global Constraints). Email khách không gửi: không có task, đúng spec.
- **Không phủ tự động:** hai tiến trình nhận cùng email và giao dịch ghi đôi chỉ thử tay ở dev (Task 3, 7) vì chưa có project test dùng database.
- **Lệch spec đã xử lý:** mã nhu cầu theo `ContactLinks.NeedCode`; spec được sửa ở Task 7 Step 5.
- **Phụ thuộc mới:** `@umbraco-cms/backoffice` (npm, cùng phiên bản 17.x với gói Umbraco). Cài ở Task 6; kiểm tra `package-lock.json` đổi đúng một gói.
