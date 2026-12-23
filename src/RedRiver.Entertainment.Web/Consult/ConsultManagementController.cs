using System.Globalization;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RedRiver.Entertainment.Core.Consult;
using RedRiver.Entertainment.Core.Mail;
using Umbraco.Cms.Api.Management.Controllers;
using Umbraco.Cms.Api.Management.Routing;
using Umbraco.Cms.Core.Models.Membership;
using Umbraco.Cms.Core.Security;

namespace RedRiver.Entertainment.Web.Consult;

public sealed record ConsultRowView(
    Guid Id,
    DateTime ReceivedUtc,
    string Name,
    string? Organisation,
    string? Email,
    string? Phone,
    string Need,
    string NeedLabel,
    string? PreferredDate,
    int? Guests,
    string Status,
    string? Mail);

public sealed record ConsultListView(
    IReadOnlyList<ConsultRowView> Items, int Total, int Page, int PageSize, string? Warning);

public sealed record ConsultDetailView(
    Guid Id,
    DateTime ReceivedUtc,
    string Name,
    string? Organisation,
    string? Email,
    string? Phone,
    string Need,
    string NeedLabel,
    string? Topic,
    string? PreferredDate,
    int? Guests,
    string Message,
    string Culture,
    string? Source,
    string Status,
    string? Note,
    DateTime? UpdatedUtc,
    string? UpdatedBy,
    string? Mail,
    int MailAttempts,
    string? MailError,
    DateTime? MailSentUtc);

public sealed record ConsultStatusChange(string? Status, string? Note);

public sealed record RecipientsView(string? General, IReadOnlyDictionary<string, string?> Needs, bool MailConfigured);

public sealed record RecipientsChange(string? General, Dictionary<string, string?>? Needs);

public sealed record RecipientsRejected(IReadOnlyList<string> Invalid) : InputRejected;

