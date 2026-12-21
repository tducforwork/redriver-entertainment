using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using RedRiver.Entertainment.Ticketing.Services;
using RedRiver.Entertainment.Web.Models;
using RedRiver.Entertainment.Web.Site;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.Controllers;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Ticketing;

/// <summary>Dữ liệu trang xác nhận; null <see cref="Booking"/> là trang 404 dùng chung cho sai mã hoặc sai mã truy cập.</summary>
public sealed record BookingConfirmationView(BookingView? Booking, string? EventTitle, string? EventUrl, string Culture);

/// <summary>
/// Trang xác nhận <c>GET /{vi|en}/booking/{code}?t=token</c>. Là trang ảo trong layout của website (gắn Trang chủ để
/// header, footer có dữ liệu). Sai mã và sai token cho cùng một trang 404; mọi phản hồi không lập chỉ mục và không lưu đệm.
/// </summary>
[Route("{culture:regex(^(vi|en)$)}/booking/{code}")]
public sealed class BookingConfirmationController(
    ILogger<UmbracoPageController> logger,
    ICompositeViewEngine viewEngine,
    EventResolver events,
    IBookingLookup lookup,
    IVariationContextAccessor variation)
    : UmbracoPageController(logger, viewEngine), IVirtualPageController
{
    public const string ItemKey = "rre:booking-confirmation";

    public IPublishedContent? FindContent(ActionExecutingContext actionExecutingContext) => events.Home();

    [HttpGet]
    public async Task<IActionResult> Index(string culture, string code, [FromQuery(Name = "t")] string? token)
    {
        Response.Headers.CacheControl = "no-store";
        Response.Headers["Referrer-Policy"] = "no-referrer";
        Response.Headers["X-Robots-Tag"] = "noindex, nofollow";

        BookingView? booking = await lookup.FindAsync(code, token, HttpContext.RequestAborted);
        // Ngôn ngữ trang theo đơn; sai mã/token thì theo tiền tố đường dẫn.
        string language = booking?.Culture ?? culture;
        string umbracoCulture = EventResolver.UmbracoCulture(language);
        CultureInfo info = CultureInfo.GetCultureInfo(umbracoCulture);
        CultureInfo.CurrentCulture = info;
        CultureInfo.CurrentUICulture = info;
        variation.VariationContext = new VariationContext(umbracoCulture);

        string? title = null;
        string? url = null;
        if (booking is null)
        {
            HttpContext.Items[NotFoundContentFinder.Flag] = true;
            Response.StatusCode = StatusCodes.Status404NotFound;
        }
        else if (events.ByKey(booking.EventContentKey) is { } evt)
        {
            title = language == "en" ? evt.TitleEn : evt.TitleVi;
            url = events.EventUrl(evt.ContentKey, language);
        }

        HttpContext.Items[ItemKey] = new BookingConfirmationView(booking, title, url, language);
        return View("bookingConfirmation", new ContentModel(CurrentPage!));
    }
}
