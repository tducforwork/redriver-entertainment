using Microsoft.AspNetCore.Mvc;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Cache;
using Umbraco.Cms.Core.Logging;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Infrastructure.Persistence;
using Umbraco.Cms.Web.Website.Controllers;

namespace RedRiver.Entertainment.Web.Consult;

/// <summary>Đường gửi khi trình duyệt không chạy script: form gửi về chính trang Liên hệ.</summary>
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
        // Chỉ nhận khi gửi tới đúng trang Liên hệ: ở địa chỉ khác không dựng lại được form.
        if (UmbracoContext.PublishedRequest?.PublishedContent is not ContactPage)
        {
            return NotFound();
        }

        IntakeResult result = await intake.ProcessAsync(HttpContext);
        if (result.Ok)
        {
            // Chuyển hướng để tải lại trang không gửi lại yêu cầu.
            TempData[SentKey] = true;
            return RedirectToCurrentUmbracoPage();
        }

        // View đọc kết quả này để dựng lại form, giữ dữ liệu và hiện lỗi.
        HttpContext.Items[ResultKey] = result;
        Response.StatusCode = result.Status;
        return CurrentUmbracoPage();
    }
}
