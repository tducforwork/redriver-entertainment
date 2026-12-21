namespace RedRiver.Entertainment.Core.Site.Seo;

/// <summary>Dựng địa chỉ tuyệt đối từ địa chỉ gốc cấu hình (không suy ra từ Host của yêu cầu, tránh sai sau proxy).</summary>
public static class SeoUrls
{
    /// <summary>Địa chỉ gốc hợp lệ (http/https, không đường dẫn, không "/" cuối) hoặc null.</summary>
    public static string? CleanBase(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)
            || !Uri.TryCreate(value.Trim(), UriKind.Absolute, out Uri? uri)
            || (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp)
            || uri.PathAndQuery.Length > 1)
        {
            return null;
        }

        return uri.GetLeftPart(UriPartial.Authority);
    }

    /// <summary>Ghép địa chỉ gốc với đường dẫn tương đối; đường dẫn đã tuyệt đối thì giữ nguyên. Null khi thiếu gốc.</summary>
    public static string? Absolute(string? baseUrl, string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        if (Uri.TryCreate(path, UriKind.Absolute, out Uri? absolute)
            && (absolute.Scheme == Uri.UriSchemeHttps || absolute.Scheme == Uri.UriSchemeHttp))
        {
            return absolute.ToString();
        }

        string? root = CleanBase(baseUrl);
        return root is null ? null : root + (path[0] == '/' ? path : "/" + path);
    }
}
