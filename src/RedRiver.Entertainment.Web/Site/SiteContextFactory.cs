using RedRiver.Entertainment.Core.Site;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site;

/// <summary>Dựng <see cref="SiteContext"/> từ cây nội dung. Chỉ liên kết trang có template và đã xuất bản.</summary>
public sealed class SiteContextFactory(IPublishedContentQuery content, IVariationContextAccessor variation,
    IHttpContextAccessor http)
{
    private static readonly (string Culture, string Label)[] _languages = [("vi-VN", "VI"), ("en-US", "EN")];

    public SiteContext Create(IPublishedContent current)
    {
        string culture = variation.VariationContext?.Culture is { Length: > 0 } value ? value : _languages[0].Culture;
        HomePage? home = current.AncestorOrSelf<HomePage>();
        List<IPublishedContent> sections = home?.Children().ToList() ?? [];

        return new SiteContext
        {
            Current = current,
            Culture = culture,
            Home = home,
            Settings = content.ContentAtRoot().OfType<SiteSettings>().FirstOrDefault(),
            HomeUrl = home is null ? "/" : home.Url(culture),
            Menu = [.. sections.Where(page => page is not (ContactPage or PolicyPage)).Select(page => ToItem(page, current, culture)).OfType<NavItem>()],
            Contact = ToLink(sections.OfType<ContactPage>().FirstOrDefault(), current, culture),
            Policies = [.. sections.OfType<PolicyPage>().Select(page => ToLink(page, current, culture)).OfType<NavLink>()],
            Languages = [.. _languages.Select(language => ToLanguage(language, current, home, culture, ListQuery(current)))],
            Breadcrumbs = [.. current.AncestorsOrSelf().Reverse().Select(page => new Crumb(
                page.Name(culture),
                page.Id != current.Id && IsRoutable(page, culture) ? page.Url(culture) : null,
                page.Id == current.Id))],
        };
    }

    // Trang mục cha bị gỡ xuất bản thì trang con vẫn “published” nhưng không còn đường dẫn (URL là “#”).
    public static bool IsRoutable(IPublishedContent page, string culture) =>
        page.TemplateId > 0 && page.IsPublished(culture) && page.Url(culture) != "#";

    // Trang danh sách giữ bộ lọc khi đổi ngôn ngữ; mã trong URL giống nhau ở hai ngôn ngữ.
    private string ListQuery(IPublishedContent current) =>
        current is EventListPage or NewsListPage && http.HttpContext is { } context
            ? QueryUrl.Keep(context.Request.Query.Select(pair => KeyValuePair.Create(pair.Key, pair.Value.ToString())))
            : string.Empty;

    private static NavLink? ToLink(IPublishedContent? page, IPublishedContent current, string culture) =>
        page is null || !IsRoutable(page, culture)
            ? null
            : new NavLink(page.Id, page.Name(culture), page.Url(culture), page.Id == current.Id, page);

    private static NavItem? ToItem(IPublishedContent page, IPublishedContent current, string culture)
    {
        // Chỉ “Không gian & Dịch vụ” mở bảng menu; Sự kiện, Tin tức, Thư viện là liên kết thường.
        List<NavLink> children = page is SpacesPage
            ? [.. page.Children().Select(child => ToLink(child, current, culture)).OfType<NavLink>()]
            : [];
        string? url = IsRoutable(page, culture) ? page.Url(culture) : null;
        if (url is null && children.Count == 0)
        {
            return null;
        }

        bool isCurrent = current.AncestorsOrSelf().Any(ancestor => ancestor.Id == page.Id);
        return new NavItem($"nav-{page.Id}", page.Name(culture), url, isCurrent, children);
    }

    private static LanguageLink ToLanguage(
        (string Culture, string Label) language,
        IPublishedContent current,
        HomePage? home,
        string activeCulture,
        string query)
    {
        // Chưa có bản ở ngôn ngữ kia thì về trang chủ ngôn ngữ đó.
        string url = IsRoutable(current, language.Culture)
            ? current.Url(language.Culture) + query
            : home?.Url(language.Culture) ?? "/";
        string code = language.Culture.Split('-')[0].ToLowerInvariant();
        bool active = string.Equals(language.Culture, activeCulture, StringComparison.OrdinalIgnoreCase);
        return new LanguageLink(code, language.Label, url, active);
    }
}
