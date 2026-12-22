using RedRiver.Entertainment.Core.Site;

namespace RedRiver.Entertainment.Web.Site;

/// <summary>
/// Chuyển địa chỉ của website cũ sang địa chỉ mới (301) hoặc báo đã gỡ (410) trước khi Umbraco định tuyến.
/// Chỉ GET/HEAD; chuỗi truy vấn bị bỏ khi chuyển. Gốc "/" do endpoint trong Program.cs xử lý (giữ chuỗi truy vấn).
/// </summary>
public sealed class LegacyRedirectMiddleware(RequestDelegate next)
{
    private const string _gonePage =
        "<!doctype html><html lang=\"vi\"><head><meta charset=\"utf-8\"><meta name=\"robots\" content=\"noindex\">"
        + "<title>410</title></head><body><main><h1>Trang này không còn tồn tại / This page is gone</h1>"
        + "<p><a href=\"/vi/\">Trang chủ</a> · <a href=\"/en/\">Home</a></p></main></body></html>";

    public Task InvokeAsync(HttpContext context)
    {
        string path = context.Request.Path.Value ?? string.Empty;
        if (path.Length <= 1
            || !(HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method)))
        {
            return next(context);
        }

        LegacyRedirect result = LegacyRedirects.Resolve(path);
        switch (result.Kind)
        {
            case LegacyRedirectKind.Moved:
                context.Response.StatusCode = StatusCodes.Status301MovedPermanently;
                context.Response.Headers.Location = result.Location;
                return Task.CompletedTask;
            case LegacyRedirectKind.Gone:
                context.Response.StatusCode = StatusCodes.Status410Gone;
                context.Response.ContentType = "text/html; charset=utf-8";
                context.Response.Headers["X-Robots-Tag"] = "noindex";
                return HttpMethods.IsHead(context.Request.Method)
                    ? Task.CompletedTask
                    : context.Response.WriteAsync(_gonePage);
            default:
                return next(context);
        }
    }
}
