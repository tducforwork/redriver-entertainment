using MimeKit;
using RedRiver.Entertainment.Core.Mail;

namespace RedRiver.Entertainment.Web.Consult;

/// <summary>Gửi thư trong hàng đợi (HTML kèm bản chữ thường) bằng máy chủ gửi thư đang hiệu lực.</summary>
public sealed class SmtpMailSender(MailSettingsService settings) : IMailSender
{
    public bool IsConfigured => settings.Current.CanSend;

    public async Task SendAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        SmtpAccount account = settings.Account() ?? throw new InvalidOperationException("Chưa cấu hình gửi email.");
        using MimeMessage mime = new() { Subject = message.Subject };
        // Địa chỉ khách chỉ làm Reply-To; người gửi luôn là hộp thư của hệ thống.
        mime.From.Add(account.From);
        foreach (string to in message.To)
        {
            mime.To.Add(MailboxAddress.Parse(to));
        }

        if (message.ReplyTo is not null)
        {
            mime.ReplyTo.Add(MailboxAddress.Parse(message.ReplyTo));
        }

        mime.Body = new BodyBuilder { TextBody = message.Body, HtmlBody = message.Html }.ToMessageBody();
        await MailSmtp.SendAsync(account, mime, cancellationToken);
    }
}
