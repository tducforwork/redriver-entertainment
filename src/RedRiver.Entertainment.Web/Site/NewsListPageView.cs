using RedRiver.Entertainment.Core.News;
using RedRiver.Entertainment.Core.Site;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site;

/// <summary>Phần dùng chung của danh sách tin và bài viết.</summary>
public static class ArticleViews
{
    public static ArticleFacts Facts(ArticlePage article, string culture) => new(
        article.Id,
        article.Name(culture),
        article.PublishedOn,
        NewsList.CategoryCode(article.Category),
        article.RelatedEvent?.Id,
        article.RelatedSpace?.Id);

    /// <summary>Khóa Dictionary của tên nhóm; null khi bài chưa có nhóm.</summary>
    public static string? CategoryKey(string? code) =>
        code is null ? null : $"News.Category.{char.ToUpperInvariant(code[0])}{code[1..]}";
}

/// <summary>Dữ liệu trang Tin tức theo tham số trên URL (thiết kế Phase 6 mục 5.1).</summary>
public sealed record NewsListPageView(
    NewsQuery Query,
    string BaseUrl,
    string? Lead,
    NewsCardView? Featured,
    IReadOnlyList<FilterLink> Categories,
    IReadOnlyList<NewsCardView> Latest,
    IReadOnlyList<NewsCardView> Cards,
    PagerView? Pager,
    bool SearchDown,
    bool HasArticles)
{
    private const int _pageSize = 9;

    public static NewsListPageView Create(
        NewsListPage page,
        SiteContext site,
        IQueryCollection request,
        NewsSearch search,
        Func<string, string> label)
    {
        string culture = site.Culture;
        string baseUrl = page.Url(culture);
        NewsQuery query = NewsQuery.Parse(
            request["category"].FirstOrDefault(),
            request["q"].FirstOrDefault(),
            request["page"].FirstOrDefault());

        Dictionary<int, ArticlePage> byId = ContentViews.Articles(site).ToDictionary(article => article.Id);
        List<ArticleFacts> facts = [.. byId.Values.Select(article => ArticleViews.Facts(article, culture))];
        IReadOnlySet<int>? hits = query.Search is null ? null : search.Find(query.Search, culture);
        bool searchDown = query.Search is not null && hits is null;

        ArticleFacts? featured = query.HasFilter ? null : NewsList.Featured(facts, page.FeaturedArticle?.Id);
        // Bài nổi bật rời lưới ở mọi trang không lọc để không lặp và không làm lệch phân trang.
        IReadOnlyList<ArticleFacts> matched = searchDown
            ? []
            : NewsList.Filter(facts.Where(article => article.Id != featured?.Id), query, hits);
        Paged<ArticleFacts> paged = Paged<ArticleFacts>.Slice(matched, query.Page, _pageSize);
        if (paged.Page > 1)
        {
            featured = null;
        }

        NewsCardView? Card(ArticleFacts item) => ContentViews.Story(byId[item.Id], culture) is { } card
            ? card with { Category = ArticleViews.CategoryKey(item.Category) is { } key ? label(key) : null }
            : null;
        List<NewsCardView> cards = [.. paged.Items.Select(Card).OfType<NewsCardView>()];

        // Cạnh bài nổi bật đặt hai hoặc ba bài mới nhất, chọn số để lưới ba cột bên dưới đầy hàng khi có thể.
        int beside = featured is null ? 0 : cards.Count % 3 == 2 ? 2 : Math.Min(3, cards.Count);

        return new NewsListPageView(
            query,
            baseUrl,
            ContentViews.FirstText(page.Lead),
            featured is null ? null : Card(featured),
            [
                new FilterLink(label("News.All"), (query with { Category = null }).Url(baseUrl), query.Category is null),
                // Nhóm chưa có bài nào thì ẩn, trừ nhóm đang chọn.
                .. NewsList.CategoryCodes
                    .Where(code => query.Category == code || facts.Any(article => article.Category == code))
                    .Select(code => new FilterLink(
                        label(ArticleViews.CategoryKey(code)!),
                        (query with { Category = code }).Url(baseUrl),
                        query.Category == code)),
            ],
            cards[..beside],
            cards[beside..],
            PagerView.From(paged, number => query.Url(baseUrl, number), label("Pager.Label")),
            searchDown,
            facts.Count > 0);
    }
}
