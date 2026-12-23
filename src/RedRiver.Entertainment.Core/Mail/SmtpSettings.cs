using System.Text.Json.Serialization;
using RedRiver.Entertainment.Core.Consult;

namespace RedRiver.Entertainment.Core.Mail;

/// <summary>Kiểu mã hóa kết nối SMTP (khớp tên với SecureSocketOptions của MailKit).</summary>
public enum MailSecurity
{
    Auto,
    StartTls,
    SslOnConnect,
    None,
}

/// <summary>Cấu hình máy chủ gửi thư, không gồm mật khẩu (mật khẩu lưu riêng, đã mã hóa).</summary>
// Chép có chọn lọc từ redriverco (RedRiver.Core/Consult/MailSettings.cs, commit 9a80ed4): chỉ phần SMTP, người nhận ở
// rrConsultSettings.
public sealed record SmtpSettings(
    string? Host,
    int Port,
    MailSecurity Security,
    string? Username,
    string? FromAddress,
    string? FromName)
{
    public const string DefaultFromName = "Red River Entertainment";

    /// <summary>Đủ để gửi: có máy chủ, cổng và địa chỉ gửi.</summary>
    [JsonIgnore]
    public bool CanSend =>
        !string.IsNullOrWhiteSpace(Host) && Port is > 0 and <= 65535 && ConsultForm.IsEmail(FromAddress ?? string.Empty);
}

/// <summary>Kiểm tra cấu hình trước khi lưu; trả lỗi theo tên trường (tiếng Việt).</summary>
public static class SmtpSettingsRules
{
    public const int HostLimit = 253;
    public const int NameLimit = 100;
    public const int PasswordLimit = 256;

    public static Dictionary<string, string> Validate(SmtpSettings settings, bool hasPassword)
    {
        Dictionary<string, string> errors = [];
        string host = settings.Host?.Trim() ?? string.Empty;
        if (host.Length == 0)
        {
            errors["host"] = "Nhập máy chủ SMTP, ví dụ smtp.gmail.com.";
        }
        else if (host.Length > HostLimit || host.Any(c => char.IsWhiteSpace(c) || c is '/' or ':' or '@'))
        {
            errors["host"] = "Máy chủ chỉ gồm tên miền hoặc địa chỉ IP, không có http://, cổng hay dấu cách.";
        }

        if (settings.Port is < 1 or > 65535)
        {
            errors["port"] = "Cổng từ 1 đến 65535 (Gmail: 587).";
        }

        if (!Enum.IsDefined(settings.Security))
        {
            errors["security"] = "Chọn kiểu mã hóa.";
        }

        string username = settings.Username?.Trim() ?? string.Empty;
        if (username.Length > ConsultForm.EmailLimit)
        {
            errors["username"] = "Tài khoản quá dài.";
        }
        else if (username.Length > 0 && !hasPassword)
        {
            errors["password"] = "Nhập mật khẩu của tài khoản này.";
        }

        if (!ConsultForm.IsEmail(settings.FromAddress?.Trim() ?? string.Empty))
        {
            errors["fromAddress"] = "Nhập địa chỉ gửi hợp lệ (Gmail: chính tài khoản Gmail).";
        }

        if ((settings.FromName?.Trim().Length ?? 0) > NameLimit || settings.FromName?.Any(char.IsControl) == true)
        {
            errors["fromName"] = $"Tên hiển thị tối đa {NameLimit} ký tự, không xuống dòng.";
        }

        return errors;
    }

    public static SmtpSettings Normalize(SmtpSettings settings) => settings with
    {
        Host = settings.Host?.Trim().ToLowerInvariant(),
        Username = Blank(settings.Username),
        FromAddress = settings.FromAddress?.Trim(),
        FromName = Blank(settings.FromName) ?? SmtpSettings.DefaultFromName,
    };

    /// <summary>
    /// Mật khẩu đã lưu chỉ dùng tiếp cho đúng máy chủ và tài khoản cũ; đổi một trong hai thì phải nhập lại, để không ai
    /// lấy được mật khẩu bằng cách trỏ sang máy chủ khác.
    /// </summary>
    public static bool CanKeepPassword(SmtpSettings before, SmtpSettings after)
    {
        (before, after) = (Normalize(before), Normalize(after));
        return before.Host == after.Host && before.Username == after.Username;
    }

    private static string? Blank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
