# Phase 8 — Module đặt vé bản khung: Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Khách giữ chỗ vé trên trang sự kiện, không bán vượt; đơn lưu trước, email gửi sau qua hàng đợi dùng chung;
nhân viên xử lý đơn ở `/quan-ly-ve`.

**Architecture:** Quy tắc nghiệp vụ là hàm thuần ở `Ticketing` (nhận giờ làm tham số, có unit test). `BookingService`
dùng EF Core (schema `ticketing`) và khóa hàng hạng vé trong một giao dịch; email xếp hàng vào `rrEmailOutbox` của Phase 7
trong cùng giao dịch. `Web` chỉ chứa controller, view, giao diện quản lý và phần nối với Umbraco (tra node sự kiện theo
slug, đọc nhóm quyền). `Ticketing` không tham chiếu Umbraco.

**Tech Stack:** .NET 10, EF Core (đúng phiên bản Umbraco 17.8.2 đang kéo), SQL Server LocalDB cho test, xUnit, Razor,
TypeScript (esbuild), PowerShell 7.

**Spec:** `docs/superpowers/specs/2026-12-21-phase-8-dat-ve-design.md`

## Global Constraints

- Nhánh `phase-8`, tách từ `phase-7`. Không sửa redriverco, không dùng chung database. Phần chép từ Phase 7 ghi file
  nguồn trong nhật ký.
- `Ticketing` **không** tham chiếu Umbraco (kể cả gián tiếp; `DependencyTests` đọc `packages.lock.json`). Được tham chiếu
  `Core`. `Core` không đọc đồng hồ, không tham chiếu Umbraco.
- Không thêm loại trang CMS. Thiếu trường node sự kiện thì dừng và hỏi.
- Công tắc `Ticketing:AcceptBookings` mặc định **tắt**; chỉ bật ở `appsettings.Development.json`.
- Không tin giá, tên hạng, số lượng tối đa từ trình duyệt. Mọi kiểm tra bán hàng lặp lại trong giao dịch tạo đơn.
- Không in, không ghi vào repo hay log: tên, email, điện thoại, ghi chú khách, `AccessToken`, nội dung thư, SMTP.
  Log chỉ có id đơn, mã kết quả, người thao tác.
- Ghi vào database dev ngoài dữ liệu thử "MẪU"/"SAMPLE", hoặc gửi email thật, phải được người dùng đồng ý trong chat ngay
  trước khi chạy. Thử SMTP bằng máy chủ giả cục bộ.
- Format theo mục 4.11 kế hoạch website; `dotnet test` và `npm run check` trước mỗi commit có mã.
- Sau mỗi nhóm việc: cập nhật checklist Phase 8, bảng tổng hợp, nhật ký; chạy `node scripts/check-tracking.mjs`.

## Review Focus

1. 50 yêu cầu đồng thời vào hạng 10 vé: tổng vé giữ không vượt 10 (Task 3, 7).
2. Giá, hạng, số lượng giả từ trình duyệt bị bỏ qua hoặc từ chối (Task 3, 4).
3. Gửi lặp cùng `key`: một đơn, cùng trang xác nhận (Task 3, 4).
4. Đoán mã đơn, sai token, đơn người khác: cùng một 404, không lộ gì (Task 4).
5. SMTP lỗi: đơn vẫn lưu, quản lý thấy lỗi, gửi lại được (Task 5, 6).
6. Xem đơn vé không đổi được gì kể cả POST trực tiếp; Biên tập viên không vào được (Task 1, 6).
7. CSV không chèn được công thức (Task 6).
8. `Ticketing` không kéo Umbraco (Task 2).

---

## Cấu trúc file

