using RedRiver.Entertainment.Core;
using RedRiver.Entertainment.Web.Site;
using RedRiver.Entertainment.Web.Site.Seo;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

#if DEBUG
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
#endif

builder.Services.AddHealthChecks();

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
