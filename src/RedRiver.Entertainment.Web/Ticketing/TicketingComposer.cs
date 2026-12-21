using Microsoft.EntityFrameworkCore;
using RedRiver.Entertainment.Ticketing;
using RedRiver.Entertainment.Ticketing.Model;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace RedRiver.Entertainment.Web.Ticketing;

public sealed class TicketingComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services.Configure<TicketingOptions>(builder.Config.GetSection(TicketingOptions.Section));

        // Dùng chung database của Umbraco (chuỗi kết nối umbracoDbDSN), schema riêng "ticketing".
        string? connection = builder.Config.GetConnectionString("umbracoDbDSN");
        builder.Services.AddDbContextFactory<TicketingDbContext>(options =>
            options.UseTicketing(connection ?? string.Empty));
        builder.Services.AddSingleton<TicketingDatabaseState>();
        builder.Services.AddHostedService<TicketingMigrator>();
    }
}