| File                                                                                                       | Việc                                       |
| ---------------------------------------------------------------------------------------------------------- | ------------------------------------------ |
| `Ticketing/Model/*` (Entities, TicketingDbContext, Migrations)                                             | Dữ liệu, migration (T02)                   |
| `Ticketing/Rules/{SalesState,BookingStatusRules,BookingCode,BookingForm,BookingTotals,CsvSafe}.cs`         | Hàm thuần (T03)                            |
| `Ticketing/Services/{BookingService,TicketCatalog,BookingAdmin,BookingExport}.cs`                          | Dịch vụ dùng database (T03, T06)           |
| `Ticketing/Mail/{BookingMail,IBookingMailer}.cs`                                                           | Soạn thư (T05)                             |
| `Web/Ticketing/*` (Options, Composer, Migrator, BookingController, ConfirmationController, EventResolver)  | Nối Umbraco và HTTP (T02, T04)             |
| `Web/Areas/QuanLyVe/*` hoặc `Web/Backoffice/ticketing/*`                                                   | Khu quản lý, phương án A hoặc B (T01, T06) |
| `Web/Views/eventPage.cshtml`, `Partials/Components/TicketPanel.cshtml`, `Views/bookingConfirmation.cshtml` | Giao diện khách (T04)                      |
| `Frontend/ts/booking.ts`, `Frontend/css/pages/booking.css`                                                 | Script tổng tiền, CSS                      |
| `src/.../uSync/v17/Dictionary/*`                                                                           | Nhãn `Ticket.*`, `Booking.*` (T04, T05)    |
| `tests/RedRiver.Entertainment.Ticketing.Tests/*`                                                           | Unit và tích hợp                           |
| `docs/phase-8/{thu-xac-thuc,bien-ban-kiem-tra}.md`, `docs/van-hanh/quy-trinh-schema.md`                    | Biên bản, quy trình schema                 |

---

### Task 1: Thử xác thực khu quản lý (P08-T01)

**Files:**

- Create (thử, giữ nếu chọn A): `src/RedRiver.Entertainment.Web/Areas/QuanLyVe/Controllers/ProbeController.cs`
- Create: `docs/phase-8/thu-xac-thuc.md`

**Interfaces (Produces):** quyết định A hoặc B ghi trong `thu-xac-thuc.md` và nhật ký; nếu A, một chính sách ủy quyền
`TicketPolicies.Manage` và `TicketPolicies.View` (đọc nhóm `rrTicketManager`, `rrTicketViewer`, quản trị của người dùng
Backoffice hiện tại).

- [ ] **Step 1: Viết phép thử trước, ghi tiêu chí ra file** (5 tiêu chí ở spec mục 8) kèm cách kiểm từng tiêu chí.
- [ ] **Step 2: Dựng `ProbeController`** ở `/quan-ly-ve/thu` trả tên người dùng và nhóm hiện tại (không ghi vào log). Thử lấy
      người dùng từ `IBackOfficeSecurityAccessor`; nếu `CurrentUser` null khi đã đăng nhập Backoffice, thử đăng ký xác thực
      với scheme Backoffice (cookie/OpenIddict của Umbraco 17) cho đường dẫn này. Dùng `https://localhost:44397`.
- [ ] **Step 3: Chạy 5 tiêu chí** bằng tài khoản thử (tạo nhóm vé cho tài khoản MẪU, xóa sau): chưa đăng nhập, đúng nhóm,
      Biên tập viên, đăng xuất, hết phiên. Ghi kết quả từng tiêu chí.
- [ ] **Step 4: Quyết định.** Cả 5 đạt mà không sửa lõi: chọn **A**, cài `TicketPolicies`, xóa `ProbeController`. Không đạt
      tiêu chí nào: chọn **B**, xóa mã thử, ghi lý do. Ghi quyết định vào `thu-xac-thuc.md` và nhật ký.
- [ ] **Step 5: Format, `node scripts/check-tracking.mjs`, commit** `P08-T01: thu xac thuc khu quan ly, chon phuong an <A|B>`.

---

### Task 2: Mô hình dữ liệu và migration (P08-T02)

**Files:**

- Modify: `Directory.Packages.props`, `src/RedRiver.Entertainment.Ticketing/*.csproj`, `packages.lock.json` (Ticketing, Web, tests)
- Create: `src/RedRiver.Entertainment.Ticketing/Model/{TicketEvent,TicketTier,Booking,BookingItem,BookingEvent,EmailOutboxRow,TicketingDbContext}.cs`
- Create: `src/RedRiver.Entertainment.Ticketing/Migrations/*` (do `dotnet ef` sinh)
- Create: `src/RedRiver.Entertainment.Web/Ticketing/{TicketingOptions,TicketingComposer,TicketingMigrator}.cs`
- Modify: `docs/van-hanh/quy-trinh-schema.md`, `.config/dotnet-tools.json` (công cụ `dotnet-ef` cục bộ)
- Test: `tests/RedRiver.Entertainment.Ticketing.Tests/{DependencyTests,ModelTests}.cs`

