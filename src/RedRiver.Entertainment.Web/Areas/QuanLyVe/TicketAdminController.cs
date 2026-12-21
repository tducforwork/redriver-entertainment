using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using RedRiver.Entertainment.Core.Security;
using RedRiver.Entertainment.Ticketing.Rules;
using RedRiver.Entertainment.Ticketing.Services;
using RedRiver.Entertainment.Web.Areas.QuanLyVe.Models;
using RedRiver.Entertainment.Web.Ticketing;
using Umbraco.Cms.Core.Security;

namespace RedRiver.Entertainment.Web.Areas.QuanLyVe;

/// <summary>
/// Khu quản lý đặt vé (thiết kế Phase 8 mục 7, phương án A của P08-T01). Đọc: nhóm Xem vé hoặc Quản lý vé; ghi: Quản lý vé.
/// Mọi POST kiểm antiforgery; quyền kiểm ở máy chủ cho từng hành động. Log chỉ ghi id đơn, tên tài khoản và hành động.
/// </summary>
[Area("QuanLyVe")]
[Route("quan-ly-ve")]
[Authorize(Policy = TicketPolicies.View)]
[AutoValidateAntiforgeryToken]
[RequestSizeLimit(65536)]
public sealed class TicketAdminController(
    IBookingAdmin admin,
    EventResolver events,
    IBackOfficeUserManager users,
    TicketAccessResolver access,
    IOptionsMonitor<TicketingOptions> options,
    TimeProvider clock,
    ILogger<TicketAdminController> logger) : Controller
{
    private const int _exportLimit = 5000;

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Trang chứa dữ liệu khách: không lưu đệm, không lập chỉ mục, không gửi địa chỉ trang đi nơi khác.
        Response.Headers.CacheControl = "no-store";
        Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
        Response.Headers["Referrer-Policy"] = "no-referrer";
        // Chỉ để ẩn nút; quyền thật được kiểm ở máy chủ bằng chính sách của từng hành động.
        ViewData["CanManage"] = await access.LevelAsync(User) >= TicketAccessLevel.Manage;
        await next();
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        IReadOnlyList<EventSummary> summaries = await admin.ListEventsAsync(cancellationToken);
        HashSet<Guid> configured = [.. summaries.Select(s => s.ContentKey)];
        IReadOnlyList<EventRef> unconfigured = [.. events.Bookable().Where(e => !configured.Contains(e.ContentKey))];
        return View(new IndexModel(
            [.. summaries.Select(s => new EventRow(s, events.Describe(s.ContentKey)))],
            [.. unconfigured.Select(e => new UnconfiguredRow(e.ContentKey, e.TitleVi))],
            await admin.FailedEmailCountAsync(cancellationToken),
            ConfiguredRecipients()));
    }

    [HttpPost("su-kien/tao")]
    [Authorize(Policy = TicketPolicies.Manage)]
    public async Task<IActionResult> CreateEvent(Guid key, CancellationToken cancellationToken)
    {
        // Chỉ sự kiện đang bán trên website mới tạo được cấu hình: không nhận khóa tùy ý.
        if (events.Bookable().All(e => e.ContentKey != key))
        {
            return NotFound();
        }

        int id = await admin.EnsureEventAsync(key, Now(), cancellationToken);
        logger.LogInformation("Ticket admin {Actor} created config {EventId}", await ActorAsync(), id);
        return RedirectToAction(nameof(EventConfig), new { id });
    }

    [HttpGet("su-kien/{id:int}")]
    public async Task<IActionResult> EventConfig(int id, string? ok, string? error, CancellationToken cancellationToken)
    {
        EventDetail? detail = await admin.GetEventAsync(id, cancellationToken);
        if (detail is null)
        {
            return NotFound();
        }

        return View(new EventModel(
            detail,
            events.Describe(detail.ContentKey),
            await admin.StatsAsync(id, cancellationToken),
            Message(ok, error)));
    }

    [HttpPost("su-kien/{id:int}/cau-hinh")]
    [Authorize(Policy = TicketPolicies.Manage)]
    public async Task<IActionResult> SaveConfig(int id, ConfigForm form, CancellationToken cancellationToken)
    {
        ConfigEdit edit = new(
            form.SalesEnabled, FromLocal(form.OpenFrom), FromLocal(form.CloseAt),
            form.MaxPerBooking, form.PaymentNoteVi, form.PaymentNoteEn);
        AdminResult result = await admin.SaveConfigAsync(id, edit, Now(), cancellationToken);
        logger.LogInformation("Ticket admin {Actor} saved config {EventId} {Result}", await ActorAsync(), id, result.Error ?? "ok");
        return Back(id, result, "config");
    }

    [HttpPost("su-kien/{id:int}/hang")]
    [Authorize(Policy = TicketPolicies.Manage)]
    public async Task<IActionResult> SaveTier(int id, TierForm form, CancellationToken cancellationToken)
    {
        TierEdit edit = new(
            form.TierId, form.NameVi, form.NameEn, form.DescriptionVi, form.DescriptionEn,
            form.Price, form.Capacity, form.SortOrder, form.IsActive);
        AdminResult result = await admin.SaveTierAsync(id, edit, Now(), cancellationToken);
        logger.LogInformation("Ticket admin {Actor} saved tier {EventId} {Result}", await ActorAsync(), id, result.Error ?? "ok");
        return Back(id, result, "tier");
    }

    [HttpPost("su-kien/{id:int}/hang/{tierId:int}/xoa")]
    [Authorize(Policy = TicketPolicies.Manage)]
    public async Task<IActionResult> DeleteTier(int id, int tierId, CancellationToken cancellationToken)
    {
        AdminResult result = await admin.DeleteTierAsync(id, tierId, cancellationToken);
        logger.LogInformation("Ticket admin {Actor} deleted tier {EventId} {Result}", await ActorAsync(), id, result.Error ?? "ok");
        return Back(id, result, "deleted");
    }

    [HttpGet("don")]
    public async Task<IActionResult> Orders(
        [FromQuery(Name = "event")] string? eventId, string? status, string? from, string? to, string? q, string? page,
        CancellationToken cancellationToken)
    {
        BookingFilter filter = BookingFilter.Parse(eventId, status, from, to, q, page);
        BookingPage result = await admin.ListAsync(filter, cancellationToken);
        IReadOnlyList<EventSummary> summaries = await admin.ListEventsAsync(cancellationToken);
        return View(new OrdersModel(
            filter with { Page = result.Page },
            result,
            [.. summaries.Select(s => new EventRow(s, events.Describe(s.ContentKey)))],
            Titles(result.Rows)));
    }

    [HttpGet("xuat-csv")]
    public async Task<IActionResult> Export(
        [FromQuery(Name = "event")] string? eventId, string? status, string? from, string? to, string? q,
        CancellationToken cancellationToken)
    {
        BookingFilter filter = BookingFilter.Parse(eventId, status, from, to, q, null);
        IReadOnlyList<BookingRow> rows = await admin.ListAllAsync(filter, _exportLimit, cancellationToken);
        Dictionary<Guid, string> titles = Titles(rows);
        logger.LogInformation("Ticket admin {Actor} exported {Count} rows", await ActorAsync(), rows.Count);
        string name = $"don-ve-{Now().AddHours(7).ToString("yyyyMMdd-HHmm", CultureInfo.InvariantCulture)}.csv";
        return File(BookingExport.ToCsv(rows, key => titles.GetValueOrDefault(key, key.ToString())), "text/csv; charset=utf-8", name);
    }

    [HttpGet("don/{id:int}")]
    public async Task<IActionResult> Order(int id, string? ok, string? error, CancellationToken cancellationToken)
    {
        BookingDetail? detail = await admin.GetAsync(id, cancellationToken);
        if (detail is null)
        {
            return NotFound();
        }

        return View(new OrderModel(detail, events.Describe(detail.EventContentKey), Message(ok, error)));
    }

    [HttpPost("don/{id:int}/trang-thai")]
    [Authorize(Policy = TicketPolicies.Manage)]
    public async Task<IActionResult> ChangeStatus(int id, StatusForm form, CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(form.Expected) || !Enum.IsDefined(form.To))
        {
            return BadRequest();
        }

        string actor = await ActorAsync();
        AdminResult result = await admin.ChangeStatusAsync(id, form.Expected, form.To, form.Note, actor, Now(), cancellationToken);
        logger.LogInformation("Ticket admin {Actor} booking {BookingId} to {Status} {Result}", actor, id, form.To, result.Error ?? "ok");
        return result.Ok || result.Error != AdminError.NotFound
            ? RedirectToAction(nameof(Order), Flash(id, result, "status"))
            : NotFound();
    }

    [HttpPost("don/{id:int}/gui-lai-email")]
    [Authorize(Policy = TicketPolicies.Manage)]
    public async Task<IActionResult> ResendEmail(int id, CancellationToken cancellationToken)
    {
        int count = await admin.ResendEmailAsync(id, Now(), cancellationToken);
        logger.LogInformation("Ticket admin {Actor} resent mail booking {BookingId} {Count}", await ActorAsync(), id, count);
        return RedirectToAction(nameof(Order), new { id, ok = count > 0 ? "resent" : null, error = count > 0 ? null : "nothing-to-resend" });
    }

    private IActionResult Back(int id, AdminResult result, string okCode) =>
        RedirectToAction(nameof(EventConfig), Flash(id, result, okCode));

    private static object Flash(int id, AdminResult result, string okCode) =>
        new { id, ok = result.Ok ? okCode : null, error = result.Ok ? null : result.Error };

    private static string? Message(string? ok, string? error) => error ?? ok;

    private Dictionary<Guid, string> Titles(IEnumerable<BookingRow> rows) =>
        rows.Select(r => r.EventContentKey).Distinct().ToDictionary(k => k, k => events.Describe(k)?.Title ?? k.ToString());

    private DateTime Now() => clock.GetUtcNow().UtcDateTime;

    private bool ConfiguredRecipients() => !string.IsNullOrWhiteSpace(options.CurrentValue.Recipients.Orders);

    private async Task<string> ActorAsync()
    {
        string? id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        BackOfficeIdentityUser? user = id is null ? null : await users.FindByIdAsync(id);
        return user?.UserName ?? user?.Email ?? "không rõ";
    }

    // Giờ nhập trong biểu mẫu là giờ Việt Nam (UTC+7, không đổi giờ mùa).
    private static DateTime? FromLocal(string? value) =>
        DateTime.TryParseExact(value, "yyyy-MM-dd'T'HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime local)
            ? local.AddHours(-7)
            : null;
}
