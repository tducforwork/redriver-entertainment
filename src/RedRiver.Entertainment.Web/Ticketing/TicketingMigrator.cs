using Microsoft.EntityFrameworkCore;
using RedRiver.Entertainment.Ticketing.Model;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Services;

namespace RedRiver.Entertainment.Web.Ticketing;

/// <summary>
/// Chạy migration EF Core của đặt vé khi Umbraco đã ở <see cref="RuntimeLevel.Run"/>. Lỗi không được làm dừng website:
/// thử lại sau ít giây, log chỉ ghi loại lỗi.
/// </summary>
public sealed partial class TicketingMigrator(
    IDbContextFactory<TicketingDbContext> contexts,
    IRuntimeState runtime,
    TicketingDatabaseState state,
    ILogger<TicketingMigrator> logger) : BackgroundService
{
    private static readonly TimeSpan _wait = TimeSpan.FromSeconds(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            while (!stoppingToken.IsCancellationRequested && !state.IsReady)
            {
                if (runtime.Level == RuntimeLevel.Run)
                {
                    await TryMigrateAsync(stoppingToken);
                }

                if (!state.IsReady)
                {
                    await Task.Delay(_wait, stoppingToken);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Website đang dừng.
        }
    }

    private async Task TryMigrateAsync(CancellationToken stoppingToken)
    {
        try
        {
            await using TicketingDbContext context = await contexts.CreateDbContextAsync(stoppingToken);
            await context.Database.MigrateAsync(stoppingToken);
            state.MarkReady();
            LogMigrated();
        }
        catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
        {
            LogFailed(exception.GetType().Name);
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Đặt vé: cơ sở dữ liệu đã sẵn sàng.")]
    private partial void LogMigrated();

    [LoggerMessage(Level = LogLevel.Error, Message = "Đặt vé: migration lỗi, sẽ thử lại: {ErrorType}")]
    private partial void LogFailed(string errorType);
}
