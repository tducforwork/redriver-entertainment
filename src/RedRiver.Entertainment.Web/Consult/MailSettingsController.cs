using System.Globalization;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using RedRiver.Entertainment.Core.Consult;
using RedRiver.Entertainment.Core.Mail;
using Umbraco.Cms.Api.Management.Controllers;
using Umbraco.Cms.Api.Management.Routing;
using Umbraco.Cms.Core.Models.Membership;
using Umbraco.Cms.Core.Security;
using Umbraco.Cms.Web.Common.Authorization;

namespace RedRiver.Entertainment.Web.Consult;

public sealed record MailSettingsView(
    bool FromBackoffice,
    string? Host,
    int Port,
    string Security,
    string? Username,
    bool HasPassword,
    bool PasswordUnreadable,
    string? FromAddress,
    string? FromName,
    bool CanSend,
    DateTime? UpdatedUtc,
    string? UpdatedBy,
    string? UserEmail);

public sealed record MailSettingsInput(
    string? Host,
    int Port,
    string? Security,
    string? Username,
    string? Password,
    string? FromAddress,
    string? FromName);

public sealed record MailSettingsErrors(IReadOnlyDictionary<string, string> Errors) : InputRejected;

public sealed record MailTestInput(string? To);

public sealed record MailTestResult(bool Ok, string? Code);

/// <summary>
/// API tab "Gửi thư (SMTP)", chỉ quản trị viên. Mật khẩu không bao giờ trả về; nhật ký không ghi địa chỉ hay giá trị.
/// </summary>
// Chép có chọn lọc từ redriverco (RedRiver.Web/Consult/MailSettingsController.cs, commit 9a80ed4).
[ApiVersion("1.0")]
[VersionedApiBackOfficeRoute("redriver/mail-settings")]
[ApiExplorerSettings(GroupName = "Red River Consult")]
[Authorize(Policy = AuthorizationPolicies.RequireAdminAccess)]
public sealed partial class MailSettingsController(
    MailSettingsService settings,
    IBackOfficeSecurityAccessor security,
    ILogger<MailSettingsController> logger) : ManagementApiControllerBase
{
    private const int _testsPerMinute = 5;
    private static readonly Lock _testLock = new();
    private static readonly Queue<DateTime> _tests = new();

    [HttpGet("")]
    public ActionResult<MailSettingsView> Get()
    {
        MailSnapshot snapshot = settings.Current;
        SmtpSettings value = snapshot.Settings;
        return new MailSettingsView(
            snapshot.FromBackoffice,
            value.Host,
            value.Port,
            value.Security.ToString(),
            value.Username,
            snapshot.HasPassword,
            snapshot.PasswordUnreadable,
            value.FromAddress,
            value.FromName,
            snapshot.CanSend,
            snapshot.UpdatedUtc,
            snapshot.UpdatedBy,
            CurrentUser?.Email);
    }

    [HttpPut("")]
    public async Task<IActionResult> Save(MailSettingsInput input, CancellationToken cancellationToken)
    {
        // Giá trị lạ thành -1 để phần kiểm tra báo lỗi cùng các ô khác.
        MailSecurity mode = Enum.TryParse(input.Security, out MailSecurity parsed) ? parsed : (MailSecurity)(-1);
        Dictionary<string, string> errors = await settings.SaveAsync(
            new SmtpSettings(input.Host, input.Port, mode, input.Username, input.FromAddress, input.FromName),
            input.Password,
            CurrentUser?.Name ?? string.Empty,
            cancellationToken);
        if (errors.Count > 0)
        {
            return BadRequest(new MailSettingsErrors(errors));
        }

        LogSaved(CurrentUser?.Key);
        return Ok();
    }

    [HttpPost("test")]
    public async Task<ActionResult<MailTestResult>> Test(MailTestInput input, CancellationToken cancellationToken)
    {
        string to = input.To?.Trim() ?? string.Empty;
        if (!ConsultForm.IsEmail(to))
        {
            return BadRequest(new MailSettingsErrors(
                new Dictionary<string, string> { ["to"] = "Nhập email nhận thư thử hợp lệ." }));
        }

        if (!TakeTestSlot())
        {
            return new MailTestResult(false, "rate");
        }

        if (settings.Account() is not { } account)
        {
            return new MailTestResult(false, "not-configured");
        }

        string sent = DateTime.UtcNow.AddHours(7).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
        using MimeMessage message = new()
        {
            Subject = "[Red River Entertainment] Thư thử cấu hình email",
            Body = new TextPart("plain")
            {
                Text = $"Thư thử gửi từ trang quản trị website Red River Entertainment lúc {sent} (giờ Việt Nam).\n\n"
                    + "Nhận được thư này nghĩa là cấu hình gửi email đang hoạt động.",
            },
        };
        message.From.Add(account.From);
        message.To.Add(MailboxAddress.Parse(to));
        try
        {
            await MailSmtp.SendAsync(account, message, cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            string code = MailSmtp.Classify(exception);
            LogTest(CurrentUser?.Key, code, EmailDispatcher.ErrorCode(exception));
            return new MailTestResult(false, code);
        }

        LogTest(CurrentUser?.Key, "ok", null);
        return new MailTestResult(true, null);
    }

    private new IUser? CurrentUser => security.BackOfficeSecurity?.CurrentUser;

    // Giới hạn chung cho cả máy chủ, tránh bị dùng để gửi thư rác.
    private static bool TakeTestSlot()
    {
        DateTime now = DateTime.UtcNow;
        lock (_testLock)
        {
            while (_tests.TryPeek(out DateTime first) && now - first > TimeSpan.FromMinutes(1))
            {
                _tests.Dequeue();
            }

            if (_tests.Count >= _testsPerMinute)
            {
                return false;
            }

            _tests.Enqueue(now);
            return true;
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Máy chủ gửi thư đã lưu: người dùng {UserKey}")]
    private partial void LogSaved(Guid? userKey);

    [LoggerMessage(Level = LogLevel.Information, Message = "Gửi thử email: người dùng {UserKey}, kết quả {Result}, lỗi {ErrorType}")]
    private partial void LogTest(Guid? userKey, string result, string? errorType);
}
