using RedRiver.Entertainment.Web.Models;

namespace RedRiver.Entertainment.Web.Site;

/// <summary>Dữ liệu trang tổng quan Không gian &amp; Dịch vụ.</summary>
public sealed record SpacesPageView(
    BannerView Banner,
    string? Lead,
    IReadOnlyList<LinkTileView> Spaces,
    IReadOnlyList<ServiceView> Services,
    CtaView? Cta);

public static class SpacesPageViewFactory
{
    public static SpacesPageView Create(SpacesPage page, SiteContext site, string ctaTitle, string ctaLabel) =>
        new(
            BannerView.For(page, site),
            ContentViews.FirstText(page.Lead),
            ContentViews.SpaceTiles(site),
            ContentViews.Services(page.Services),
            ContentViews.Cta(page, site, ctaTitle, ctaLabel));
}
