using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;

namespace RedRiver.Entertainment.Web.Consult;

/// <summary>
/// Mã hóa mật khẩu SMTP bằng Data Protection với kho khóa riêng trong <c>umbraco/Data</c> (trên Windows khóa được bảo vệ
/// thêm bằng DPAPI của máy). Mất kho khóa hoặc chuyển máy thì phải nhập lại mật khẩu.
/// </summary>
// Chép từ redriverco (RedRiver.Web/Consult/MailSettingsService.cs, commit 9a80ed4), tách file, đổi tên ứng dụng.
public sealed class MailSecrets(IHostEnvironment hosting)
{
    private readonly Lazy<IDataProtector> _protector = new(() =>
    {
        DirectoryInfo keys = new(Path.Combine(hosting.ContentRootPath, "umbraco", "Data", "RedRiver", "MailKeys"));
        IDataProtectionProvider provider = DataProtectionProvider.Create(keys, builder =>
        {
            builder.SetApplicationName("RedRiver.Entertainment.MailSettings");
            if (OperatingSystem.IsWindows())
            {
                builder.ProtectKeysWithDpapi(protectToLocalMachine: true);
            }
        });
        return provider.CreateProtector("RedRiver.Entertainment.MailSettings.v1");
    });

    public string Protect(string secret) => _protector.Value.Protect(secret);

    public string? TryUnprotect(string cipher)
    {
        try
        {
            return _protector.Value.Unprotect(cipher);
        }
        catch (Exception exception) when (exception is CryptographicException or IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
