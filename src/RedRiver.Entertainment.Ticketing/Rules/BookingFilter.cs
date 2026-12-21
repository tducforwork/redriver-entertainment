using System.Globalization;
using RedRiver.Entertainment.Ticketing.Model;

namespace RedRiver.Entertainment.Ticketing.Rules;

/// <summary>Bộ lọc danh sách đơn; mọi giá trị lạ bị bỏ thay vì gây lỗi (đầu vào là chuỗi truy vấn).</summary>
public sealed record BookingFilter(
    int? EventId, BookingStatus? Status, DateOnly? From, DateOnly? To, string? Search, int Page)
{
    public const int PageSize = 20;
    public const int SearchLimit = 100;
    public const int MaxPage = 100_000;

    public static BookingFilter Parse(
        string? eventId, string? status, string? from, string? to, string? search, string? page)
    {
        int? id = int.TryParse(eventId, NumberStyles.None, CultureInfo.InvariantCulture, out int parsed) && parsed > 0 ? parsed : null;
        BookingStatus? state = Enum.TryParse(status, ignoreCase: true, out BookingStatus value) && Enum.IsDefined(value) && !int.TryParse(status, out _)
            ? value
            : null;
        string? text = search?.Trim();
        text = string.IsNullOrEmpty(text) ? null : text.Length > SearchLimit ? text[..SearchLimit] : text;
        int number = long.TryParse(page, NumberStyles.None, CultureInfo.InvariantCulture, out long p) ? (int)Math.Clamp(p, 1, MaxPage) : 1;
        return new BookingFilter(id, state, Day(from), Day(to), text, number);
    }

    /// <summary>Cặp tham số truy vấn của bộ lọc (không gồm trang), để giữ bộ lọc khi chuyển trang hoặc xuất CSV.</summary>
    public IReadOnlyList<KeyValuePair<string, string>> ToQuery()
    {
        List<KeyValuePair<string, string>> pairs = [];
        if (EventId is { } id)
        {
            pairs.Add(new("event", id.ToString(CultureInfo.InvariantCulture)));
        }

        if (Status is { } status)
        {
            pairs.Add(new("status", status.ToString()));
        }

        if (From is { } from)
        {
            pairs.Add(new("from", from.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }

        if (To is { } to)
        {
            pairs.Add(new("to", to.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
        }

        if (Search is not null)
        {
            pairs.Add(new("q", Search));
        }

        return pairs;
    }

    private static DateOnly? Day(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly day) ? day : null;
}