**Interfaces (Produces):**

- `BookingStatus { New, Contacted, Paid, Cancelled }` (lưu chuỗi).
- Thực thể theo spec mục 3; `TicketingDbContext(DbContextOptions)`; schema `ticketing`; `rrEmailOutbox` ánh xạ bằng
  `ToTable("rrEmailOutbox", t => t.ExcludeFromMigrations())`, khóa Id, cột trùng `EmailOutboxRow` Phase 7 (đối chiếu
  `Web/Consult/ConsultRows.cs`).
- `TicketingOptions`: `AcceptBookings` (false), `PermitLimit` (10), `WindowMinutes` (10), `MaxBodyBytes` (65536),
  `Recipients:Orders` (chuỗi, trống), `StaffBaseUrl`.
- `TicketingMigrator`: chạy `MigrateAsync()` khi Umbraco ở `RuntimeLevel.Run`, sau migration plan Umbraco; lỗi ghi log mã
  lỗi, không làm dừng website.

- [ ] **Step 1: Xác định phiên bản EF Core** bằng `dotnet list src/RedRiver.Entertainment.Web package --include-transitive`
      (tìm `Microsoft.EntityFrameworkCore.SqlServer`/`Relational`). Thêm đúng phiên bản đó vào `Directory.Packages.props`;
      nếu Umbraco chưa kéo `SqlServer` thì thêm gói với cùng phiên bản `Relational`. Ghi phiên bản vào nhật ký.
- [ ] **Step 2: Viết test.**

```csharp
// DependencyTests (có sẵn) — vẫn qua sau khi thêm EF Core
[Fact] Ticketing_lock_file_has_no_umbraco()
// ModelTests: dựng DbContext với SQLite/InMemory KHÔNG dùng; chỉ kiểm cấu hình model
[Fact] Model_uses_schema_ticketing_and_excludes_email_outbox_from_migrations()
[Fact] Booking_code_and_submission_key_have_unique_indexes()
[Fact] Money_is_whole_vnd_non_negative_check_constraint_exists()
```

- [ ] **Step 3: Chạy test.** Mong đợi: FAIL (chưa có model).
- [ ] **Step 4: Cài đặt thực thể và DbContext** theo spec mục 3: `Code`, `SubmissionKey`, `AccessToken` (nvarchar 32),
      `Culture` (2), chỉ mục theo `TicketEventId,Status,CreatedUtc`, `rowversion` cho `TicketTier`, ràng buộc CHECK (giá ≥ 0,
      `Capacity` ≥ 0, `Quantity` > 0). Giờ lưu UTC.
- [ ] **Step 5: Sinh migration** `dotnet ef migrations add InitialTicketing -p src/RedRiver.Entertainment.Ticketing -s src/RedRiver.Entertainment.Web`.
      Xem file sinh ra: không được có lệnh tạo hay sửa `rrEmailOutbox`.
- [ ] **Step 6: `TicketingComposer`** đăng ký `TicketingDbContext` với `umbracoDbDSN`, `TicketingOptions`, `TicketingMigrator`.
      Xác nhận trên LocalDB dev: khởi động website, bảng `ticketing.*` xuất hiện, `rrEmailOutbox` nguyên vẹn.
- [ ] **Step 7: Script deploy.** Thêm lệnh sinh SQL idempotent vào `docs/van-hanh/quy-trinh-schema.md`; chạy thử script
      trên database tạm, ghi kết quả.
- [ ] **Step 8: Chạy lại test**, `dotnet build`, format, cập nhật nhật ký, commit `P08-T02: mo hinh du lieu va migration EF Core`.

---

### Task 3: Quy tắc và dịch vụ giữ chỗ (P08-T03)

**Files:**

- Create: `Ticketing/Rules/{SalesState,BookingStatusRules,BookingCode,BookingForm,BookingTotals}.cs`
- Create: `Ticketing/Services/{IBookingService,BookingService,IBookingMailer,TicketCatalog}.cs`
- Test: `tests/.../Ticketing.Tests/{SalesStateTests,BookingStatusRulesTests,BookingCodeTests,BookingFormTests,BookingTotalsTests}.cs`
- Test (tích hợp): `tests/.../Ticketing.Tests/{SqlFixture,BookingServiceTests,ConcurrencyTests}.cs`

