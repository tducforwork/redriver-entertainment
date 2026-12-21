using RedRiver.Entertainment.Core.Events;
using RedRiver.Entertainment.Ticketing.Services;
using RedRiver.Entertainment.Web.Models;
using RedRiver.Entertainment.Web.Site;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Ticketing;

/// <summary>Đổi (ngôn ngữ, đoạn cuối đường dẫn) thành <see cref="EventRef"/>; chỉ trả sự kiện đang xuất bản và bán vé trên website.</summary>
public sealed class EventResolver(IPublishedContentQuery content)
{
    public const string Vietnamese = "vi-VN";
    public const string English = "en-US";

    public static string UmbracoCulture(string code) => code == "en" ? English : Vietnamese;

    public HomePage? Home() => content.ContentAtRoot().OfType<HomePage>().FirstOrDefault();

    public EventRef? Resolve(string code, string slug)
    {
        string culture = UmbracoCulture(code);
        EventPage? page = Home()?.Descendants<EventPage>(culture).FirstOrDefault(candidate =>
            SiteContextFactory.IsRoutable(candidate, culture)
            && string.Equals(candidate.Url(culture).TrimEnd('/').Split('/').LastOrDefault(), slug, StringComparison.Ordinal));
        return page is null ? null : For(page);
    }

    public EventRef? ByKey(Guid key) =>
        content.Content(key) is EventPage page ? For(page) : null;

    /// <summary>Null khi sự kiện không có giờ bắt đầu, chưa xuất bản hoặc không bán vé trên website.</summary>
    public static EventRef? For(EventPage page)
    {
        DateTimeOffset? start = EventRules.Local(page.StartAt);
        if (start is null
            || !EventRules.IsWebsiteMode(page.TicketMode)
            || !page.IsPublished(Vietnamese) && !page.IsPublished(English))
        {
            return null;
        }

        return new EventRef(
            page.Key,
            start.Value,
            EventRules.Local(page.EndAt),
            page.Name(Vietnamese) ?? string.Empty,
            page.Name(English) ?? page.Name(Vietnamese) ?? string.Empty);
    }

    /// <summary>Đường dẫn trang sự kiện ở ngôn ngữ đã chọn, hoặc null.</summary>
    public string? EventUrl(Guid key, string code) =>
        content.Content(key) is EventPage page && SiteContextFactory.IsRoutable(page, UmbracoCulture(code)) ? page.Url(UmbracoCulture(code)) : null;
}
