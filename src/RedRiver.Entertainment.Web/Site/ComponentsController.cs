using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Web;

namespace RedRiver.Entertainment.Web.Site;

/// <summary>Trang xem thử thành phần giao diện bằng dữ liệu mẫu cố định. Chỉ có ở Development.</summary>
public sealed class ComponentsController(
    IWebHostEnvironment environment,
    IUmbracoContextFactory umbraco,
    IPublishedContentQuery content,
    IVariationContextAccessor variation) : Controller
{
    [HttpGet("/_thanh-phan")]
    [LanguageFromQuery]
    public IActionResult Index()
    {
        if (!environment.IsDevelopment())
        {
            return NotFound();
        }

        using UmbracoContextReference context = umbraco.EnsureUmbracoContext();
        variation.VariationContext = new VariationContext(CultureInfo.CurrentUICulture.Name);
        HomePage? home = content.ContentAtRoot().OfType<HomePage>().FirstOrDefault();
        return home is null ? NotFound() : View("~/Views/_Components.cshtml", (IPublishedContent)home);
    }
}

/// <summary>
/// Đặt ngôn ngữ theo `?lang=en`, mặc định tiếng Việt. Phải là bộ lọc: ngôn ngữ đặt trong action mất trước lúc dựng view.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class LanguageFromQueryAttribute : Attribute, IAsyncResourceFilter
{
    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        string culture = context.HttpContext.Request.Query["lang"] == "en" ? "en-US" : "vi-VN";
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
        await next();
    }
}