**Interfaces (Produces):**

- `SalesState { NotConfigured, Soon, Open, SoldOut, Closed, Ended }`;
  `SalesRules.Evaluate(SalesConfig config, IReadOnlyList<TierStock> tiers, DateTimeOffset eventStart, DateTimeOffset? eventEnd, DateTimeOffset now) : SalesState`.
- `BookingStatusRules.CanMove(BookingStatus from, BookingStatus to, string? note) : bool` (spec mục 3: `Paid→Cancelled` cần ghi chú).
- `BookingCode.Generate(Func<int,int> randomIndex)`: `RRE-` + 6 ký tự từ `23456789ABCDEFGHJKLMNPQRSTUVWXYZ`.
- `BookingInput(Guid Key, string Culture, string Name, string Phone, string Email, string? Note, bool Consent, IReadOnlyList<(int TierId,int Quantity)> Lines, string? Trap)`;
  `BookingForm.Check(BookingInput, int maxPerBooking) : BookingCheck(Errors, IsTrapped)` — mã lỗi `required|long|short|format|range`.
- `BookingTotals.Sum(lines with unit price) : long`.
- `IBookingService.CreateAsync(EventRef evt, BookingInput input, DateTimeOffset now, CancellationToken) : Task<BookingResult>`;
  `EventRef(Guid ContentKey, DateTimeOffset Start, DateTimeOffset? End, string TitleVi, string TitleEn)`.
  `BookingResult`: `Created(Code, Token)`, `Duplicate(Code, Token)`, `Rejected(Reason, TierId?)` với `Reason ∈ {closed, not-open, sold-out, too-many, invalid}`.
- `IBookingMailer.Compose(BookingSnapshot) : IReadOnlyList<OutboxMessage>`; mặc định `NullBookingMailer` (Task 5 thay).
- `ITicketCatalog.GetAsync(Guid contentKey, DateTimeOffset now, ...) : TicketCatalogView` (cấu hình, hạng, còn/hết, trạng thái bán).

- [ ] **Step 1: Viết unit test thuần.**

```csharp
// SalesStateTests (now cố định)
[Fact] Not_configured_when_no_config_or_disabled_or_no_active_tier()
[Fact] Soon_before_open_Open_in_window_Closed_after_close()
[Fact] Closed_when_event_started_even_if_close_at_is_later()
[Fact] SoldOut_only_when_all_active_tiers_zero_remaining()
[Fact] Ended_after_event_end_or_start_when_no_end()
// BookingStatusRulesTests
[Theory] Allowed_moves(New→Contacted, New→Paid, Contacted→Paid, New→Cancelled, Contacted→Cancelled)
[Fact] Paid_to_cancelled_requires_note()
[Fact] Cancelled_is_terminal()
// BookingCodeTests: 1000 mã, mọi ký tự thuộc bảng, độ dài 10, không có 0 O 1 I
// BookingFormTests: thiếu tên/điện thoại/email; email sai; điện thoại 8–15 chữ số; ghi chú >1000 long;
//   xuống dòng trong tên/email bị format; tổng > maxPerBooking → range; số lượng ≤0 → range; không chọn vé → required;
//   thiếu đồng ý → required; trap có giá trị → IsTrapped
// BookingTotalsTests: tổng nhiều dòng; tràn int không xảy ra (dùng long)
```

- [ ] **Step 2: Chạy `dotnet test tests/RedRiver.Entertainment.Ticketing.Tests`.** Mong đợi: lỗi biên dịch/FAIL.
- [ ] **Step 3: Cài đặt hàm thuần**, chạy lại. Mong đợi: PASS.
- [ ] **Step 4: Viết test tích hợp** (`SqlFixture` tạo database tạm trên `(localdb)\MSSQLLocalDB`, chạy migration, xóa sau;
      không có LocalDB thì bỏ qua kèm lý do).

