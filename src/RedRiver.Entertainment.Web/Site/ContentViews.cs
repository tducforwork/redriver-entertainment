using RedRiver.Entertainment.Core.Content;
using RedRiver.Entertainment.Core.Site;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Strings;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site;

/// <summary>Dựng phần dùng chung của các trang từ nội dung đã xuất bản (thiết kế Phase 5 mục 3).</summary>
public static class ContentViews
{
    /// <summary>Đường dẫn trang mục của Trang chủ; null khi chưa truy cập được.</summary>
    public static string? SectionUrl<T>(SiteContext site)
        where T : class, IPublishedContent =>
        Section<T>(site) is { } page && SiteContextFactory.IsRoutable(page, site.Culture)
            ? page.Url(site.Culture)
            : null;

    public static IReadOnlyList<EventPage> Events(SiteContext site) =>
        Routable<EventPage>(Section<EventListPage>(site), site.Culture);

    public static IReadOnlyList<ArticlePage> Articles(SiteContext site) =>
        Routable<ArticlePage>(Section<NewsListPage>(site), site.Culture);

    public static IReadOnlyList<LinkTileView> SpaceTiles(SiteContext site, int width = 768) =>
        [.. Routable<SpacePage>(Section<SpacesPage>(site), site.Culture).Select(space => new LinkTileView(
            space.Name(site.Culture),
            space.Url(site.Culture),
            FirstText(space.Summary),
            ImageView.From(space.TileImage ?? space.HeroImage, width, options: ImageView.WebP)))];

    /// <summary>Không gian kèm thông số, cho trang tổng quan Không gian &amp; Dịch vụ.</summary>
    public static IReadOnlyList<SpaceCardView> SpaceCards(SiteContext site, int width) =>
        [.. Routable<SpacePage>(Section<SpacesPage>(site), site.Culture).Select(space => new SpaceCardView(
            space.Name(site.Culture),
            space.Url(site.Culture),
            FirstText(space.Summary),
            ImageView.From(space.TileImage ?? space.HeroImage, width, options: ImageView.WebP),
            Facts(space.Specs)))];

    /// <summary>Bài viết hoặc album được chọn vào một section; null khi chưa truy cập được.</summary>
    public static NewsCardView? Story(IPublishedContent item, string culture)
    {
        if (!SiteContextFactory.IsRoutable(item, culture))
        {
            return null;
        }

        return item switch
        {
            ArticlePage article => new NewsCardView(
                article.Name(culture),
                article.Url(culture),
                article.PublishedOn,
                FirstText(article.Summary) ?? string.Empty,
                ImageView.From(article.CoverImage, 768)),
            AlbumPage album => new NewsCardView(
                album.Name(culture),
                album.Url(culture),
                album.AlbumDate,
                string.Empty,
                ImageView.From(album.CoverImage, 768),
                IsAlbum: true),
            _ => null,
        };
    }

    public static IReadOnlyList<NewsCardView> Stories(IEnumerable<IPublishedContent>? items, string culture) =>
        [.. (items ?? []).Select(item => Story(item, culture)).OfType<NewsCardView>()];

    /// <summary>Tên hiển thị của loại sự kiện theo ngôn ngữ; trống thì lấy tên mục.</summary>
    public static IReadOnlyList<string> EventTypeNames(IEnumerable<IPublishedContent>? items, string culture) =>
        [.. (items ?? []).OfType<EventType>()
            .Where(type => type.IsPublished(culture))
            .Select(type => FirstText(type.DisplayName) ?? type.Name(culture))];

    public static IReadOnlyList<PartnerView> Partners(IEnumerable<IPublishedContent>? items, string culture) =>
        [.. (items ?? []).OfType<Partner>()
            .Where(partner => partner.IsPublished(culture) && partner.PublishAllowed)
            .Select(partner => ImageView.From(partner.Logo, 320, partner.Name(culture)) is { } logo
                ? new PartnerView(partner.Name(culture), logo, WebLinks.Http(partner.Link))
                : null)
            .OfType<PartnerView>()];

