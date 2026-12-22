using Microsoft.EntityFrameworkCore;
using RedRiver.Entertainment.Ticketing;
using RedRiver.Entertainment.Ticketing.Mail;
using RedRiver.Entertainment.Ticketing.Model;
using RedRiver.Entertainment.Ticketing.Services;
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
        builder.Services.AddSingleton<IBookingMailSettings, BookingMailSettings>();
        builder.Services.AddSingleton<IBookingMailer, BookingMailer>();
        builder.Services.AddSingleton<IBookingService>(provider => new BookingService(
            provider.GetRequiredService<IDbContextFactory<TicketingDbContext>>(),
            provider.GetRequiredService<IBookingMailer>()));
        builder.Services.AddSingleton<ITicketCatalog, TicketCatalog>();
        builder.Services.AddSingleton<EventCardPhases>();
        builder.Services.AddSingleton<IBookingLookup, BookingLookup>();
        builder.Services.AddSingleton<IBookingAdmin, BookingAdmin>();
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<BookingRateLimiter>();
        builder.Services.AddScoped<EventResolver>();
        builder.Services.AddSingleton<TicketingDatabaseState>();
        builder.Services.AddHostedService<TicketingMigrator>();
    }
}