```csharp
[Fact] Creates_booking_items_history_and_two_outbox_rows_in_one_transaction()
[Fact] Duplicate_key_returns_same_code_and_token_and_no_second_row()
[Fact] Price_and_tier_name_come_from_database_not_input()
[Fact] Tier_of_other_event_or_inactive_tier_is_invalid()
[Fact] Rejects_whole_booking_when_one_tier_lacks_stock_and_holds_nothing()
[Fact] Rejects_outside_sales_window_after_event_start_and_unpublished_signal()
[Fact] Cancelled_booking_returns_stock()
[Fact] Code_collision_retries()
[Fact] Fifty_parallel_requests_never_exceed_capacity()  // hạng 10 vé, mỗi yêu cầu 1–3 vé, tổng giữ ≤ 10, lỗi chỉ là sold-out
[Fact] Parallel_requests_over_two_tiers_in_opposite_order_do_not_deadlock()
```

- [ ] **Step 5: Cài đặt `BookingService`.** Một giao dịch; `FromSqlRaw("SELECT * FROM ticketing.TicketTiers WITH (UPDLOCK, ROWLOCK) WHERE Id IN (...) ORDER BY Id")`
      trước khi đếm vé giữ (`SUM(Quantity)` của đơn khác `Cancelled`); kiểm tra thời gian và tồn trong giao dịch; sinh mã, token
      (`RandomNumberGenerator`, 16 byte, base64url); ghi dữ liệu; gọi `IBookingMailer`; ghi `rrEmailOutbox`; `SaveChanges`; commit.
      Bắt lỗi trùng chỉ mục `SubmissionKey` và `Code` (mã lỗi SQL 2601/2627) để trả `Duplicate` hoặc thử lại mã.
- [ ] **Step 6: Chạy toàn bộ test Ticketing.** Mong đợi: PASS (hoặc bỏ qua có lý do nếu không có LocalDB — nếu vậy dừng và hỏi).
- [ ] **Step 7: `ITicketCatalog`** cài trên cùng DbContext; test: đếm còn vé đúng sau khi đặt và hủy.
- [ ] **Step 8: Format, cập nhật nhật ký, commit** `P08-T03: dich vu giu cho chong ban vuot`.

---

### Task 4: Form đặt vé và trang xác nhận (P08-T04)

**Files:**

- Create: `Web/Ticketing/{EventResolver,BookingController,BookingConfirmationController,BookingRateLimiter}.cs`
- Create: `Web/Views/bookingConfirmation.cshtml` (hoặc view trong thư mục controller, theo mẫu `contactPage`), `Web/Site/TicketPanelModels.cs`
- Modify: `Web/Views/Partials/Components/TicketPanel.cshtml`, `Web/Site/EventPageView.cs`, `Core/Events/EventRules.cs` (chỉ thêm, không đổi hành vi cũ), `Web/Views/eventPage.cshtml`
- Create: `Frontend/ts/booking.ts`, `Frontend/css/pages/booking.css`; modify `scripts/build-assets.mjs`
- Create: nhãn uSync Dictionary `Ticket.*` và `Booking.*` (VI/EN)
- Test: `tests/RedRiver.Entertainment.Core.Tests/EventRulesTests.cs` (mở rộng), `scripts/frontend-logic.test.mjs` (tổng tiền)

**Interfaces (Produces):**

- `EventResolver.ResolveAsync(string culture, string slug) : EventRef?` — null nếu node không có, chưa xuất bản, sai ngôn
  ngữ hoặc chế độ vé khác "Đặt chỗ trên website".
- `POST /{culture:regex(^(vi|en)$)}/events/{slug}/booking` (JSON hoặc form); `GET /{culture}/booking/{code}?t=token`.
- `TicketPanelView` mở rộng thêm `Sales: TicketCatalogView?` (null = giữ Phase 5); `TicketBlock.Booking` thêm vào enum.
- Công tắc `Ticketing:AcceptBookings`; giới hạn tần suất riêng.

- [ ] **Step 1: Viết test** mở rộng `EventRulesTests`: chế độ Website không có cấu hình bán → vẫn `Contact` (hành vi Phase 5
      giữ nguyên); `TicketBlock.Booking` chỉ khi có `SalesState ∈ {Soon, Open, SoldOut, Closed}`; sự kiện đã diễn ra → `Ended`.
      Test `frontend-logic` cho tổng tạm tính (nhiều hạng, số lượng 0, giá 0).
