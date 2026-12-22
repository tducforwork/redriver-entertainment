namespace RedRiver.Entertainment.Web.Site.Seo;

/// <summary>Mục cấu hình <c>Seo</c>. Địa chỉ gốc công khai dùng cho canonical, hreflang, sitemap và ảnh chia sẻ.</summary>
public sealed class SeoOptions
{
    public const string Section = "Seo";

    /// <summary>
    /// Ví dụ <c>https://redriver-entertainment.com.vn</c> (DL-09 chưa xác nhận nên không cứng trong mã). Trống thì bỏ
    /// canonical, hreflang và thẻ địa chỉ tuyệt đối; không suy ra từ Host của yêu cầu.
    /// </summary>
    public string? PublicBaseUrl { get; set; }
}
