using Microsoft.Extensions.Options;
using RedRiver.Entertainment.Core.Site.Seo;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site.Seo;

public sealed record SeoAlternate(string Language, string Url);

/// <summary>Mọi giá trị thẻ head liên quan SEO của một trang; view chỉ việc in ra.</summary>
public sealed record SeoHeadView(
    string Title,
    string? Description,
    bool NoIndex,
    string? Canonical,
    IReadOnlyList<SeoAlternate> Alternates,
    string OgType,
    string? ImageUrl,
    string Locale,
    string? AlternateLocale,
    string SiteName,
    IReadOnlyList<string> JsonLd);

public sealed class SeoHeadFactory(IOptionsMonitor<SeoOptions> options, IHttpContextAccessor http)
{
    private const string _fallbackImage = "/assets/brand/redriver-entertainment-logo.png";

    private static readonly (string Culture, string Code, string Locale)[] _languages =
        [("vi-VN", "vi", "vi_VN"), ("en-US", "en", "en_US")];

    public string? BaseUrl => SeoUrls.CleanBase(options.CurrentValue.PublicBaseUrl);

    public string? Absolute(string? path) => SeoUrls.Absolute(BaseUrl, path);

    public SeoHeadView Build(SiteContext site, bool notFound)
    {
        SeoExtras extras = http.HttpContext is { } context ? SeoExtras.Of(context) : new SeoExtras();
        IPublishedContent current = site.Current;
        string title = site.Title;
        bool noIndex = notFound || (current as ICompSeo)?.SeoNoIndex == true;

        string? canonical = noIndex ? null : Absolute(current.Url(site.Culture));
        List<SeoAlternate> alternates = [];
        if (canonical is not null && !noIndex)
        {
            foreach ((string culture, string code, _) in _languages)
            {
                if (SiteContextFactory.IsRoutable(current, culture) && Absolute(current.Url(culture)) is { } url)
                {
                    alternates.Add(new SeoAlternate(code, url));
                }
            }

            if (alternates.Count > 1 && alternates.FirstOrDefault(link => link.Language == "vi") is { } defaultLink)
            {
                alternates.Add(new SeoAlternate("x-default", defaultLink.Url));
            }
        }

        string shareTitle = (current as ICompSeo)?.SeoShareTitle is { Length: > 0 } custom ? custom : title;
        string? image = ShareImage(current, site, extras);
        (string _, string _, string locale) = _languages.First(language =>
            string.Equals(language.Culture, site.Culture, StringComparison.OrdinalIgnoreCase));
        string? other = _languages.FirstOrDefault(language =>
            !string.Equals(language.Culture, site.Culture, StringComparison.OrdinalIgnoreCase)).Locale;

        return new SeoHeadView(
            shareTitle,
            site.Description,
            noIndex,
            canonical,
            alternates,
            extras.OgType ?? "website",
            image,
            locale,
            alternates.Count > 1 ? other : null,
            site.Brand,
            noIndex ? [] : [.. JsonLdFor(site, canonical), .. extras.JsonLd]);
    }

    private string? ShareImage(IPublishedContent current, SiteContext site, SeoExtras extras)
    {
        string? path = ImageView.From((current as ICompSeo)?.SeoImage, 1200)?.Url
            ?? extras.Image
            ?? ImageView.From((current as ICompHero)?.HeroImage ?? (current as HomePage)?.HeroImage, 1200)?.Url
            ?? _fallbackImage;
        return Absolute(path);
    }

    private IEnumerable<string> JsonLdFor(SiteContext site, string? canonical)
    {
        if (canonical is null)
        {
            yield break;
        }

        if (site.Current is HomePage)
        {
            string? logo = Absolute(ImageView.From(site.Settings?.Logo, 600)?.Url ?? _fallbackImage);
            yield return JsonLd.Organization(
                site.Brand,
                site.Settings?.LegalName,
                Absolute(site.HomeUrl) ?? canonical,
                logo,
                [site.Settings?.FacebookUrl, site.Settings?.YoutubeUrl, site.Settings?.GroupUrl]);
            yield break;
        }

        List<BreadcrumbItem> items = [];
        foreach (Crumb crumb in site.Breadcrumbs)
        {
            string? url = crumb.IsCurrent ? canonical : Absolute(crumb.Url);
            if (url is not null)
            {
                items.Add(new BreadcrumbItem(crumb.Title, url));
            }
        }

        if (items.Count > 1)
        {
            yield return JsonLd.BreadcrumbList(items);
        }
    }
}
