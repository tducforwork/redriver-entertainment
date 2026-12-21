using RedRiver.Entertainment.Core.Site;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site;

/// <summary>Nội dung trang Chính sách/Điều khoản: ngày cập nhật và thân bài có mục lục khi đủ dài.</summary>
public sealed record PolicyPageView(DateTime? UpdatedOn, Outline Body)
{
    public static PolicyPageView Create(PolicyPage page) =>
        new(
            page.UpdatedOn == default ? null : page.UpdatedOn,
            ArticleOutline.Build(page.Body?.ToHtmlString(), ["main", "toc-title"]));
}