- [ ] **Step 2: Chạy test.** Mong đợi: FAIL.
- [ ] **Step 3: Cài `EventResolver`** (Web, dùng cache nội dung đã xuất bản), `BookingController`: thứ tự công tắc → giới
      hạn tần suất → kích thước 64 KB → antiforgery → kiểm tra (`BookingForm`) → bẫy (trả thành công, không lưu) →
      `BookingService.CreateAsync` → trả JSON/`303`. Ánh xạ lỗi: `invalid` 400 theo trường, `sold-out` 409, `closed|not-open` 410,
      `too-many` 400. Log chỉ id đơn và mã kết quả.
- [ ] **Step 4: Trang xác nhận.** Sai mã hoặc sai token (so sánh thời gian hằng) → cùng 404; thêm `noindex`, `no-store`,
      `Referrer-Policy: no-referrer`. Hiển thị theo `Culture` của đơn; hướng dẫn thanh toán trống thì dùng nhãn "Nhân viên sẽ liên hệ".
- [ ] **Step 5: Khối vé.** `TicketPanel` hiển thị 4 trạng thái theo spec mục 4; bảng hạng và giá, "Còn vé/Hết vé"; form khi
      `Open`. Dùng lại lớp `ticket-badge--open|soon|soldout` của bộ mẫu Phase 1; khi tắt script form vẫn gửi được.
- [ ] **Step 6: `booking.ts`**: tổng tạm tính, khóa nút khi đang gửi (chống nhấn hai lần), hiện lỗi từng trường giữ giá trị,
      chuyển tới trang xác nhận. Không phụ thuộc script để đặt vé được.
- [ ] **Step 7: Chạy test, `npm run check`, `dotnet test`.** Mong đợi: PASS.
- [ ] **Step 8: Thử trên trình duyệt** (máy phát triển, dữ liệu MẪU; cần người dùng đồng ý trước khi thêm cấu hình bán và
      hạng MẪU vào database dev): bốn trạng thái VI/EN, đặt thành công, tắt script, 404 khi sai token, màn hình hẹp, bàn phím.
      Chụp ảnh vào `docs/phase-8/`.
- [ ] **Step 9: Format, nhật ký, commit** `P08-T04: form dat ve va trang xac nhan`.

---

### Task 5: Email xác nhận và thông báo (P08-T05)

**Files:**

- Create: `Ticketing/Mail/{BookingMail,BookingMailer}.cs`
- Modify: `Web/Ticketing/TicketingComposer.cs` (đăng ký `IBookingMailer`, người nhận)
- Create: nhãn email trong `Ticketing` (chuỗi hai ngôn ngữ, không qua Dictionary vì chạy ngoài ngữ cảnh Umbraco)
- Test: `tests/.../Ticketing.Tests/BookingMailTests.cs`

**Interfaces (Produces):**

- `BookingMail.ForCustomer(BookingSnapshot) : OutboxMessage` (theo `Culture` của đơn) và
  `BookingMail.ForStaff(BookingSnapshot, IReadOnlyList<string> recipients, string manageUrl) : OutboxMessage?` (null khi không có người nhận).
- `BookingSnapshot`: mã, token, sự kiện (tên VI/EN, giờ), dòng đơn (tên hạng, số lượng, đơn giá), tổng, tên, email, điện
  thoại, ghi chú, ngôn ngữ, hướng dẫn thanh toán.
- `Kind`: `booking-customer`, `booking-staff`; `Reference` = Id đơn.

- [ ] **Step 1: Viết test.**

```csharp
[Fact] Customer_mail_vi_and_en_have_code_lines_total_and_confirmation_link_with_token()
[Fact] Staff_mail_is_vietnamese_with_reply_to_valid_customer_email_only()
[Fact] Staff_mail_null_when_no_recipients()
[Fact] Html_encodes_every_customer_field_including_note()
[Fact] Line_breaks_in_name_or_email_cannot_reach_subject_or_headers()
[Fact] Subject_is_single_line_and_capped()
[Fact] Empty_payment_note_uses_staff_will_contact_text()
[Fact] Mail_body_never_contains_access_token_in_staff_mail()
```

