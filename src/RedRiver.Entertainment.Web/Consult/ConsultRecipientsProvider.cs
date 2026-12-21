using Microsoft.Extensions.Options;
using RedRiver.Entertainment.Core.Consult;

namespace RedRiver.Entertainment.Web.Consult;

/// <summary>Người nhận hiện hành: cấu hình lưu ở Backoffice nếu có, không thì cấu hình máy chủ.</summary>
public sealed class ConsultRecipientsProvider(ConsultSettingsStore store, IOptionsMonitor<ConsultOptions> options)
{
    public async Task<RecipientSettings> GetAsync(CancellationToken cancellationToken) =>
        await store.GetAsync(cancellationToken) ?? Defaults();

    public RecipientSettings Defaults() => new(options.CurrentValue.Recipients.General, options.CurrentValue.Recipients.Needs);
}
