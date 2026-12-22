using RedRiver.Entertainment.Core.Content;
using RedRiver.Entertainment.Core.Events;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Strings;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site;

/// <summary>Phần mở đầu: thương hiệu, ảnh hoặc video, sự kiện nổi bật.</summary>
public sealed record HeroView(
    string Title,
    string? Subtitle,
    ImageView? Image,
    ImageView? MobileImage,
    string? VideoUrl,
    EventCardView? Featured,
    DateTimeOffset? CountdownTo,
    string? EventListUrl);

public sealed record AboutTeaserView(
    IHtmlEncodedString? Text,
    ImageView? Image,
    IReadOnlyList<FactView> Stats,
    string? Url);

/// <summary>Tám section của Trang chủ (thiết kế Phase 5 mục 4); phần rỗng thì view không dựng.</summary>
public sealed record HomePageView(
    HeroView Hero,
    IReadOnlyList<EventCardView> Upcoming,
    AboutTeaserView? About,
    IReadOnlyList<LinkTileView> Spaces,
    string? SpacesUrl,
    IReadOnlyList<NewsCardView> Past,
    IReadOnlyList<PartnerView> Partners,
    IReadOnlyList<NewsCardView> News,
    string? NewsUrl,
    CtaView? Cta);

public static class HomePageViewFactory
{
    public static HomePageView Create(
        HomePage page,
        SiteContext site,
        DateTimeOffset now,
        string ctaTitle,
        string ctaLabel,
        IReadOnlyDictionary<int, BookingPhase>? phases = null)
    {
        string culture = site.Culture;
        IReadOnlyList<EventPage> events = ContentViews.Events(site);

        return new HomePageView(
            Hero(page, site, events, now, phases),
            [.. EventRules.Upcoming(events, Start, End, now)
                .Select(item => EventPageViewFactory.ToCard(item, culture, now, phases))
                .OfType<EventCardView>()],
            About(page, site),
            ContentViews.SpaceTiles(site),
            ContentViews.SectionUrl<SpacesPage>(site),
            [.. ContentViews.Stories(page.PastItems, culture).Take(3)],
            ContentViews.Partners(page.Partners, culture),
            News(page, site),
            ContentViews.SectionUrl<NewsListPage>(site),
            ContentViews.Cta(page, site, ctaTitle, ctaLabel));
    }

    private static DateTimeOffset? Start(EventPage page) => EventRules.Local(page.StartAt);

    private static DateTimeOffset? End(EventPage page) => EventRules.Local(page.EndAt);

    private static HeroView Hero(
        HomePage page,
        SiteContext site,
        IReadOnlyList<EventPage> events,
        DateTimeOffset now,
        IReadOnlyDictionary<int, BookingPhase>? phases)
    {
        EventPage? featured = EventRules.Featured(events, item => item.Featured, Start, End, now);
        EventCardView? card = featured is null ? null : EventPageViewFactory.ToCard(featured, site.Culture, now, phases);
        DateTimeOffset? countdown = featured is null
            ? null
            : EventPageViewFactory.Evaluate(featured, Start(featured), now)?.CountdownTo;

        return new HeroView(
            ContentViews.FirstText(page.BrandTitle) ?? site.Brand,
            ContentViews.FirstText(page.BrandSubtitle),
            ImageView.From(page.HeroImage, 1600),
            ImageView.From(page.HeroImageMobile, 768),
            page.HeroVideo?.MediaUrl(),
            card,
            countdown,
            ContentViews.SectionUrl<EventListPage>(site));
    }

    private static AboutTeaserView? About(HomePage page, SiteContext site)
    {
        IHtmlEncodedString? text = ContentViews.NonEmpty(page.AboutText);
        ImageView? image = ImageView.From(page.AboutImage, 768);
        IReadOnlyList<FactView> stats = ContentViews.Facts(page.Stats);
        return text is null && image is null && stats.Count == 0
            ? null
            : new AboutTeaserView(text, image, stats, ContentViews.SectionUrl<AboutPage>(site));
    }

    // Bài chọn tay; trống (hoặc bài đã chọn không còn truy cập được) thì lấy bài mới nhất.
    private static IReadOnlyList<NewsCardView> News(HomePage page, SiteContext site)
    {
        ArticlePage[] picked =
        [
            .. (page.NewsItems ?? []).OfType<ArticlePage>()
                .Where(article => SiteContextFactory.IsRoutable(article, site.Culture)),
        ];
        return ContentViews.Stories(
            SectionRules.PickedOrLatest(picked, ContentViews.Articles(site), article => article.PublishedOn, 3),
            site.Culture);
    }
}
