using System.Text;

namespace RedRiver.Entertainment.Core.Site.Seo;

/// <summary>Nội dung robots.txt. Chỉ Production cho phép lập chỉ mục (<see cref="DeploymentPolicy"/>).</summary>
public static class RobotsTxt
{
    private static readonly string[] _blocked = ["/umbraco", "/quan-ly-ve", "/vi/booking/", "/en/booking/"];

    public static string Build(bool allowIndexing, string? publicBaseUrl)
    {
        if (!allowIndexing)
        {
            return "User-agent: *\nDisallow: /\n";
        }

        StringBuilder text = new("User-agent: *\n");
        foreach (string path in _blocked)
        {
            text.Append("Disallow: ").Append(path).Append('\n');
        }

        text.Append("Allow: /\n");
        if (SeoUrls.Absolute(publicBaseUrl, "/sitemap.xml") is { } sitemap)
        {
            text.Append('\n').Append("Sitemap: ").Append(sitemap).Append('\n');
        }

        return text.ToString();
    }
}
