namespace RedRiver.Entertainment.Ticketing.Model;

/// <summary>Một dòng lịch sử của đơn: lần tạo và mỗi lần đổi trạng thái.</summary>
public sealed class BookingEvent
{
    public const int ActorLimit = 100;

    public int Id { get; set; }

    public int BookingId { get; set; }

    public Booking Booking { get; set; } = null!;

    public BookingStatus? FromStatus { get; set; }

    public BookingStatus ToStatus { get; set; }

    /// <summary>Tên tài khoản Backoffice thao tác, hoặc <c>khach</c> khi khách tự đặt. Không phải email khách.</summary>
    public string Actor { get; set; } = string.Empty;

    public string? Note { get; set; }

    public DateTime CreatedUtc { get; set; }
}
