using RedRiver.Entertainment.Core.Mail;

namespace RedRiver.Entertainment.Core.Consult;

public sealed record ConsultListItem(
    Guid Id,
    DateTime ReceivedUtc,
    string Name,
    string? Organisation,
    string? Email,
    string? Phone,
    string Need,
    DateOnly? PreferredDate,
    int? Guests,
    ConsultStatus Status,
    EmailStatus? Mail);

public sealed record ConsultPage(IReadOnlyList<ConsultListItem> Items, int Total, int Page, int PageSize, int EmailFailed);

public sealed record ConsultDetail(
    ConsultRequest Request,
    string? Note,
    DateTime? UpdatedUtc,
    string? UpdatedBy,
    EmailStatus? Mail,
    int MailAttempts,
    string? MailError,
    DateTime? MailSentUtc);

/// <summary>Đọc và xử lý yêu cầu ở Backoffice. Không có thao tác xóa: yêu cầu rác chuyển sang Spam.</summary>
public interface IConsultAdmin
{
    Task<ConsultPage> ListAsync(ConsultFilter filter, CancellationToken cancellationToken);

    Task<ConsultDetail?> GetAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>False khi không có yêu cầu. <paramref name="actor"/> là tên người dùng Backoffice, ghi để truy vết.</summary>
    Task<bool> SetStatusAsync(
        Guid id, ConsultStatus status, string? note, string actor, DateTime nowUtc, CancellationToken cancellationToken);

    /// <summary>Đặt thư lỗi (hoặc đã gửi) về hàng chờ để gửi lại; false khi yêu cầu không có thư.</summary>
    Task<bool> ResendAsync(Guid id, DateTime nowUtc, CancellationToken cancellationToken);
}