- [ ] **Step 2: Chạy test.** Mong đợi: FAIL.
- [ ] **Step 3: Cài đặt** soạn thư (chữ thuần và HTML), thay `NullBookingMailer` bằng `BookingMailer` đọc
      `Ticketing:Recipients:Orders` (tách bằng `;`, loại địa chỉ sai, bỏ trùng không phân biệt hoa thường) và `StaffBaseUrl`.
- [ ] **Step 4: Chạy lại test + test tích hợp T03** (hai thư nằm trong cùng giao dịch với đơn). Mong đợi: PASS.
- [ ] **Step 5: Thử bằng máy chủ SMTP giả cục bộ** (cổng 2525): thư đến, tiêu đề đúng ngôn ngữ; tắt máy chủ giả → đơn vẫn lưu,
      thư thử lại theo lịch Phase 7. Không dùng SMTP thật.
- [ ] **Step 6: Format, nhật ký, commit** `P08-T05: email xac nhan va thong bao don ve`.

---

### Task 6: Khu quản lý `/quan-ly-ve` (P08-T06)

Thực hiện theo quyết định ở Task 1. **Chức năng giống nhau ở cả hai phương án** (spec mục 7); chỉ lớp giao diện khác.

**Files (chung):**

- Create: `Ticketing/Services/{BookingAdmin,BookingExport,CsvSafe}.cs`, `Ticketing/Rules/BookingFilter.cs`
- Test: `tests/.../Ticketing.Tests/{BookingFilterTests,CsvSafeTests,BookingAdminTests,BookingExportTests}.cs`

**Files (phương án A):**

- Create: `Web/Areas/QuanLyVe/{Controllers,Views,Models}/*`, `Frontend/css/pages/quan-ly-ve.css`
- Modify: `Web/Program.cs` hoặc composer (đăng ký Area, chính sách), `robots.txt` (Disallow `/quan-ly-ve`), sitemap (loại)

**Files (phương án B):**

- Create: `Web/Backoffice/ticketing/*` (web component), API Management sau chính sách quyền, `umbraco-package.json` khu vực "Đặt vé"
- Modify: `Core/Security/EditorialRoles.cs` (hai nhóm vé có khu vực), migration nhóm quyền, `EditorialRolesTests`

**Interfaces (Produces):**

- `BookingFilter(int? EventId, BookingStatus? Status, DateOnly? From, DateOnly? To, string? Search, int Page)` với `Parse`; 20 dòng/trang.
- `IBookingAdmin`: `ListEventsAsync`, `GetConfigAsync/SaveConfigAsync`, `SaveTierAsync` (quy tắc spec mục 7), `ListAsync(filter)`, `GetAsync(id)`,
  `ChangeStatusAsync(id, to, note, actor)` (ghi `BookingEvents` cùng giao dịch), `ResendEmailAsync(id)`, `StatsAsync(eventId)`.
- `BookingExport.ToCsv(IEnumerable<BookingRow>) : byte[]` — UTF-8 BOM; `CsvSafe.Cell(string)`: ô bắt đầu bằng `= + - @` hoặc tab thêm `'`, nhân đôi dấu `"`.

- [ ] **Step 1: Viết test thuần và dịch vụ.**

```csharp
[Fact] Parse_drops_unknown_status_and_clamps_page()
[Theory] CsvSafe("=1+1","+x","-x","@x","\tx") each prefixed with apostrophe; quotes doubled; line breaks quoted
[Fact] Cannot_reduce_capacity_below_held_quantity()
[Fact] Cannot_delete_tier_with_bookings_only_deactivate()
[Fact] Price_change_does_not_change_existing_booking_items()
[Fact] ChangeStatus_writes_history_in_same_transaction()
[Fact] Invalid_transition_is_rejected_and_state_unchanged()
[Fact] Stats_sum_orders_tickets_and_revenue_by_status()
[Fact] Export_respects_filter()
```

- [ ] **Step 2: Chạy test.** Mong đợi: FAIL.
- [ ] **Step 3: Cài đặt dịch vụ quản lý và xuất CSV**, chạy test. Mong đợi: PASS.
- [ ] **Step 4: Giao diện** (A: controller + Razor, chống giả mạo trên mọi POST, `[Authorize(Policy = TicketPolicies.Manage)]`
      cho hành động ghi, `View` cho hành động đọc; B: API Management + web component theo mẫu `Backoffice/consult`).
      Màn hình theo bảng spec mục 7. Cảnh báo khi chưa có người nhận đơn và khi có đơn có email `Failed`.