    public static IReadOnlyList<FactView> Facts(BlockListModel? blocks) =>
        [.. SectionRules.Facts(Elements(blocks).Select(element => element switch
            {
                BlockStat stat => (stat.Label, stat.Value),
                BlockSpec spec => (spec.Label, spec.Value),
                _ => ((string?)null, (string?)null),
            }))
            .Select(fact => new FactView(fact.Label, fact.Value))];

    public static IReadOnlyList<ServiceView> Services(BlockListModel? blocks, int width = 768, string? options = null) =>
        [.. Elements(blocks).OfType<BlockServiceCard>()
            .Where(card => !string.IsNullOrWhiteSpace(card.Title))
            .Select(card => new ServiceView(
                card.Title!,
                FirstText(card.Text),
                ImageView.From(card.Image, width, options: options)))];

    public static IReadOnlyList<GalleryItemView> Gallery(BlockListModel? blocks) =>
        [.. Elements(blocks).Select(ToGalleryItem).OfType<GalleryItemView>()];

    public static IReadOnlyList<FaqView> Faq(BlockListModel? blocks) =>
        [.. Elements(blocks).OfType<BlockFaq>()
            .Where(faq => !string.IsNullOrWhiteSpace(faq.Question))
            .Select(faq => new FaqView(faq.Question!, NonEmpty(faq.Answer)))];

    /// <summary>Khối mời liên hệ cuối trang; null khi chưa có trang Liên hệ.</summary>
    public static CtaView? Cta(
        ICompCta page,
        SiteContext site,
        string fallbackTitle,
        string fallbackLabel,
        string? fallbackTopic = null)
    {
        if (site.Contact is null)
        {
            return null;
        }

        string url = ContactLinks.Build(
            site.Contact.Url,
            ContactLinks.NeedCode(page.CtaNeed),
            ContactLinks.Topic(page.CtaTopic, fallbackTopic));
        return new CtaView(
            FirstText(page.CtaTitle) ?? fallbackTitle,
            FirstText(page.CtaText),
            FirstText(page.CtaLabel) ?? fallbackLabel,
            url,
            ImageView.From(page.CtaImage, 1600));
    }

    public static string? FirstText(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public static IHtmlEncodedString? NonEmpty(IHtmlEncodedString? value) =>
        string.IsNullOrWhiteSpace(value?.ToHtmlString()) ? null : value;

    private static IEnumerable<IPublishedElement> Elements(BlockListModel? blocks) =>
        (blocks ?? Enumerable.Empty<BlockListItem>()).Select(block => block.Content);

    private static IPublishedContent? Section<T>(SiteContext site)
        where T : class, IPublishedContent =>
        site.Home?.Children().OfType<T>().FirstOrDefault();

    private static IReadOnlyList<T> Routable<T>(IPublishedContent? parent, string culture)
        where T : class, IPublishedContent =>
        parent is null
            ? []
            : [.. parent.Children().OfType<T>().Where(page => SiteContextFactory.IsRoutable(page, culture))];

    private static GalleryItemView? ToGalleryItem(IPublishedElement block)
    {
        if (block is BlockGalleryItem photo)
        {
            // Chú thích hiện thành chữ dưới ảnh; alt là phần mô tả riêng của ảnh, không lặp lại chú thích.
            string caption = photo.Caption ?? string.Empty;
            return ImageView.From(photo.Image, 1600, options: ImageView.WebP) is { } image
                ? new GalleryItemView(image, caption, null)
                : null;
        }

        return block is BlockVideo video && WebLinks.YouTubeId(video.YoutubeUrl) is not null
            ? new GalleryItemView(ImageView.From(video.Poster, 768), video.Title ?? string.Empty, video.YoutubeUrl)
            : null;
    }
}
