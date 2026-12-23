using RedRiver.Entertainment.Core.Site;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Strings;

namespace RedRiver.Entertainment.Web.Site;

/// <summary>Dữ liệu trang Giới thiệu; phần rỗng thì view không dựng.</summary>
public sealed record AboutPageView(
    BannerView Banner,
    IHtmlEncodedString? Positioning,
    IReadOnlyList<ImageView> Photos,
    string? GroupUrl,
    string? SpacesUrl,
    IReadOnlyList<ServiceView> Occasions,
    IReadOnlyList<string> EventTypes,
    IHtmlEncodedString? Capability,
    IReadOnlyList<FactView> Stats,
    IReadOnlyList<ServiceView> Strengths,
    IReadOnlyList<NewsCardView> Featured,
    string? GalleryUrl,
    IReadOnlyList<PartnerView> Partners,
    CtaView? Cta);

public static class AboutPageViewFactory
{
    private const int _maxPhotos = 2;

    public static AboutPageView Create(AboutPage page, SiteContext site, string ctaTitle, string ctaLabel) =>
        new(
            BannerView.For(page, site),
            ContentViews.NonEmpty(page.Positioning),
            [.. (page.IntroImages ?? [])
                .Select(media => ImageView.From(media, 1200, options: ImageView.WebP))
                .OfType<ImageView>()
                .Take(_maxPhotos)],
            WebLinks.Http(site.Settings?.GroupUrl),
            ContentViews.SectionUrl<SpacesPage>(site),
            ContentViews.Services(page.Occasions, 1600, ImageView.WebP),
            ContentViews.EventTypeNames(page.EventTypes, site.Culture),
            ContentViews.NonEmpty(page.Capability),
            ContentViews.Facts(page.Stats),
            ContentViews.Services(page.Strengths, options: ImageView.WebP),
            ContentViews.Stories(page.FeaturedItems, site.Culture),
            ContentViews.SectionUrl<GalleryPage>(site),
            ContentViews.Partners(page.Partners, site.Culture),
            ContentViews.Cta(page, site, ctaTitle, ctaLabel));
}
