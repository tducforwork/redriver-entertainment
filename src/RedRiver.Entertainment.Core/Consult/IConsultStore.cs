using RedRiver.Entertainment.Core.Mail;

namespace RedRiver.Entertainment.Core.Consult;

/// <summary>Kho yêu cầu tư vấn.</summary>
public interface IConsultStore
{
    /// <summary>
    /// Ghi yêu cầu, kèm thư vào hàng đợi chung khi <paramref name="mail"/> khác null, trong một transaction.
    /// Trả false (không ghi gì) khi cùng mã gửi đã có, hoặc cùng nội dung vừa được gửi trong 10 phút.
    /// </summary>
    Task<bool> TryAddAsync(ConsultRequest request, OutboxMessage? mail, CancellationToken cancellationToken);
}
