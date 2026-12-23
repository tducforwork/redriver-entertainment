using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site;

public sealed record AlbumTileView(
    string Title,
    string Url,
    DateTime Date,
    ImageView? Cover,
    string? Lead,
    int Count);

/// <summary>Danh sách album, ngày mới nhất trước (thiết kế Phase 6 mục 6).</summary>
public sealed record GalleryPageView(string? Lead, IReadOnlyList<AlbumTileView> Albums, string? EventsUrl)
{
    public static GalleryPageView Create(GalleryPage page, SiteContext site)
    {
        string culture = site.Culture;
        return new GalleryPageView(
            ContentViews.FirstText(page.Lead),
            [.. Newest(page, culture).Select(album => Tile(album, culture))],
            ContentViews.SectionUrl<EventListPage>(site));
    }

    internal static IEnumerable<AlbumPage> Newest(GalleryPage page, string culture) =>
        page.Children().OfType<AlbumPage>()
            .Where(album => SiteContextFactory.IsRoutable(album, culture))
            .OrderByDescending(album => album.AlbumDate)
            .ThenBy(album => album.Name(culture), StringComparer.CurrentCulture);

    internal static AlbumTileView Tile(AlbumPage album, string culture) => new(
        album.Name(culture),
        album.Url(culture),
        album.AlbumDate,
        ImageView.From(album.CoverImage, 1200, options: ImageView.WebP),
        ContentViews.FirstText(album.Lead),
        album.Gallery?.Count ?? 0);
}

/// <summary>Một album: ngày, đoạn mô tả, sự kiện liên quan, lưới ảnh và ba album mới nhất khác.</summary>
public sealed record AlbumPageView(
    string? Lead,
    DateTime Date,
    RelatedLink? Event,
    IReadOnlyList<GalleryItemView> Items,
    IReadOnlyList<AlbumTileView> Others,
    string? GalleryUrl)
{
    public static AlbumPageView Create(AlbumPage page, SiteContext site)
    {
        string culture = site.Culture;
        IPublishedContent? related = page.RelatedEvent;
        return new AlbumPageView(
            ContentViews.FirstText(page.Lead),
            page.AlbumDate,
            related is not null && SiteContextFactory.IsRoutable(related, culture)
                ? new RelatedLink(related.Name(culture), related.Url(culture))
                : null,
            ContentViews.Gallery(page.Gallery),
            page.Parent() is GalleryPage gallery
                ? [.. GalleryPageView.Newest(gallery, culture)
                    .Where(album => album.Id != page.Id)
                    .Take(3)
                    .Select(album => GalleryPageView.Tile(album, culture))]
                : [],
            ContentViews.SectionUrl<GalleryPage>(site));
    }
}
