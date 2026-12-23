using RedRiver.Entertainment.Core.Content;
using RedRiver.Entertainment.Core.Site;

namespace RedRiver.Entertainment.Core.Events;

public enum TicketMode
{
    None,
    Website,
    External,
}

/// <summary>Trạng thái bán vé trên website do mô-đun đặt vé tính; Core chỉ nhận kết quả, không biết cơ sở dữ liệu.</summary>
public enum BookingPhase
{
    Soon,
    Open,
    SoldOut,
    Closed,
}

public enum NoTicketDisplay
{
    Hidden,
    FreeEntry,
    Contact,
}

public enum TicketBadge
{
    Past,
    NoTicket,
    Enquiry,
    Soon,
    External,
    Open,
    SoldOut,
    Closed,
}

public enum TicketBlock
{
    Hidden,
    Ended,
    FreeEntry,
    Contact,
    External,
    Booking,
}

/// <summary>Giá trị chế độ vé, khi không bán vé là chuỗi của hai dropdown trong CMS.</summary>
public sealed record EventInput(
    DateTimeOffset Start,
    DateTimeOffset? End,
    string? TicketMode,
    string? NoTicketDisplay,
    string? ExternalUrl,
    bool ShowCountdown);

public sealed record EventState(
    bool IsPast,
    TicketBadge Badge,
    TicketBlock Block,
    string? TicketUrl,
    DateTimeOffset? CountdownTo);

// Quy tắc hiển thị sự kiện (kế hoạch website 3.4; thiết kế Phase 4 mục 6). Thời điểm hiện tại do nơi gọi truyền vào.
public static class EventRules
{
    private const string _websiteMode = "Đặt chỗ trên website";
    private const string _freeEntryChoice = "Vào cửa tự do";
    private const string _contactChoice = "Nút liên hệ";

    private static readonly TimeSpan _vietnam = TimeSpan.FromHours(7);

    /// <summary>Giờ nhập trong CMS là giờ Việt Nam; trường trống (giá trị mặc định) trả null.</summary>
    public static DateTimeOffset? Local(DateTime value) =>
        value == default ? null : new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Unspecified), _vietnam);

    /// <summary>Sự kiện chọn chế độ "Đặt chỗ trên website".</summary>
    public static bool IsWebsiteMode(string? ticketMode) => ticketMode == _websiteMode;

    /// <summary>
    /// Khi sự kiện có cấu hình bán vé: khối đặt vé thay cho nút liên hệ của Phase 5 và nhãn theo trạng thái bán.
    /// Sự kiện đã diễn ra, chế độ khác hoặc không có cấu hình thì giữ nguyên.
    /// </summary>
    public static EventState WithBooking(EventState state, string? ticketMode, BookingPhase? phase)
    {
        if (state.IsPast || phase is null || !IsWebsiteMode(ticketMode))
        {
            return state;
        }

        TicketBadge badge = phase switch
        {
            BookingPhase.Open => TicketBadge.Open,
            BookingPhase.SoldOut => TicketBadge.SoldOut,
            BookingPhase.Closed => TicketBadge.Closed,
            _ => TicketBadge.Soon,
        };
        return state with { Badge = badge, Block = TicketBlock.Booking };
    }

    public static EventState Evaluate(EventInput input, DateTimeOffset now)
    {
        bool past = now >= (input.End ?? input.Start);
        DateTimeOffset? countdown = input.ShowCountdown && now < input.Start ? input.Start : null;
        TicketMode mode = input.TicketMode switch
        {
            PublishRules.ExternalMode => TicketMode.External,
            _websiteMode => TicketMode.Website,
            _ => TicketMode.None,
        };

        if (past)
        {
            return new EventState(true, TicketBadge.Past, TicketBlock.Ended, null, null);
        }

        if (mode == TicketMode.External)
        {
            string? url = WebLinks.Http(input.ExternalUrl);
            TicketBlock block = url is null ? TicketBlock.Contact : TicketBlock.External;
            return new EventState(false, TicketBadge.External, block, url, countdown);
        }

        if (mode == TicketMode.Website)
        {
            // Chưa có cấu hình bán hoặc website đang tắt nhận đơn: khách liên hệ, không hứa "sắp mở bán".
            return new EventState(false, TicketBadge.Enquiry, TicketBlock.Contact, null, countdown);
        }

        NoTicketDisplay display = input.NoTicketDisplay switch
        {
            _freeEntryChoice => NoTicketDisplay.FreeEntry,
            _contactChoice => NoTicketDisplay.Contact,
            _ => NoTicketDisplay.Hidden,
        };
        TicketBlock noTicket = display switch
        {
            NoTicketDisplay.FreeEntry => TicketBlock.FreeEntry,
            NoTicketDisplay.Contact => TicketBlock.Contact,
            _ => TicketBlock.Hidden,
        };
        return new EventState(false, TicketBadge.NoTicket, noTicket, null, countdown);
    }

    /// <summary>Sự kiện chưa kết thúc, gần nhất trước.</summary>
    public static IReadOnlyList<T> Upcoming<T>(
        IEnumerable<T> events,
        Func<T, DateTimeOffset?> start,
        Func<T, DateTimeOffset?> end,
        DateTimeOffset now,
        int take = 3) =>
        [.. events
            .Where(item => start(item) is { } from && (end(item) ?? from) > now)
            .OrderBy(item => start(item))
            .Take(take)];

    /// <summary>Sự kiện được đánh dấu nổi bật, chưa kết thúc, gần nhất; null khi không có.</summary>
    public static T? Featured<T>(
        IEnumerable<T> events,
        Func<T, bool> featured,
        Func<T, DateTimeOffset?> start,
        Func<T, DateTimeOffset?> end,
        DateTimeOffset now)
        where T : class =>
        Upcoming(events.Where(featured), start, end, now, 1).FirstOrDefault();

    /// <summary>Sự kiện đã kết thúc, mới nhất trước.</summary>
    public static IReadOnlyList<T> Held<T>(
        IEnumerable<T> events,
        Func<T, DateTimeOffset?> start,
        Func<T, DateTimeOffset?> end,
        DateTimeOffset now,
        int take = 3) =>
        [.. events
            .Where(item => start(item) is { } from && (end(item) ?? from) <= now)
            .OrderByDescending(item => start(item))
            .Take(take)];
}
