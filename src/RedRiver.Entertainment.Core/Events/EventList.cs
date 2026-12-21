using RedRiver.Entertainment.Core.Site;

namespace RedRiver.Entertainment.Core.Events;

public sealed record EventFacts(int Id, DateTimeOffset? Start, DateTimeOffset? End, string? Type);

/// <summary>Tab, loại và trang của danh sách sự kiện, đọc từ URL; giá trị lạ bị bỏ.</summary>
public sealed record EventListQuery(bool Past, string? Type, int Page)
{
    private const string _pastTab = "past";

    public static EventListQuery Parse(string? tab, string? type, string? page, IReadOnlyCollection<string> types) =>
        new(tab == _pastTab, type is not null && types.Contains(type) ? type : null, QueryUrl.Page(page));

    public string Url(string baseUrl, int page = 1) =>
        QueryUrl.Build(
            baseUrl,
            ("tab", Past ? _pastTab : null),
            ("type", Type),
            ("page", QueryUrl.PageValue(page)));
}

public static class EventList
{
    /// <summary>Sắp diễn ra: gần nhất trước. Đã tổ chức: mới nhất trước.</summary>
    public static IReadOnlyList<EventFacts> Filter(
        IEnumerable<EventFacts> events,
        EventListQuery query,
        DateTimeOffset now)
    {
        IEnumerable<EventFacts> matched = events.Where(item => query.Type is null || item.Type == query.Type);
        return query.Past
            ? EventRules.Held(matched, item => item.Start, item => item.End, now, int.MaxValue)
            : EventRules.Upcoming(matched, item => item.Start, item => item.End, now, int.MaxValue);
    }
}
