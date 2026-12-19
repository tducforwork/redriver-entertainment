using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services.Navigation;
using Umbraco.Cms.Core.Web;

namespace RedRiver.Entertainment.Web.Site;

/// <summary>
/// Địa chỉ không khớp nội dung nào: trả mã 404 và dựng trang báo lỗi trong layout, theo ngôn ngữ của tiền tố đường dẫn.
/// Nội dung gắn vào yêu cầu là Trang chủ để header, footer và bộ chọn ngôn ngữ có dữ liệu.
/// </summary>
public sealed class NotFoundContentFinder(
    IUmbracoContextAccessor umbraco,
    IDocumentNavigationQueryService navigation,
    IHttpContextAccessor http) : IContentLastChanceFinder
{
    public const string Flag = "rre:not-found";

    public Task<bool> TryFindContent(IPublishedRequestBuilder request)
    {
        if (!umbraco.TryGetUmbracoContext(out IUmbracoContext? context)
            || context.Content is null
            || !navigation.TryGetRootKeys(out IEnumerable<Guid> roots))
        {
            return Task.FromResult(false);
        }

        HomePage? home = roots.Select(key => context.Content.GetById(key)).OfType<HomePage>().FirstOrDefault();
        if (home is null || http.HttpContext is null)
        {
            return Task.FromResult(false);
        }

        string path = request.Uri.AbsolutePath;
        bool english = path.Equals("/en", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith("/en/", StringComparison.OrdinalIgnoreCase);
        request.SetCulture(english ? "en-US" : "vi-VN");
        request.SetPublishedContent(home);
        request.SetResponseStatus(StatusCodes.Status404NotFound);
        http.HttpContext.Items[Flag] = true;
        return Task.FromResult(true);
    }
}
