namespace RedRiver.Entertainment.Core.Site;

/// <summary>
/// Giá trị <c>Cache-Control</c> cho tài nguyên tĩnh dưới <c>/assets/</c>. URL có tham số phiên bản (<c>?v=</c>, do
/// <c>asp-append-version</c> thêm) đổi khi nội dung đổi nên giữ một năm; font hiếm đổi giữ 30 ngày; còn lại (logo, ảnh tĩnh
/// không gắn phiên bản) giữ một ngày để thay tệp vẫn có hiệu lực nhanh. Trang, back office và media (ImageSharp tự quản) giữ nguyên.
/// </summary>
public static class StaticCache
{
    public static string? ControlFor(string path, bool versioned)
    {
        if (!path.StartsWith("/assets/", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        if (versioned)
        {
            return "public, max-age=31536000, immutable";
        }

        bool font = path.EndsWith(".ttf", StringComparison.OrdinalIgnoreCase)
            || path.EndsWith(".woff2", StringComparison.OrdinalIgnoreCase)
            || path.EndsWith(".woff", StringComparison.OrdinalIgnoreCase);
        return font ? "public, max-age=2592000" : "public, max-age=86400";
    }
}
