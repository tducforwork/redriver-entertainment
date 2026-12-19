using System.Globalization;

namespace RedRiver.Entertainment.Core.Site;

/// <summary>Đọc và ghi tham số lọc trên URL.</summary>
public static class QueryUrl
{
    public static string Build(string baseUrl, params (string Key, string? Value)[] pairs)
    {
        string query = string.Join('&', pairs
            .Where(pair => !string.IsNullOrEmpty(pair.Value))
            .Select(pair => $"{pair.Key}={Uri.EscapeDataString(pair.Value!)}"));
        return query.Length == 0 ? baseUrl : $"{baseUrl}?{query}";
    }

    private static readonly string[] _listKeys = ["tab", "type", "category", "q", "page"];

    /// <summary>Phần truy vấn giữ lại khi đổi ngôn ngữ: chỉ tham số lọc của các trang danh sách.</summary>
    public static string Keep(IEnumerable<KeyValuePair<string, string>> request) =>
        Build(string.Empty, [.. request
            .Where(pair => _listKeys.Contains(pair.Key))
            .Select(pair => (pair.Key, (string?)pair.Value))]);

    /// <summary>Số trang dương; giá trị khác là trang 1.</summary>
    public static int Page(string? value) =>
        int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int number) && number > 0 ? number : 1;

    /// <summary>Giá trị tham số trang: trang 1 không ghi vào URL.</summary>
    public static string? PageValue(int page) => page > 1 ? page.ToString(CultureInfo.InvariantCulture) : null;
}
