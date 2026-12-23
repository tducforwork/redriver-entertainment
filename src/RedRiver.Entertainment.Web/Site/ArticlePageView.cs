using RedRiver.Entertainment.Core.News;
using RedRiver.Entertainment.Core.Site;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site;

public sealed record RelatedLink(string Title, string Url, ImageView? Image = null);

/// <summary>Dữ liệu trang bài viết (thiết kế Phase 6 mục 5.2).</summary>
public sealed record ArticlePageView(
    string Title,
    string? Category,
    string? Summary,
    DateTime Date,
    ImageView? Cover,
    Outline Body,
    IReadOnlyList<GalleryItemView> Images,
    RelatedLink? Event,
    RelatedLink? Space,
    IReadOnlyList<NewsCardView> Related,
    IReadOnlyList<NewsCardView> Latest,
    string ShareUrl)
{
    private const int _related = 3;
    private const int _latest = 3;

    public static ArticlePageView Create(ArticlePage page, SiteContext site, Func<string, string> label)
    {
        string culture = site.Culture;
        List<ArticlePage> siblings = [.. ContentViews.Articles(site)];
        Dictionary<int, ArticlePage> byId = siblings.ToDictionary(article => article.Id);
        List<ArticleFacts> facts = [.. siblings.Select(article => ArticleViews.Facts(article, culture))];
        IReadOnlyList<ArticleFacts> related = NewsList.Related(ArticleViews.Facts(page, culture), facts, _related);

        string? Category(string? code) => ArticleViews.CategoryKey(code) is { } key ? label(key) : null;
        IReadOnlyList<NewsCardView> Cards(IEnumerable<ArticleFacts> items) =>
        [
            .. items
                .Select(item => ContentViews.Story(byId[item.Id], culture) is { } card
                    ? card with { Category = Category(item.Category) }
                    : null)
                .OfType<NewsCardView>(),
        ];

        return new ArticlePageView(
            page.Name(culture),
            Category(NewsList.CategoryCode(page.Category)),
            ContentViews.FirstText(page.Summary),
            page.PublishedOn,
            ImageView.From(page.CoverImage, 1600),
            // "related" là id khối bài liên quan trên trang.
            ArticleOutline.Build(page.Body?.ToHtmlString(), ["main", "toc-title", "related"]),
            ContentViews.Gallery(page.Images),
            Link(page.RelatedEvent, (page.RelatedEvent as EventPage)?.PosterImage, culture),
            Link(
                page.RelatedSpace,
                (page.RelatedSpace as SpacePage)?.TileImage ?? (page.RelatedSpace as SpacePage)?.HeroImage,
                culture),
            Cards(related),
            // Cột bên: bài mới nhất, bỏ bài đang đọc và các bài đã có ở khối bài liên quan.
            Cards(facts
                .Where(article => article.Id != page.Id && !related.Contains(article))
                .OrderByDescending(article => article.Date)
                .Take(_latest)),
            page.Url(culture, UrlMode.Absolute));
    }

    private static RelatedLink? Link(IPublishedContent? page, MediaWithCrops? image, string culture) =>
        page is not null && SiteContextFactory.IsRoutable(page, culture)
            ? new RelatedLink(
                page.Name(culture),
                page.Url(culture),
                ImageView.From(image, 768, options: ImageView.WebP))
            : null;
}
