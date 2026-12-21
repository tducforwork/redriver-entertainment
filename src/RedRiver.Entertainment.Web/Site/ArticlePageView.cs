using RedRiver.Entertainment.Core.News;
using RedRiver.Entertainment.Core.Site;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site;

public sealed record RelatedLink(string Title, string Url);

/// <summary>Dữ liệu trang bài viết (thiết kế Phase 6 mục 5.2).</summary>
public sealed record ArticlePageView(
    string Title,
    string? CategoryKey,
    string? Summary,
    DateTime Date,
    ImageView? Cover,
    Outline Body,
    IReadOnlyList<GalleryItemView> Images,
    RelatedLink? Event,
    RelatedLink? Space,
    IReadOnlyList<NewsCardView> Related,
    string ShareUrl)
{
    private const int _related = 3;

    public static ArticlePageView Create(ArticlePage page, SiteContext site)
    {
        string culture = site.Culture;
        List<ArticlePage> siblings = [.. ContentViews.Articles(site)];
        Dictionary<int, ArticlePage> byId = siblings.ToDictionary(article => article.Id);

        return new ArticlePageView(
            page.Name(culture),
            ArticleViews.CategoryKey(NewsList.CategoryCode(page.Category)),
            ContentViews.FirstText(page.Summary),
            page.PublishedOn,
            ImageView.From(page.CoverImage, 1600),
            // "related" là id khối bài liên quan trên trang.
            ArticleOutline.Build(page.Body?.ToHtmlString(), ["main", "toc-title", "related"]),
            ContentViews.Gallery(page.Images),
            Link(page.RelatedEvent, culture),
            Link(page.RelatedSpace, culture),
            [.. NewsList.Related(
                    ArticleViews.Facts(page, culture),
                    siblings.Select(article => ArticleViews.Facts(article, culture)),
                    _related)
                .Select(item => ContentViews.Story(byId[item.Id], culture))
                .OfType<NewsCardView>()],
            page.Url(culture, UrlMode.Absolute));
    }

    private static RelatedLink? Link(IPublishedContent? page, string culture) =>
        page is not null && SiteContextFactory.IsRoutable(page, culture)
            ? new RelatedLink(page.Name(culture), page.Url(culture))
            : null;
}
