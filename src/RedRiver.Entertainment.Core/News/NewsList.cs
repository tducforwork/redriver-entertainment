namespace RedRiver.Entertainment.Core.News;

public sealed record ArticleFacts(int Id, string Title, DateTime Date, string? Category, int? EventId, int? SpaceId);

/// <summary>Lọc, sắp và chọn bài (thiết kế Phase 6 mục 5). Theo redriverco.</summary>
public static class NewsList
{
    private static readonly Dictionary<string, string> _codes = new(StringComparer.Ordinal)
    {
        ["Hoạt động"] = "activities",
        ["Sự kiện đã tổ chức"] = "events",
        ["Kiến thức tổ chức sự kiện"] = "knowledge",
    };

    public static IReadOnlyList<string> CategoryCodes { get; } = [.. _codes.Values];

    public static string? CategoryCode(string? cmsValue) =>
        cmsValue is not null && _codes.TryGetValue(cmsValue, out string? code) ? code : null;

    /// <summary>hits là id Examine trả về; null nghĩa là không tìm chữ.</summary>
    public static IReadOnlyList<ArticleFacts> Filter(
        IEnumerable<ArticleFacts> articles,
        NewsQuery query,
        IReadOnlySet<int>? hits) =>
        [.. Sorted(articles.Where(article =>
            (query.Category is null || article.Category == query.Category)
            && (hits is null || hits.Contains(article.Id))))];

    /// <summary>Bài được chọn; không có trong danh sách thì bài mới nhất.</summary>
    public static ArticleFacts? Featured(IReadOnlyList<ArticleFacts> articles, int? chosenId) =>
        articles.FirstOrDefault(article => article.Id == chosenId) ?? Sorted(articles).FirstOrDefault();

    /// <summary>Cùng sự kiện hoặc không gian trước, rồi cùng nhóm; không lấy bài khác để lấp.</summary>
    public static IReadOnlyList<ArticleFacts> Related(ArticleFacts current, IEnumerable<ArticleFacts> all, int count)
    {
        int Rank(ArticleFacts other) =>
            (current.EventId is not null && other.EventId == current.EventId)
            || (current.SpaceId is not null && other.SpaceId == current.SpaceId) ? 0
            : current.Category is not null && other.Category == current.Category ? 1
            : 2;

        return [.. Sorted(all.Where(other => other.Id != current.Id && Rank(other) < 2)).OrderBy(Rank).Take(count)];
    }

    private static IEnumerable<ArticleFacts> Sorted(IEnumerable<ArticleFacts> articles) =>
        articles.OrderByDescending(article => article.Date).ThenBy(article => article.Title, StringComparer.Ordinal);
}
