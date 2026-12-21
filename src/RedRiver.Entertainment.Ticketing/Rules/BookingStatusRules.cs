using RedRiver.Entertainment.Ticketing.Model;

namespace RedRiver.Entertainment.Ticketing.Rules;

/// <summary>Chuyển trạng thái đơn (thiết kế Phase 8 mục 3). Đơn đã hủy là cuối; đặt lại phải tạo đơn mới.</summary>
public static class BookingStatusRules
{
    public static bool CanMove(BookingStatus from, BookingStatus to, string? note) =>
        (from, to) switch
        {
            (BookingStatus.New, BookingStatus.Contacted) => true,
            (BookingStatus.New, BookingStatus.Paid) => true,
            (BookingStatus.Contacted, BookingStatus.Paid) => true,
            (BookingStatus.New or BookingStatus.Contacted, BookingStatus.Cancelled) => true,
            (BookingStatus.Paid, BookingStatus.Cancelled) => !string.IsNullOrWhiteSpace(note),
            _ => false,
        };

    /// <summary>Đơn chưa hủy giữ vé.</summary>
    public static bool HoldsStock(BookingStatus status) => status != BookingStatus.Cancelled;
}
