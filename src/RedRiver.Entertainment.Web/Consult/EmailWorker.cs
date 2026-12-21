using Microsoft.Extensions.Options;
using RedRiver.Entertainment.Core.Mail;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Services;

namespace RedRiver.Entertainment.Web.Consult;

/// <summary>
/// Gửi thư trong hàng đợi khi Umbraco đã sẵn sàng. Lỗi ở đây không được làm dừng website;
/// log chỉ ghi loại lỗi.
/// </summary>
public sealed partial class EmailWorker(
    IEmailOutbox outbox,
    IMailSender sender,
    IRuntimeState runtime,
    IOptionsMonitor<ConsultOptions> options,
    ILogger<EmailWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        EmailDispatcher dispatcher = new(outbox, sender, TimeProvider.System);
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                if (runtime.Level == RuntimeLevel.Run)
                {
                    await DrainAsync(dispatcher, stoppingToken);
                }

                await Task.Delay(TimeSpan.FromSeconds(Math.Max(1, options.CurrentValue.WorkerSeconds)), stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Website đang dừng; thư dở dang được nhận lại khi khóa hết hạn.
        }
    }

    private async Task DrainAsync(EmailDispatcher dispatcher, CancellationToken stoppingToken)
    {
        try
        {
            while (await dispatcher.RunOnceAsync(stoppingToken))
            {
                stoppingToken.ThrowIfCancellationRequested();
            }
        }
        catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
        {
            LogPassFailed(EmailDispatcher.ErrorCode(exception));
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Lượt gửi thư lỗi: {ErrorType}")]
    private partial void LogPassFailed(string errorType);
}