- [ ] **Step 5: Kiểm quyền** bằng tài khoản MẪU của từng nhóm (cần người dùng đồng ý trước khi tạo): Quản lý đủ quyền; Xem chỉ
      đọc và xuất — gọi thẳng POST đổi trạng thái/giá/số lượng bị 403; Biên tập viên, Người duyệt, Tiếp nhận tư vấn bị từ chối;
      chưa đăng nhập bị chuyển tới đăng nhập. Ghi vào biên bản. Xóa tài khoản MẪU sau khi người dùng đồng ý.
- [ ] **Step 6: Thử trên trình duyệt**: tạo hạng, đặt vé từ trang công khai, xử lý đơn qua các trạng thái, hủy, xuất CSV mở
      bằng Excel, lọc, tìm, phân trang, màn hình hẹp. Chụp ảnh.
- [ ] **Step 7: Format, nhật ký, commit** `P08-T06: khu quan ly ve`.

---

### Task 7: Kiểm thử tích hợp và báo cáo phase (P08-T07)

**Files:**

- Create: `docs/phase-8/bien-ban-kiem-tra.md`, ảnh trong `docs/phase-8/`
- Modify: `NHAT-KY-TRIEN-KHAI.md`, `KE-HOACH-TRIEN-KHAI.md` (chỉ nếu đổi phạm vi), `scripts/verify-development.ps1` (thêm kiểm tra khối vé đặt chỗ nếu hợp)

- [ ] **Step 1: Rà bảng kiểm thử spec mục 9**, bổ sung test còn thiếu cho: hết vé, đặt đồng thời, ngoài giờ bán, sự kiện chưa
      xuất bản, giá sửa từ trình duyệt, gửi lặp, lỗi SMTP, phân quyền, đơn không lộ qua URL đoán được. Mỗi mục có test tự động
      hoặc bước thử trình duyệt có ảnh.
- [ ] **Step 2: Chạy toàn bộ:** `dotnet test`, `npm run check`, `node scripts/check-tracking.mjs`, `./scripts/verify-development.ps1`
      (nếu cần dữ liệu thử, xin đồng ý trước). Ghi kết quả thật, kể cả test bị bỏ qua và lý do.
- [ ] **Step 3: Thử vòng cuối trên trình duyệt** hai ngôn ngữ, ghi bảng kết quả và ảnh; lỗi tìm ra thì sửa và thêm test.
- [ ] **Step 4: Rà code** (`code-review` mức vừa) với trọng tâm danh sách Review Focus; sửa lỗi nghiêm trọng.
- [ ] **Step 5: Dọn dữ liệu thử** ở dev (đơn, cấu hình bán, tài khoản MẪU) **sau khi người dùng đồng ý trong chat**.
- [ ] **Step 6: Báo cáo kết thúc Phase 8** theo mẫu nhật ký mục 5 và tóm tắt trong chat: Đã làm, Đạt được, Đã kiểm tra, Còn
      thiếu, Xem tại, Tiếp theo. Cập nhật checklist P08, bảng tổng hợp và bộ đếm; `node scripts/check-tracking.mjs` phải ĐẠT.
      Task chờ nội dung (hạng vé thật, người nhận, hướng dẫn thanh toán) ghi "Hoàn thành kỹ thuật — chờ nội dung/duyệt".
- [ ] **Step 7: Commit** `P08-T07: kiem thu tich hop va bao cao ket thuc phase 8`. **Dừng, chờ người dùng duyệt**; không
      tự bắt đầu Phase 9.

---

## Phụ thuộc giữa các task

Task 1 → Task 6 (quyết định A/B). Task 2 → Task 3 → Task 4. Task 3 → Task 5 (giao diện `IBookingMailer`). Task 4, 5 → Task 6
(có đơn thật để quản lý). Task 7 sau cùng.

## Còn mở cho Phase 9 và 11

Hạng vé, giá, người nhận, hướng dẫn thanh toán, chính sách hủy/đổi thật (DL-06, DL-19, DL-20); SMTP và địa chỉ IP thật sau
proxy (Phase 11); bộ demo đặt vé ở dev (Phase 9).
