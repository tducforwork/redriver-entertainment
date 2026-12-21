using Microsoft.Extensions.Options;
using RedRiver.Entertainment.Core;
using RedRiver.Entertainment.Core.Site.Seo;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Web;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site.Seo;

/// <summary><c>/robots.txt</c> và <c>/sitemap.xml</c>. Chỉ Production cho phép lập chỉ mục (<see cref="DeploymentPolicy"/>).</summary>
public static class SeoEndpoints
{
    private static readonly (string Culture, string Code)[] _languages = [("vi-VN", "vi"), ("en-US", "en")];

    public static void MapSeoEndpoints(this WebApplication app)
    {
        bool allowIndexing = !DeploymentPolicy.PreventIndexing(app.Environment.EnvironmentName);

        app.MapGet("/robots.txt", (IOptionsMonitor<SeoOptions> options) =>
            Results.Text(RobotsTxt.Build(allowIndexing, options.CurrentValue.PublicBaseUrl), "text/plain"));

        app.MapGet("/sitemap.xml", (IOptionsMonitor<SeoOptions> options, IUmbracoContextFactory contextFactory, IPublishedContentQuery content) =>
        {
            string? baseUrl = SeoUrls.CleanBase(options.CurrentValue.PublicBaseUrl);
            if (baseUrl is null)
            {
                return Results.Problem("Chưa cấu hình Seo:PublicBaseUrl.", statusCode: StatusCodes.Status503ServiceUnavailable);
            }

            using var reference = contextFactory.EnsureUmbracoContext();
            IEnumerable<IPublishedContent> roots = content.ContentAtRoot();
            SitemapEntry[] entries = [.. roots.OfType<HomePage>().SelectMany(home => Entries(home, baseUrl))];
            return Results.Text(SitemapBuilder.Build(entries), "application/xml");
        });
    }

    internal static IEnumerable<SitemapEntry> Entries(HomePage home, string baseUrl)
    {
        foreach (IPublishedContent page in home.DescendantsOrSelf("*").Where(Listed))
        {
            List<SitemapAlternate> alternates = [];
            foreach ((string culture, string code) in _languages)
            {
                if (SiteContextFactory.IsRoutable(page, culture) && SeoUrls.Absolute(baseUrl, page.Url(culture)) is { } url)
                {
                    alternates.Add(new SitemapAlternate(code, url));
                }
            }

            if (alternates.Count > 1)
            {
                alternates.Add(new SitemapAlternate("x-default", alternates.First(link => link.Language == "vi").Url));
            }

            DateTimeOffset? modified = new DateTimeOffset(page.UpdateDate);
            foreach (SitemapAlternate alternate in alternates.Where(link => link.Language != "x-default"))
            {
                yield return new SitemapEntry(alternate.Url, modified, alternates);
            }
        }
    }

    // Trang công khai có template; loại trang đặt noindex.
    private static bool Listed(IPublishedContent page) => page.TemplateId > 0 && (page as ICompSeo)?.SeoNoIndex != true;
}
