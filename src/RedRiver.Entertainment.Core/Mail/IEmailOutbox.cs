namespace RedRiver.Entertainment.Core.Mail;

/// <summary>Hàng đợi thư dùng chung. Mọi lượt gọi phải an toàn khi nhiều tiến trình cùng chạy.</summary>
public interface IEmailOutbox
{
    /// <summary>Nhận nguyên tử một thư đến hạn (hoặc đang gửi mà khóa đã hết), tăng số lần thử và khóa trong <paramref name="lease"/>.</summary>
    Task<OutboxJob?> ClaimAsync(DateTime nowUtc, TimeSpan lease, CancellationToken cancellationToken);

    Task MarkSentAsync(Guid id, DateTime nowUtc, CancellationToken cancellationToken);

    /// <param name="errorCode">Chỉ là tên loại lỗi; không bao giờ mang nội dung thư.</param>
    Task MarkFailureAsync(Guid id, EmailStatus status, DateTime? nextUtc, string errorCode, CancellationToken cancellationToken);
}

public interface IMailSender
{
    /// <summary>False khi chưa cấu hình SMTP: hàng đợi giữ nguyên, không tính lượt thử.</summary>
    bool IsConfigured { get; }

    Task SendAsync(OutboxMessage message, CancellationToken cancellationToken);
}
