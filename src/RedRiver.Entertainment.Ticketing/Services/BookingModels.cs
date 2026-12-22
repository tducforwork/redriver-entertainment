using RedRiver.Entertainment.Core.Mail;
using RedRiver.Entertainment.Ticketing.Rules;

namespace RedRiver.Entertainment.Ticketing.Services;

/// <summary>Sự kiện do Web tra từ Umbraco (đã kiểm tra xuất bản); Ticketing chỉ nhận giá trị, không biết CMS.</summary>
public sealed record EventRef(Guid ContentKey, DateTimeOffset Start, DateTimeOffset? End, string TitleVi, string TitleEn);

public enum BookingOutcome
{
    Created,
    Duplicate,
    Rejected,
}

/// <summary>Lý do từ chối ổn định cho Web ánh xạ mã trạng thái HTTP.</summary>
public static class RejectReason
{
    public const string Closed = "closed";
    public const string NotOpen = "not-open";
    public const string SoldOut = "sold-out";
    public const string TooMany = "too-many";
    public const string Invalid = "invalid";
}

public sealed record BookingResult(BookingOutcome Outcome, string? Code, string? Token, string? Reason, int? TierId)
{
    public bool Ok => Outcome != BookingOutcome.Rejected;

    public static BookingResult Created(string code, string token) => new(BookingOutcome.Created, code, token, null, null);

    public static BookingResult Duplicate(string code, string token) => new(BookingOutcome.Duplicate, code, token, null, null);

    public static BookingResult Rejected(string reason, int? tierId = null) =>
        new(BookingOutcome.Rejected, null, null, reason, tierId);
}

public sealed record SnapshotLine(string TierNameVi, string TierNameEn, int Quantity, long UnitPrice);

/// <summary>Dữ liệu một đơn để soạn thư; không có tham chiếu thực thể EF.</summary>
public sealed record BookingSnapshot(
    Guid Reference,
    string Code,
    string Token,
    string Culture,
    string Name,
    string Phone,
    string Email,
    string? Note,
    long Total,
    EventRef Event,
    IReadOnlyList<SnapshotLine> Lines,
    string? PaymentNoteVi,
    string? PaymentNoteEn,
    DateTime CreatedUtc);

/// <summary>Soạn thư cho một đơn mới. Thư được ghi vào hàng đợi trong cùng giao dịch với đơn.</summary>
public interface IBookingMailer
{
    IReadOnlyList<OutboxMessage> Compose(BookingSnapshot booking);
}

public sealed class NullBookingMailer : IBookingMailer
{
    public IReadOnlyList<OutboxMessage> Compose(BookingSnapshot booking) => [];
}

public interface IBookingService
{
    Task<BookingResult> CreateAsync(EventRef evt, BookingDraft draft, DateTimeOffset now, CancellationToken cancellationToken);
}

public sealed record TierView(
    int Id,
    string NameVi,
    string NameEn,
    string? DescriptionVi,
    string? DescriptionEn,
    long Price,
    int Remaining)
{
    public bool Available => Remaining > 0;
}

public sealed record TicketCatalogView(
    SalesState State,
    DateTime? OpenFromUtc,
    DateTime? CloseAtUtc,
    int MaxPerBooking,
    string? PaymentNoteVi,
    string? PaymentNoteEn,
    IReadOnlyList<TierView> Tiers);

public interface ITicketCatalog
{
    /// <summary>Null khi sự kiện chưa có cấu hình bán vé.</summary>
    Task<TicketCatalogView?> GetAsync(EventRef evt, DateTimeOffset now, CancellationToken cancellationToken);

    /// <summary>Trạng thái bán của nhiều sự kiện trong một lần tra (cho thẻ sự kiện); sự kiện chưa có cấu hình bán vé không có trong kết quả.</summary>
    Task<IReadOnlyDictionary<Guid, SalesState>> GetStatesAsync(
        IReadOnlyCollection<EventRef> events, DateTimeOffset now, CancellationToken cancellationToken);
}
