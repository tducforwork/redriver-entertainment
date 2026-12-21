using System.Globalization;

namespace RedRiver.Entertainment.Core.Mail;

/// <summary>
/// Gửi một thư đến hạn trong hàng đợi. Kiểu "ít nhất một lần": sập ngay sau khi SMTP nhận thì thư có thể lặp,
/// yêu cầu không lặp.
/// </summary>
public sealed class EmailDispatcher(IEmailOutbox outbox, IMailSender sender, TimeProvider clock)
{
    private static readonly TimeSpan _lease = TimeSpan.FromMinutes(5);

    /// <summary>True khi đã xử lý một thư; false khi hàng đợi trống hoặc chưa cấu hình SMTP (không tính lượt).</summary>
    public async Task<bool> RunOnceAsync(CancellationToken cancellationToken)
    {
        if (!sender.IsConfigured)
        {
            return false;
        }

        OutboxJob? job = await outbox.ClaimAsync(clock.GetUtcNow().UtcDateTime, _lease, cancellationToken);
        if (job is null)
        {
            return false;
        }

        // Khóa hết hạn nhiều lần (tiến trình sập khi đang gửi) cũng tính lượt, tránh thử mãi.
        if (job.Attempts > EmailRetry.MaxAttempts)
        {
            await outbox.MarkFailureAsync(job.Message.Id, EmailStatus.Failed, null, "LeaseExpired", cancellationToken);
            return true;
        }

        try
        {
            await sender.SendAsync(job.Message, cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            (EmailStatus status, DateTime? next) = EmailRetry.AfterFailure(job.Attempts, clock.GetUtcNow().UtcDateTime);
            await outbox.MarkFailureAsync(job.Message.Id, status, next, ErrorCode(exception), cancellationToken);
            return true;
        }

        await outbox.MarkSentAsync(job.Message.Id, clock.GetUtcNow().UtcDateTime, cancellationToken);
        return true;
    }

    /// <summary>Tên loại lỗi, thêm mã số SMTP nếu có. Không dùng Message vì có thể chứa địa chỉ hay nội dung.</summary>
    public static string ErrorCode(Exception exception)
    {
        object? status = exception.GetType().GetProperty("StatusCode")?.GetValue(exception);
        return status is Enum code
            ? $"{exception.GetType().Name} {Convert.ToInt32(code, CultureInfo.InvariantCulture)}"
            : exception.GetType().Name;
    }
}
