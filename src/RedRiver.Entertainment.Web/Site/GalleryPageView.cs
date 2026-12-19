using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site;

public sealed record AlbumTileView(string Title, string Url, DateTime Date, ImageView? Cover, string? EventName);

/// <summary>Danh sách album, ngày mới nhất trước (thiết kế Phase 6 mục 6).</summary>
public sealed record GalleryPageView(string? Lead, IReadOnlyList<AlbumTileView> Albums, string? EventsUrl)
{
    public static GalleryPageView Create(GalleryPage page, SiteContext site)
    {
        string culture = site.Culture;
        return new GalleryPageView(
            ContentViews.FirstText(page.Lead),
            [.. page.Children().OfType<AlbumPage>()
                .Where(album => SiteContextFactory.IsRoutable(album, culture))
                .OrderByDescending(album => album.AlbumDate)
                .ThenBy(album => album.Name(culture), StringComparer.CurrentCulture)
                .Select(album => new AlbumTileView(
                    album.Name(culture),
                    album.Url(culture),
                    album.AlbumDate,
                    ImageView.From(album.CoverImage, 768),
                    album.RelatedEvent is { } related && SiteContextFactory.IsRoutable(related, culture)
                        ? related.Name(culture)
                        : null))],
            ContentViews.SectionUrl<EventListPage>(site));
    }
}

/// <summary>Một album: ngày, sự kiện liên quan và lưới ảnh.</summary>
public sealed record AlbumPageView(
    DateTime Date,
    RelatedLink? Event,
    IReadOnlyList<GalleryItemView> Items,
    string? GalleryUrl)
{
    public static AlbumPageView Create(AlbumPage page, SiteContext site)
    {
        string culture = site.Culture;
        IPublishedContent? related = page.RelatedEvent;
        return new AlbumPageView(
            page.AlbumDate,
            related is not null && SiteContextFactory.IsRoutable(related, culture)
                ? new RelatedLink(related.Name(culture), related.Url(culture))
                : null,
            ContentViews.Gallery(page.Gallery),
            ContentViews.SectionUrl<GalleryPage>(site));
    }
}
