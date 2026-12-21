namespace RedRiver.Entertainment.Ticketing.Model;

/// <summary>Cấu hình bán vé của một sự kiện. Liên kết với node Umbraco chỉ bằng <see cref="ContentKey"/>.</summary>
public sealed class TicketEvent
{
    public const int PaymentNoteLimit = 2000;

    public int Id { get; set; }

    /// <summary>Key của node sự kiện ở Umbraco (không có khóa ngoại: hai hệ không chung bảng).</summary>
    public Guid ContentKey { get; set; }

    public bool SalesEnabled { get; set; }

    public DateTime? OpenFromUtc { get; set; }

    public DateTime? CloseAtUtc { get; set; }

    public int MaxPerBooking { get; set; } = 10;

    public string? PaymentNoteVi { get; set; }

    public string? PaymentNoteEn { get; set; }

    public DateTime CreatedUtc { get; set; }

    public DateTime UpdatedUtc { get; set; }

    public List<TicketTier> Tiers { get; set; } = [];

    public List<Booking> Bookings { get; set; } = [];
}
