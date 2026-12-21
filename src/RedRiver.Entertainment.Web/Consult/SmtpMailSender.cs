using Microsoft.Extensions.Options;
using RedRiver.Entertainment.Core.Mail;
using Umbraco.Cms.Core.Configuration.Models;
using Umbraco.Cms.Core.Mail;
using Umbraco.Cms.Core.Models.Email;

namespace RedRiver.Entertainment.Web.Consult;

/// <summary>Gửi thư bằng SMTP của Umbraco (<c>Umbraco:CMS:Global:Smtp</c>); thông tin đăng nhập chỉ ở cấu hình máy chủ.</summary>
public sealed class SmtpMailSender(IEmailSender sender, IOptionsMonitor<GlobalSettings> global) : IMailSender
{
    public bool IsConfigured => global.CurrentValue.IsSmtpServerConfigured;

    [Obsolete]
    public async Task SendAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        string from = global.CurrentValue.Smtp?.From
            ?? throw new InvalidOperationException("Chưa cấu hình người gửi.");
        // Địa chỉ khách chỉ làm Reply-To; người gửi luôn là hộp thư của hệ thống.
        EmailMessage mail = new(
            from,
            [.. message.To],
            null,
            null,
            message.ReplyTo is null ? null : [message.ReplyTo],
            message.Subject,
            message.Html ?? message.Body,
            message.Html is not null,
            null);
        await sender.SendAsync(mail, "ConsultNotification");
    }
}
