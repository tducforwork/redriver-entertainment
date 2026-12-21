namespace RedRiver.Entertainment.Ticketing.Model;

public sealed class BookingItem
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public Booking Booking { get; set; } = null!;

    public int TicketTierId { get; set; }

    public TicketTier TicketTier { get; set; } = null!;

    // Tên hạng và đơn giá sao chép tại thời điểm đặt: sửa hạng về sau không đổi đơn cũ.
    public string TierNameVi { get; set; } = string.Empty;

    public string TierNameEn { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public long UnitPrice { get; set; }
}
