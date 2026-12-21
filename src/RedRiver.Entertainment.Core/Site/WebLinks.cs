using System.Text.RegularExpressions;

namespace RedRiver.Entertainment.Core.Site;

// Liên kết nhập tay. Trả null khi không an toàn hoặc thiếu để view ẩn phần đó.
// Phone và YouTubeId theo SiteLinks của redriverco (commit d8fdd6e).
public static partial class WebLinks
{
    public static string? Http(string? url)
    {
        string? trimmed = url?.Trim();
        return Uri.TryCreate(trimmed, UriKind.Absolute, out Uri? uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            ? trimmed
            : null;
    }

    /// <summary>Đường dẫn của một địa chỉ cùng host (kể cả cổng), bỏ chuỗi truy vấn; khác host trả null.</summary>
    public static string? LocalPath(string? url, string host) =>
        Uri.TryCreate(url, UriKind.Absolute, out Uri? uri)
        && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
        && string.Equals(uri.Authority, host, StringComparison.OrdinalIgnoreCase)
            ? uri.AbsolutePath
            : null;

    public static string? Phone(string? number)
    {
        if (string.IsNullOrWhiteSpace(number))
        {
            return null;
        }

        string digits = new([.. number.Where(char.IsAsciiDigit)]);
        if (digits.Length == 0)
        {
            return null;
        }

        string prefix = number.TrimStart().StartsWith('+') ? "+" : string.Empty;
        return $"tel:{prefix}{digits}";
    }

    public static string? YouTubeId(string? url)
    {
        if (Http(url) is not { } web)
        {
            return null;
        }

        Uri uri = new(web);
        string[] segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
        string? id = uri.Host.ToLowerInvariant() switch
        {
            "youtu.be" => segments.FirstOrDefault(),
            "youtube.com" or "www.youtube.com" or "m.youtube.com" or "www.youtube-nocookie.com" =>
                segments is ["embed" or "shorts" or "live", var value] ? value : QueryValue(uri.Query, "v"),
            _ => null,
        };

        return id is not null && VideoId().IsMatch(id) ? id : null;
    }

    private static string? QueryValue(string query, string key) =>
        query.TrimStart('?')
            .Split('&')
            .Select(pair => pair.Split('=', 2))
            .Where(pair => pair.Length == 2 && pair[0] == key)
            .Select(pair => pair[1])
            .FirstOrDefault();

    [GeneratedRegex("^[A-Za-z0-9_-]{11}$")]
    private static partial Regex VideoId();
}
