using System.Net.Sockets;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using RedRiver.Entertainment.Core.Mail;

namespace RedRiver.Entertainment.Web.Consult;

/// <summary>Kết nối SMTP bằng MailKit và đổi lỗi thành mã dễ hiểu cho trang cấu hình.</summary>
// Chép từ redriverco (RedRiver.Web/Consult/RedRiverEmailSender.cs, commit 9a80ed4), tách file.
public static class MailSmtp
{
    public static async Task SendAsync(SmtpAccount account, MimeMessage message, CancellationToken cancellationToken)
    {
        using SmtpClient client = new() { Timeout = 30_000 };
        await client.ConnectAsync(account.Host, account.Port, Map(account.Security), cancellationToken);
        if (account.Username is not null)
        {
            await client.AuthenticateAsync(account.Username, account.Password ?? string.Empty, cancellationToken);
        }

        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }

    /// <summary>Mã lỗi cho giao diện; không trả nội dung lỗi của máy chủ vì có thể chứa địa chỉ.</summary>
    public static string Classify(Exception exception) => exception switch
    {
        AuthenticationException => "auth",
        ServiceNotAuthenticatedException => "auth-required",
        NotSupportedException => "auth-unsupported",
        SslHandshakeException => "tls",
        SmtpCommandException { ErrorCode: SmtpErrorCode.SenderNotAccepted } => "sender",
        SmtpCommandException { ErrorCode: SmtpErrorCode.RecipientNotAccepted } => "recipient",
        SmtpCommandException => "rejected",
        SmtpProtocolException => "protocol",
        SocketException or TimeoutException or OperationCanceledException or IOException => "connect",
        _ => "unknown",
    };

    private static SecureSocketOptions Map(MailSecurity security) => security switch
    {
        MailSecurity.StartTls => SecureSocketOptions.StartTls,
        MailSecurity.SslOnConnect => SecureSocketOptions.SslOnConnect,
        MailSecurity.None => SecureSocketOptions.None,
        _ => SecureSocketOptions.Auto,
    };
}
