using RedRiver.Entertainment.Core.Events;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Strings;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site;

/// <summary>Dữ liệu trang không gian; phần rỗng thì view không dựng (thiết kế Phase 5 mục 6).</summary>
public sealed record SpacePageView(
    BannerView Banner,
    string? Summary,
    IHtmlEncodedString? Description,
    IReadOnlyList<string> EventTypes,
    IReadOnlyList<FactView> Specs,
    IReadOnlyList<ServiceView> Amenities,
    IReadOnlyList<GalleryItemView> Gallery,
    IReadOnlyList<EventCardView> Held,
    IReadOnlyList<FaqView> Faq,
    IReadOnlyList<LinkTileView> Others,
    CtaView? Cta);

public static class SpacePageViewFactory
{
    public static SpacePageView Create(
        SpacePage page,
        SiteContext site,
        DateTimeOffset now,
        string ctaTitle,
        string ctaLabel,
        IReadOnlyDictionary<int, BookingPhase>? phases = null)
    {
        string culture = site.Culture;
        string? slug = page.Url(culture).TrimEnd('/').Split('/').LastOrDefault();
        IEnumerable<EventPage> here = ContentViews.Events(site).Where(item => item.Venue?.Id == page.Id);

        return new SpacePageView(
            BannerView.For(page, site),
            ContentViews.FirstText(page.Summary),
            ContentViews.NonEmpty(page.Description),
            ContentViews.EventTypeNames(page.EventTypes, culture),
            ContentViews.Facts(page.Specs),
            ContentViews.Services(page.Amenities),
            ContentViews.Gallery(page.Gallery),
            [.. EventRules.Held(
                    here,
                    item => EventRules.Local(item.StartAt),
                    item => EventRules.Local(item.EndAt),
                    now)
                .Select(item => EventPageViewFactory.ToCard(item, culture, now, phases))
                .OfType<EventCardView>()],
            ContentViews.Faq(page.Faq),
            [.. ContentViews.SpaceTiles(site).Where(tile => tile.Url != page.Url(culture))],
            ContentViews.Cta(page, site, ctaTitle, ctaLabel, slug));
    }
}
