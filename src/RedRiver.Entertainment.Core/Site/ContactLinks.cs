using System.Text.RegularExpressions;

namespace RedRiver.Entertainment.Core.Site;

// Liên kết sang trang Liên hệ kèm nhu cầu và chủ đề, theo quy ước Phase 1; Phase 7 đọc hai tham số này.
public static partial class ContactLinks
{
    public static string Build(string contactUrl, string need, string? topic)
    {
        char separator = contactUrl.Contains('?', StringComparison.Ordinal) ? '&' : '?';
        string url = $"{contactUrl}{separator}need={Uri.EscapeDataString(need)}";
        return topic is { Length: <= 80 } && Slug().IsMatch(topic) ? $"{url}&topic={topic}" : url;
    }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex Slug();
}
