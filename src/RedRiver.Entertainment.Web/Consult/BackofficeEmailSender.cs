using MimeKit;
using Umbraco.Cms.Core.Mail;
using Umbraco.Cms.Core.Models.Email;

namespace RedRiver.Entertainment.Web.Consult;

/// <summary>
/// Thay bộ gửi email của Umbraco để thư hệ thống (quên mật khẩu, mời người dùng) dùng chung máy chủ gửi thư với thư tư vấn
/// và đặt chỗ. Người gửi luôn là địa chỉ đã cấu hình, vì máy chủ SMTP từ chối địa chỉ khác tài khoản.
/// </summary>
// Chép có chọn lọc từ redriverco (RedRiver.Web/Consult/RedRiverEmailSender.cs, commit 9a80ed4).
public sealed class BackofficeEmailSender(MailSettingsService settings) : IEmailSender
{
    public Task SendAsync(EmailMessage message, string emailType) => SendAsync(message, emailType, false, null);

    public Task SendAsync(EmailMessage message, string emailType, bool enableNotification) =>
        SendAsync(message, emailType, enableNotification, null);

    public async Task SendAsync(EmailMessage message, string emailType, bool enableNotification, TimeSpan? expires)
    {
        SmtpAccount account = settings.Account() ?? throw new InvalidOperationException("Chưa cấu hình gửi email.");
        using MimeMessage mime = new() { Subject = message.Subject ?? string.Empty };
        mime.From.Add(account.From);
        Add(mime.To, message.To);
        Add(mime.Cc, message.Cc);
        Add(mime.Bcc, message.Bcc);
        Add(mime.ReplyTo, message.ReplyTo);
        BodyBuilder body = message.IsBodyHtml ? new() { HtmlBody = message.Body } : new() { TextBody = message.Body };
        foreach (EmailMessageAttachment attachment in message.Attachments ?? [])
        {
            body.Attachments.Add(attachment.FileName, attachment.Stream);
        }

        mime.Body = body.ToMessageBody();
        using CancellationTokenSource timeout = new(expires is { } limit && limit > TimeSpan.Zero ? limit : TimeSpan.FromMinutes(2));
        await MailSmtp.SendAsync(account, mime, timeout.Token);
    }

    public bool CanSendRequiredEmail() => settings.Current.CanSend;

    private static void Add(InternetAddressList list, IEnumerable<string?>? addresses)
    {
        foreach (string? address in addresses ?? [])
        {
            if (!string.IsNullOrWhiteSpace(address))
            {
                list.Add(MailboxAddress.Parse(address));
            }
        }
    }
}
