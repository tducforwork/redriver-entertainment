using RedRiver.Entertainment.Core.Site;

namespace RedRiver.Entertainment.Core.News;

/// <summary>Bộ lọc trang Tin tức đọc từ URL; giá trị lạ bị bỏ. Theo redriverco.</summary>
public sealed record NewsQuery(string? Category, string? Search, int Page)
{
    public const int MaxSearchLength = 100;

    public bool HasFilter => Category is not null || Search is not null;

    public static NewsQuery Parse(string? category, string? search, string? page)
    {
        string text = search?.Trim() ?? string.Empty;
        if (text.Length > MaxSearchLength)
        {
            // Không cắt giữa cặp thay thế (emoji): Normalize ném lỗi với chuỗi Unicode không hợp lệ.
            int length = char.IsHighSurrogate(text[MaxSearchLength - 1]) ? MaxSearchLength - 1 : MaxSearchLength;
            text = text[..length];
        }

        return new NewsQuery(
            NewsList.CategoryCodes.Contains(category) ? category : null,
            text.Length == 0 ? null : text,
            QueryUrl.Page(page));
    }

    public string Url(string baseUrl, int page = 1) =>
        QueryUrl.Build(baseUrl, ("category", Category), ("q", Search), ("page", QueryUrl.PageValue(page)));
}
