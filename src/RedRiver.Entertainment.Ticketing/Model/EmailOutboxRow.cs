namespace RedRiver.Entertainment.Ticketing.Model;

/// <summary>
/// Hàng đợi thư dùng chung (bảng <c>rrEmailOutbox</c>, do Umbraco migration <c>rre-consult-1</c> tạo ở Phase 7).
/// Ánh xạ ở đây để đơn và thư xếp hàng nằm trong cùng một giao dịch; <b>không</b> tạo hay sửa bảng này trong migration
/// của Ticketing. Cột phải khớp <c>EmailOutboxRow</c> ở Web/Consult/ConsultRows.cs.
/// </summary>
public sealed class EmailOutboxRow
{
    public const string TableName = "rrEmailOutbox";

    public Guid Id { get; set; }

    public string Kind { get; set; } = string.Empty;

    public Guid Reference { get; set; }

    public string Recipients { get; set; } = string.Empty;

    public string? ReplyTo { get; set; }

    public string Subject { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;

    public string? Html { get; set; }

    /// <summary>Giá trị số của <c>EmailStatus</c> ở Core (Pending = 0).</summary>
    public int Status { get; set; }

    public DateTime CreatedUtc { get; set; }

    public int Attempts { get; set; }

    public DateTime? NextAttemptUtc { get; set; }

    public DateTime? LockedUntilUtc { get; set; }

    public string? ErrorCode { get; set; }

    public DateTime? SentUtc { get; set; }
}
