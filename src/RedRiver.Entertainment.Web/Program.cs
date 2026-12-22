using Microsoft.AspNetCore.ResponseCompression;
using RedRiver.Entertainment.Core;
using RedRiver.Entertainment.Core.Site;
using RedRiver.Entertainment.Web.Site;
using RedRiver.Entertainment.Web.Site.Seo;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

#if DEBUG
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
#endif

builder.Services.AddHealthChecks();

// Nén Brotli/gzip cho tài nguyên tĩnh (CSS, JS, font TTF, SVG). Cố ý không nén HTML và JSON: trang có mã chống giả mạo nên
// nén qua HTTPS dễ bị tấn công BREACH; nén HTML nếu cần thì làm ở IIS (Phase 11).
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.MimeTypes = ["text/css", "text/javascript", "application/javascript", "font/ttf", "application/x-font-ttf", "image/svg+xml"];
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});

builder.CreateUmbracoBuilder()
    .AddBackOffice()
    .AddWebsite()
    // Đăng ký dịch vụ Delivery API để route của nó trả 404 khi đang tắt (Umbraco:CMS:DeliveryApi:Enabled mặc định false),
    // thay vì lỗi 500 do thiếu dịch vụ.
    .AddDeliveryApi()
    .AddComposers()
    .Build();

WebApplication app = builder.Build();

await app.BootUmbracoAsync();

// Chỉ Production được lập chỉ mục: các môi trường khác gửi X-Robots-Tag và robots.txt chặn hết.
if (DeploymentPolicy.PreventIndexing(app.Environment.EnvironmentName))
{
    app.Use(async (context, next) =>
    {
        context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
        await next(context);
    });
}

app.UseResponseCompression();

// Cache dài cho /assets (CSS/JS có ?v=, font, logo); xem StaticCache. Gắn header trước khi phản hồi bắt đầu.
app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        if (context.Response.StatusCode == StatusCodes.Status200OK
            && StaticCache.ControlFor(context.Request.Path.Value ?? "", context.Request.Query.ContainsKey("v")) is { } control)
        {
            context.Response.Headers.CacheControl = control;
        }

        return Task.CompletedTask;
    });
    await next(context);
});

app.MapSeoEndpoints();

app.MapHealthChecks("/health/live");

// URL của website cũ: 301 theo bảng Phase 0, /login trả 410 (P09-T05). Chạy trước Umbraco.
app.UseMiddleware<LegacyRedirectMiddleware>();

// Tên miền gốc chuyển về trang chủ tiếng Việt (mục 2.2), 301 theo bảng Phase 0; giữ chuỗi truy vấn.
app.MapGet("/", (HttpRequest request) => Results.Redirect($"/vi/{request.QueryString}", permanent: true));

app.UseUmbraco()
    .WithMiddleware(u =>
    {
        u.UseBackOffice();
        u.UseWebsite();
    })
    .WithEndpoints(u =>
    {
        u.UseBackOfficeEndpoints();
        u.UseWebsiteEndpoints();
    });

await app.RunAsync();
