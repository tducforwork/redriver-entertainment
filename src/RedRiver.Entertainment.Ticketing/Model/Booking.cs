namespace RedRiver.Entertainment.Ticketing.Model;

public sealed class Booking
{
    public const int CodeLength = 10;
    public const int NameLimit = 100;
    public const int PhoneLimit = 30;
    public const int EmailLimit = 254;
    public const int NoteLimit = 1000;
    public const int TokenLength = 22;

    public int Id { get; set; }

    /// <summary>Mã đơn dạng <c>RRE-24A7KQ</c>, duy nhất.</summary>
    public string Code { get; set; } = string.Empty;

    public int TicketEventId { get; set; }

    public TicketEvent TicketEvent { get; set; } = null!;

    public string Name { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string? Note { get; set; }

    public long Total { get; set; }

    public BookingStatus Status { get; set; } = BookingStatus.New;

    /// <summary><c>vi</c> hoặc <c>en</c>: ngôn ngữ khách đã đặt, dùng cho email và trang xác nhận.</summary>
    public string Culture { get; set; } = "vi";

    public string Source { get; set; } = "web";

    /// <summary>Mã chống gửi trùng do trang sinh khi mở form; duy nhất.</summary>
    public Guid SubmissionKey { get; set; }

    /// <summary>Mã ngẫu nhiên trong liên kết trang xác nhận. Là khả năng truy cập, không ghi vào log.</summary>
    public string AccessToken { get; set; } = string.Empty;

    // Dự phòng mở rộng thanh toán (mục 4.7); bản khung chưa dùng.
    public string? PaymentMethod { get; set; }

    public string? PaymentReference { get; set; }

    public DateTime CreatedUtc { get; set; }

    public DateTime UpdatedUtc { get; set; }

    public List<BookingItem> Items { get; set; } = [];

    public List<BookingEvent> History { get; set; } = [];
}
