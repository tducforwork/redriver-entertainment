using Microsoft.AspNetCore.Mvc;
using RedRiver.Entertainment.Web.Models;
using RedRiver.Entertainment.Web.Site;
using Umbraco.Cms.Core.Cache;
using Umbraco.Cms.Core.Logging;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Infrastructure.Persistence;
using Umbraco.Cms.Web.Website.Controllers;

namespace RedRiver.Entertainment.Web.Consult;

/// <summary>Đường gửi khi trình duyệt không chạy script: form gửi về chính trang Liên hệ hoặc trang sự kiện chứa form.</summary>
public sealed class ContactSurfaceController(
    IUmbracoContextAccessor umbracoContextAccessor,
    IUmbracoDatabaseFactory databaseFactory,
    ServiceContext services,
    AppCaches appCaches,
    IProfilingLogger profilingLogger,
    IPublishedUrlProvider publishedUrlProvider,
    ConsultIntake intake)
    : SurfaceController(umbracoContextAccessor, databaseFactory, services, appCaches, profilingLogger, publishedUrlProvider)
{
    public const string SentKey = "ConsultSent";

    public const string ResultKey = "ConsultResult";

    // Mã chống giả mạo được kiểm trong ConsultIntake, để lỗi vẫn dựng lại form và giữ dữ liệu khách.
    // Phải đặt ở action: lớp cơ sở của Umbraco đã gắn bộ lọc kiểm tự động ở cấp controller.
    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Submit()
    {
        // Chỉ nhận ở trang có form: ở địa chỉ khác không dựng lại được form.
        IPublishedContent? page = UmbracoContext.PublishedRequest?.PublishedContent;
        if (page is not (ContactPage or EventPage))
        {
            return NotFound();
        }

        IntakeResult result = await intake.ProcessAsync(HttpContext);
        if (result.Ok)
        {
            // Chuyển hướng để tải lại trang không gửi lại yêu cầu.
            TempData[SentKey] = true;
            // Form của trang sự kiện nằm giữa trang: đưa khách tới đúng chỗ có thông báo.
            return page is EventPage
                ? LocalRedirect($"{Request.PathBase}{Request.Path}#{EventPageViewFactory.PanelId}")
                : RedirectToCurrentUmbracoPage();
        }

        // View đọc kết quả này để dựng lại form, giữ dữ liệu và hiện lỗi.
        HttpContext.Items[ResultKey] = result;
        Response.StatusCode = result.Status;
        return CurrentUmbracoPage();
    }
}
