namespace RedRiver.Entertainment.Web.Site.Seo;

/// <summary>Thông tin SEO riêng của một loại trang (sự kiện, bài viết), đặt vào yêu cầu để layout dựng ở thẻ head.</summary>
public sealed class SeoExtras
{
    private const string _key = "rre:seo-extras";

    public string? OgType { get; set; }

    public string? Image { get; set; }

    public List<string> JsonLd { get; } = [];

    public static SeoExtras Of(HttpContext context)
    {
        if (context.Items[_key] is SeoExtras existing)
        {
            return existing;
        }

        SeoExtras created = new();
        context.Items[_key] = created;
        return created;
    }
}
