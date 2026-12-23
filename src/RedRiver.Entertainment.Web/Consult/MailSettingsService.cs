using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using MimeKit;
using RedRiver.Entertainment.Core.Mail;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Configuration.Models;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Infrastructure.Scoping;
using SmtpSettings = RedRiver.Entertainment.Core.Mail.SmtpSettings;

namespace RedRiver.Entertainment.Web.Consult;

/// <summary>Cấu hình đang hiệu lực, không có mật khẩu. <c>FromBackoffice</c> sai: đang dùng cấu hình máy chủ.</summary>
public sealed record MailSnapshot(
    SmtpSettings Settings,
    bool FromBackoffice,
    bool HasPassword,
    bool PasswordUnreadable,
    DateTime? UpdatedUtc,
    string? UpdatedBy)
{
    /// <summary>Gửi được: đủ máy chủ, địa chỉ gửi; có tài khoản thì phải có mật khẩu đọc được.</summary>
    public bool CanSend => Settings.CanSend && (Settings.Username is null || HasPassword);
}

/// <summary>Thông tin đăng nhập SMTP để gửi; chỉ giữ trong bộ nhớ, không ghi log.</summary>
public sealed class SmtpAccount(SmtpSettings settings, string? password)
{
    public string Host { get; } = settings.Host!;

    public int Port { get; } = settings.Port;

    public MailSecurity Security { get; } = settings.Security;

    public string? Username { get; } = settings.Username;

    public string? Password { get; } = password;

    public MailboxAddress From { get; } = new(settings.FromName ?? SmtpSettings.DefaultFromName, settings.FromAddress!);
}

