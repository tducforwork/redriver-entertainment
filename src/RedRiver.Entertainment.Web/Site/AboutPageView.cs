using RedRiver.Entertainment.Core.Site;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Strings;

namespace RedRiver.Entertainment.Web.Site;

/// <summary>Dữ liệu trang Giới thiệu; phần rỗng thì view không dựng.</summary>
public sealed record AboutPageView(
    BannerView Banner,
    IHtmlEncodedString? Positioning,
    string? GroupUrl,
    IReadOnlyList<string> EventTypes,
    IHtmlEncodedString? Capability,
    IReadOnlyList<FactView> Stats,
    IReadOnlyList<NewsCardView> Featured,
    string? GalleryUrl,
    IReadOnlyList<PartnerView> Partners,
    CtaView? Cta);

public static class AboutPageViewFactory
{
    public static AboutPageView Create(AboutPage page, SiteContext site, string ctaTitle, string ctaLabel) =>
        new(
            BannerView.For(page, site),
            ContentViews.NonEmpty(page.Positioning),
            WebLinks.Http(site.Settings?.GroupUrl),
            ContentViews.EventTypeNames(page.EventTypes, site.Culture),
            ContentViews.NonEmpty(page.Capability),
            ContentViews.Facts(page.Stats),
            ContentViews.Stories(page.FeaturedItems, site.Culture),
            ContentViews.SectionUrl<GalleryPage>(site),
            ContentViews.Partners(page.Partners, site.Culture),
            ContentViews.Cta(page, site, ctaTitle, ctaLabel));
}