/// <summary>
/// API của mục "Tư vấn", nằm dưới Management API nên dùng token đăng nhập Backoffice. Không có thao tác xóa.
/// Thay đổi được ghi log bằng id người dùng và id yêu cầu, không ghi dữ liệu khách.
/// </summary>
// Chép có chọn lọc từ redriverco (RedRiver.Web/Consult/ConsultManagementController.cs, commit 9a80ed4), bỏ DELETE.
[ApiVersion("1.0")]
[VersionedApiBackOfficeRoute("redriver/consult")]
[ApiExplorerSettings(GroupName = "Red River Consult")]
[Authorize(Policy = ConsultPolicies.Access)]
public sealed partial class ConsultManagementController(
    IConsultAdmin admin,
    IMailSender sender,
    ConsultSettingsStore settings,
    ConsultRecipientsProvider recipients,
    IBackOfficeSecurityAccessor security,
    ILogger<ConsultManagementController> logger) : ManagementApiControllerBase
{
    [HttpGet("requests")]
    public async Task<ActionResult<ConsultListView>> List(
        string? from,
        string? to,
        string? need,
        string? status,
        bool emailFailed,
        string? search,
        int page,
        CancellationToken cancellationToken)
    {
        ConsultFilter filter = ConsultFilter.Parse(from, to, need, status, emailFailed, search, page);
        ConsultPage list = await admin.ListAsync(filter, cancellationToken);
        RecipientSettings current = await recipients.GetAsync(cancellationToken);
        string? warning = ConsultWarning.For(
            sender.IsConfigured, ConsultRecipients.For(current, "general").Count > 0, list.EmailFailed > 0);
        return new ConsultListView(
            [.. list.Items.Select(Row)], list.Total, list.Page, list.PageSize, warning);
    }

    [HttpGet("requests/{id:guid}")]
    public async Task<ActionResult<ConsultDetailView>> Detail(Guid id, CancellationToken cancellationToken)
    {
        ConsultDetail? detail = await admin.GetAsync(id, cancellationToken);
        return detail is null ? NotFound() : View(detail);
    }

    [HttpPut("requests/{id:guid}/status")]
    public async Task<IActionResult> SetStatus(Guid id, ConsultStatusChange change, CancellationToken cancellationToken)
    {
        if (ConsultFilter.ParseStatus(change.Status) is not ConsultStatus status)
        {
            return BadRequest();
        }

        string? note = change.Note?.Trim();
        if (note is { Length: > 1000 })
        {
            return BadRequest();
        }

        bool done = await admin.SetStatusAsync(
            id, status, note, CurrentUser?.Name ?? string.Empty, DateTime.UtcNow, cancellationToken);
        return Respond(done, "status", id);
    }

    [HttpPost("requests/{id:guid}/resend")]
    public async Task<IActionResult> Resend(Guid id, CancellationToken cancellationToken) =>
        Respond(await admin.ResendAsync(id, DateTime.UtcNow, cancellationToken), "resend", id);

    [HttpGet("recipients")]
    public async Task<ActionResult<RecipientsView>> Recipients(CancellationToken cancellationToken)
    {
        RecipientSettings current = await recipients.GetAsync(cancellationToken);
        return new RecipientsView(current.General, current.Needs, sender.IsConfigured);
    }

    [HttpPut("recipients")]
    public async Task<IActionResult> SaveRecipients(RecipientsChange change, CancellationToken cancellationToken)
    {
        Dictionary<string, string?> needs = change.Needs ?? [];
        // Từ chối cả lượt lưu nếu có địa chỉ sai: không lưu nửa chừng và không âm thầm bỏ địa chỉ.
        string[] invalid =
        [
            .. ConsultRecipients.Invalid(change.General),
            .. needs.Where(pair => ConsultNeeds.IsValid(pair.Key)).SelectMany(pair => ConsultRecipients.Invalid(pair.Value)),
        ];
        if (invalid.Length > 0 || (change.General?.Length ?? 0) > 1000 || needs.Values.Any(value => (value?.Length ?? 0) > 1000))
        {
            return BadRequest(new RecipientsRejected([.. invalid.Distinct()]));
        }

        await settings.SaveAsync(
            new RecipientSettings(change.General, needs), CurrentUser?.Name ?? string.Empty, DateTime.UtcNow, cancellationToken);
        return Respond(true, "recipients", Guid.Empty);
    }

    private new IUser? CurrentUser => security.BackOfficeSecurity?.CurrentUser;

    private IActionResult Respond(bool done, string action, Guid id)
    {
        LogChange(action, id, CurrentUser?.Key, done);
        return done ? Ok() : NotFound();
    }

    private static ConsultRowView Row(ConsultListItem item) =>
        new(
            item.Id,
            item.ReceivedUtc,
            item.Name,
            item.Organisation,
            item.Email,
            item.Phone,
            item.Need,
            ConsultMail.NeedLabel(item.Need),
            Date(item.PreferredDate),
            item.Guests,
            item.Status.ToString(),
            item.Mail?.ToString());

    private static ConsultDetailView View(ConsultDetail detail)
    {
        ConsultDraft draft = detail.Request.Draft;
        return new ConsultDetailView(
            detail.Request.Id,
            detail.Request.ReceivedUtc,
            draft.Name,
            draft.Organisation,
            draft.Email,
            draft.Phone,
            draft.Need,
            ConsultMail.NeedLabel(draft.Need),
            draft.Topic,
            Date(draft.PreferredDate),
            draft.Guests,
            draft.Message,
            draft.Culture,
            draft.Source,
            detail.Request.Status.ToString(),
            detail.Note,
            detail.UpdatedUtc,
            detail.UpdatedBy,
            detail.Mail?.ToString(),
            detail.MailAttempts,
            detail.MailError,
            detail.MailSentUtc);
    }

    private static string? Date(DateOnly? value) => value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    [LoggerMessage(Level = LogLevel.Information, Message = "Tư vấn {Action}: yêu cầu {RequestId}, người dùng {UserKey}, thành công {Done}")]
    private partial void LogChange(string action, Guid requestId, Guid? userKey, bool done);
}