/// <summary>
/// Đọc và lưu máy chủ gửi thư. Có dòng trong bảng <c>rrMailSettings</c> thì dùng dòng đó; chưa có thì dùng cấu hình máy chủ
/// (<c>Umbraco:CMS:Global:Smtp</c>). Kết quả được giữ trong bộ nhớ, thay khi lưu.
/// </summary>
// Chép có chọn lọc từ redriverco (RedRiver.Web/Consult/MailSettingsService.cs, commit 9a80ed4): chỉ phần SMTP; thêm yêu
// cầu nhập lại mật khẩu khi đổi máy chủ hoặc tài khoản.
public sealed partial class MailSettingsService(
    IScopeProvider scopes,
    IRuntimeState runtime,
    IOptionsMonitor<GlobalSettings> global,
    MailSecrets secrets,
    ILogger<MailSettingsService> logger)
{
    private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly Lock _lock = new();
    private Stored? _stored;
    private bool _loaded;

    public MailSnapshot Current => Load() is { } stored
        ? new MailSnapshot(
            stored.Settings,
            true,
            stored.Cipher is not null && stored.Readable,
            stored.Cipher is not null && !stored.Readable,
            stored.UpdatedUtc,
            stored.UpdatedBy)
        : ServerSnapshot();

    /// <summary>Tài khoản để gửi, null khi chưa đủ cấu hình.</summary>
    public SmtpAccount? Account()
    {
        Stored? stored = Load();
        if (!Current.CanSend)
        {
            return null;
        }

        return stored is null
            ? new SmtpAccount(ServerSnapshot().Settings, global.CurrentValue.Smtp?.Password)
            : new SmtpAccount(stored.Settings, stored.Cipher is null ? null : secrets.TryUnprotect(stored.Cipher));
    }

    /// <summary>Lưu cấu hình; mật khẩu trống thì giữ mật khẩu cũ. Trả lỗi theo trường, rỗng khi đã lưu.</summary>
    public async Task<Dictionary<string, string>> SaveAsync(
        SmtpSettings input, string? password, string user, CancellationToken cancellationToken)
    {
        Stored? old = Load();
        string? cipher = old is { Readable: true } && SmtpSettingsRules.CanKeepPassword(old.Settings, input)
            ? old.Cipher
            : null;
        bool newPassword = !string.IsNullOrEmpty(password);
        Dictionary<string, string> errors = SmtpSettingsRules.Validate(input, newPassword || cipher is not null);
        if (password is { Length: > SmtpSettingsRules.PasswordLimit })
        {
            errors["password"] = "Mật khẩu quá dài.";
        }

        if (errors.Count > 0)
        {
            return errors;
        }

        SmtpSettings settings = SmtpSettingsRules.Normalize(input);
        if (settings.Username is null)
        {
            cipher = null;
        }
        else if (newPassword)
        {
            try
            {
                cipher = secrets.Protect(password!);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or CryptographicException)
            {
                LogKeyStoreFailed(exception.GetType().Name);
                errors["password"] = "Máy chủ không ghi được khóa mã hóa. Báo quản trị máy chủ cấp quyền ghi umbraco/Data.";
                return errors;
            }
        }

        MailSettingsRow row = new()
        {
            Settings = JsonSerializer.Serialize(settings, _json),
            PasswordCipher = cipher,
            UpdatedUtc = DateTime.UtcNow,
            UpdatedBy = user.Length > 255 ? user[..255] : user,
        };
        using (IScope scope = scopes.CreateScope())
        {
            if (await scope.Database.UpdateAsync(row, cancellationToken) == 0)
            {
                await scope.Database.InsertAsync(row, cancellationToken);
            }

            scope.Complete();
        }

        lock (_lock)
        {
            _stored = new Stored(settings, cipher, true, row.UpdatedUtc, row.UpdatedBy);
            _loaded = true;
        }

        return errors;
    }

    private Stored? Load()
    {
        lock (_lock)
        {
            // Khi đang cài đặt hoặc nâng cấp, bảng có thể chưa có: dùng cấu hình máy chủ, chưa ghi nhớ.
            if (_loaded || runtime.Level != RuntimeLevel.Run)
            {
                return _stored;
            }

            try
            {
                using IScope scope = scopes.CreateScope(autoComplete: true);
                MailSettingsRow? row = scope.Database.SingleOrDefaultById<MailSettingsRow>(MailSettingsRow.SingleId);
                _stored = row is null
                    ? null
                    : new Stored(
                        JsonSerializer.Deserialize<SmtpSettings>(row.Settings, _json)
                            ?? throw new JsonException("Cấu hình email rỗng."),
                        row.PasswordCipher,
                        row.PasswordCipher is null || secrets.TryUnprotect(row.PasswordCipher) is not null,
                        row.UpdatedUtc,
                        row.UpdatedBy);
                _loaded = true;
            }
            catch (Exception exception)
            {
                LogLoadFailed(exception.GetType().Name);
            }

            return _stored;
        }
    }

    private MailSnapshot ServerSnapshot()
    {
        Umbraco.Cms.Core.Configuration.Models.SmtpSettings? smtp = global.CurrentValue.Smtp;
        _ = MailboxAddress.TryParse(smtp?.From ?? string.Empty, out MailboxAddress? from);
        SmtpSettings settings = new(
            string.IsNullOrWhiteSpace(smtp?.Host) ? null : smtp.Host,
            smtp?.Port is > 0 ? smtp.Port : 587,
            Enum.TryParse(smtp?.SecureSocketOptions.ToString(), out MailSecurity security) ? security : MailSecurity.Auto,
            string.IsNullOrWhiteSpace(smtp?.Username) ? null : smtp.Username,
            from?.Address,
            string.IsNullOrWhiteSpace(from?.Name) ? SmtpSettings.DefaultFromName : from.Name);
        return new MailSnapshot(settings, false, !string.IsNullOrEmpty(smtp?.Password), false, null, null);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Không đọc được máy chủ gửi thư đã lưu: {ErrorType}")]
    private partial void LogLoadFailed(string errorType);

    [LoggerMessage(Level = LogLevel.Error, Message = "Không ghi được khóa mã hóa mật khẩu email: {ErrorType}")]
    private partial void LogKeyStoreFailed(string errorType);

    private sealed record Stored(SmtpSettings Settings, string? Cipher, bool Readable, DateTime UpdatedUtc, string UpdatedBy);
}
