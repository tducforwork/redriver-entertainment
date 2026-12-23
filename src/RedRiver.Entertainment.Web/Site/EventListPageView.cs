using RedRiver.Entertainment.Core.Events;
using RedRiver.Entertainment.Core.Site;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site;

public sealed record FilterLink(string Label, string Url, bool IsCurrent)
{
    public string? AriaCurrent => IsCurrent ? "true" : null;
}

/// <summary>Dữ liệu danh sách Sự kiện theo tham số trên URL (thiết kế Phase 6 mục 4).</summary>
public sealed record EventListPageView(
    EventListQuery Query,
    string? Lead,
    string? EmptyMessage,
    string UpcomingUrl,
    string PastUrl,
    string? AllTypesUrl,
    IReadOnlyList<FilterLink> Types,
    IReadOnlyList<EventCardView> Cards,
    PagerView? Pager,
    string? ContactUrl)
{
    private const int _pageSize = 9;

    // Mã loại dựng từ tên tiếng Việt để giống nhau ở hai ngôn ngữ.
    private const string _codeCulture = "vi-VN";

    public static EventListPageView Create(
        EventListPage page,
        SiteContext site,
        IQueryCollection request,
        DateTimeOffset now,
        string pageLabel,
        IReadOnlyDictionary<int, BookingPhase>? phases = null)
    {
        string culture = site.Culture;
        string baseUrl = page.Url(culture);
        List<EventPage> events = [.. ContentViews.Events(site)];
        List<(string Code, string Name)> types =
        [
            .. events.Select(item => item.EventType).OfType<EventType>()
                .Where(type => type.IsPublished(culture) && Code(type) is not null)
                .Select(type => (Code: Code(type)!, Name: ContentViews.FirstText(type.DisplayName) ?? type.Name(culture)))
                .DistinctBy(type => type.Code)
                .OrderBy(type => type.Name, StringComparer.CurrentCulture),
        ];
        bool filterable = types.Count >= 2;
        EventListQuery query = EventListQuery.Parse(
            request["tab"].FirstOrDefault(),
            request["type"].FirstOrDefault(),
            request["page"].FirstOrDefault(),
            filterable ? [.. types.Select(type => type.Code)] : []);

        Dictionary<int, EventPage> byId = events.ToDictionary(item => item.Id);
        List<EventFacts> facts =
        [
            .. events.Select(item => new EventFacts(
                item.Id,
                EventRules.Local(item.StartAt),
                EventRules.Local(item.EndAt),
                item.EventType is EventType type ? Code(type) : null)),
        ];
        IReadOnlyList<EventFacts> matched = EventList.Filter(facts, query, now);
        Paged<EventFacts> paged = Paged<EventFacts>.Slice(matched, query.Page, _pageSize);

        return new EventListPageView(
            query,
            // Lời dẫn nói về sự kiện sắp diễn ra nên không hiện ở tab Đã tổ chức.
            query.Past ? null : ContentViews.FirstText(page.Lead),
            ContentViews.FirstText(page.EmptyMessage),
            (query with { Past = false }).Url(baseUrl),
            (query with { Past = true }).Url(baseUrl),
            filterable ? (query with { Type = null }).Url(baseUrl) : null,
            filterable
                // Loại không có sự kiện nào ở tab này thì ẩn, trừ loại đang chọn.
                ? [.. types
                    .Where(type => query.Type == type.Code
                        || EventList.Filter(facts, query with { Type = type.Code }, now).Count > 0)
                    .Select(type => new FilterLink(
                        type.Name,
                        (query with { Type = type.Code }).Url(baseUrl),
                        query.Type == type.Code))]
                : [],
            [.. paged.Items
                .Select(item => EventPageViewFactory.ToCard(byId[item.Id], culture, now, phases))
                .OfType<EventCardView>()],
            PagerView.From(paged, number => query.Url(baseUrl, number), pageLabel),
            site.Contact?.Url);
    }

    private static string? Code(EventType type) => SearchText.Slug(type.Name(_codeCulture));
}
