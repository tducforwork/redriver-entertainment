using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site;

public sealed record NavLink(int Id, string Title, string Url, bool IsCurrent, IPublishedContent Content);

/// <summary>Một mục menu chính. Có Children thì là nút mở bảng menu; Url rỗng khi bản thân trang chưa truy cập được.</summary>
public sealed record NavItem(string Id, string Title, string? Url, bool IsCurrent, IReadOnlyList<NavLink> Children);

public sealed record LanguageLink(string Code, string Label, string Url, bool IsCurrent);

public sealed record Crumb(string Title, string? Url, bool IsCurrent);

/// <summary>Dữ liệu dùng chung của header, footer, breadcrumb và đổi ngôn ngữ cho một trang. Theo redriverco.</summary>
public sealed class SiteContext
{
    public required IPublishedContent Current { get; init; }

    public required string Culture { get; init; }

    public required HomePage? Home { get; init; }

    public required SiteSettings? Settings { get; init; }

    public required string HomeUrl { get; init; }

    public required IReadOnlyList<NavItem> Menu { get; init; }

    public required NavLink? Contact { get; init; }

    public required IReadOnlyList<NavLink> Policies { get; init; }

    public required IReadOnlyList<LanguageLink> Languages { get; init; }

    public required IReadOnlyList<Crumb> Breadcrumbs { get; init; }

    public string LanguageCode => Culture.Split('-')[0].ToLowerInvariant();

    public string Brand =>
        string.IsNullOrWhiteSpace(Settings?.BrandName) ? "Red River Entertainment" : Settings.BrandName;

    /// <summary>Thẻ title: trường SEO, rồi tiêu đề banner, tên trang; kèm thương hiệu.</summary>
    public string Title
    {
        get
        {
            if (Current is HomePage)
            {
                return Brand;
            }

            string title = new[]
            {
                (Current as ICompSeo)?.SeoTitle,
                (Current as ICompHero)?.HeroTitle,
                Current.Name(Culture),
            }.First(value => !string.IsNullOrWhiteSpace(value))!.Trim();
            return $"{title} | {Brand}";
        }
    }

    public string? Description =>
        new[] { (Current as ICompSeo)?.SeoDescription, Settings?.DefaultSeoDescription }
            .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));
}
