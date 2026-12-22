using Microsoft.Extensions.Options;
using RedRiver.Entertainment.Core.Events;
using RedRiver.Entertainment.Ticketing.Rules;
using RedRiver.Entertainment.Ticketing.Services;
using RedRiver.Entertainment.Web.Models;
using RedRiver.Entertainment.Web.Site;

namespace RedRiver.Entertainment.Web.Ticketing;

/// <summary>
/// Trạng thái bán vé của các sự kiện "Đặt chỗ trên website" cho thẻ sự kiện, tra một lần cho cả danh sách để nhãn ở thẻ
/// khớp với trang chi tiết. Lỗi cơ sở dữ liệu hoặc tắt nhận đơn: trả rỗng, thẻ giữ nhãn của Phase 5.
/// </summary>
public sealed class EventCardPhases(ITicketCatalog catalog, IOptionsMonitor<TicketingOptions> settings)
{
    public async Task<IReadOnlyDictionary<int, BookingPhase>> LoadAsync(
        IEnumerable<EventPage> pages, DateTimeOffset now, CancellationToken cancellationToken)
    {
        if (!settings.CurrentValue.AcceptBookings)
        {
            return new Dictionary<int, BookingPhase>();
        }

        Dictionary<Guid, int> ids = [];
        List<EventRef> refs = [];
        foreach (EventPage page in pages)
        {
            if (EventResolver.For(page) is { } evt && ids.TryAdd(evt.ContentKey, page.Id))
            {
                refs.Add(evt);
            }
        }

        if (refs.Count == 0)
        {
            return new Dictionary<int, BookingPhase>();
        }

        try
        {
            IReadOnlyDictionary<Guid, SalesState> states = await catalog.GetStatesAsync(refs, now, cancellationToken);
            return states
                .Select(pair => (Id: ids[pair.Key], Phase: EventPageViewFactory.PhaseOf(pair.Value)))
                .Where(item => item.Phase is not null)
                .ToDictionary(item => item.Id, item => item.Phase!.Value);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return new Dictionary<int, BookingPhase>();
        }
    }
}
