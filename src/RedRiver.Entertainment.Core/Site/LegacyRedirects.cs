namespace RedRiver.Entertainment.Core.Site;

/// <summary>Kết quả tra một đường dẫn của website cũ.</summary>
public enum LegacyRedirectKind
{
    NotMatched,
    Moved,
    Gone,
}

public readonly record struct LegacyRedirect(LegacyRedirectKind Kind, string? Location)
{
    public static LegacyRedirect NotMatched { get; } = new(LegacyRedirectKind.NotMatched, null);

    public static LegacyRedirect Gone { get; } = new(LegacyRedirectKind.Gone, null);

    public static LegacyRedirect MovedTo(string location) => new(LegacyRedirectKind.Moved, location);
}

/// <summary>
/// Bảng chuyển URL website cũ (chỉ có tiếng Việt) sang website mới, theo
/// docs/phase-0/chuyen-url-va-du-lieu-cho.md. Hàm thuần: không đọc đồng hồ, không Umbraco.
/// So khớp không phân biệt hoa/thường, bỏ dấu "/" cuối; chuỗi truy vấn do nơi gọi bỏ (không đưa vào đây).
/// </summary>
public static class LegacyRedirects
{
    private static readonly Dictionary<string, string> _moves = new(StringComparer.OrdinalIgnoreCase)
    {
        ["/"] = "/vi/",
        ["/intro/gioi-thieu.introduce"] = "/vi/about",
        ["/intro/dich-vu.services"] = "/vi/spaces",
        ["/intro/tin-tuc.news"] = "/vi/news",
        ["/intro/dat-ve.ticket"] = "/vi/events",
        ["/intro/lien-he.contact_company"] = "/vi/contact",
        ["/page/lien-he.contact_company"] = "/vi/contact",
        ["/page/dat-ve.ticket"] = "/vi/events",
        ["/term-and-condition"] = "/vi/terms",
        ["/new/tin-tuc.news"] = "/vi/news",
        ["/article/khong-gian-quay-bar-iem-nhan-soi-ong-trong-moi-su-kien"] = "/vi/spaces/bar",
        ["/article/at-phong-to-chuc-tiec-ruou-trai-nghiem-ang-cap-sang-trong-"] = "/vi/spaces/vip-rooms",
        ["/article/tiec-sinh-nhat-thuong-luu-ang-cap-sang-trong-va-ay-cam-hung"] = "/vi/news",
        ["/article/am-cuoi-hoanh-trang-vua-qua-khoanh-khac-yeu-thuong-ang-nho"] = "/vi/news",
        ["/article/le-hoi-hoanh-trang-vua-qua-khoanh-khac-bung-no-ang-nho"] = "/vi/news",
        ["/article/cai-tao-san-khau-nang-cap-trai-nghiem-su-kien"] = "/vi/news",
        ["/article/tiec-cuoi-sang-trong-khi-tinh-yeu-thang-hoa-trong-khong-gian-hoan-hao"] = "/vi/news",
        ["/article/tu-do-e-cu-nhac-cung-tao-nen-playlist-inh-nhat-cho-em-hoi-"] = "/vi/news",
    };

    private static readonly string[] _gones = ["/login"];

    public static LegacyRedirect Resolve(string? path)
    {
        if (string.IsNullOrEmpty(path) || path[0] != '/')
        {
            return LegacyRedirect.NotMatched;
        }

        string key = path.Length > 1 ? path.TrimEnd('/') : path;
        if (key.Length == 0)
        {
            key = "/";
        }

        if (_gones.Contains(key, StringComparer.OrdinalIgnoreCase))
        {
            return LegacyRedirect.Gone;
        }

        return _moves.TryGetValue(key, out string? location)
            ? LegacyRedirect.MovedTo(location)
            : LegacyRedirect.NotMatched;
    }
}
