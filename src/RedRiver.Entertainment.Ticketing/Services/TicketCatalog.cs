using Microsoft.EntityFrameworkCore;
using RedRiver.Entertainment.Ticketing.Model;
using RedRiver.Entertainment.Ticketing.Rules;

namespace RedRiver.Entertainment.Ticketing.Services;

public sealed class TicketCatalog(IDbContextFactory<TicketingDbContext> contexts) : ITicketCatalog
{
    public async Task<TicketCatalogView?> GetAsync(EventRef evt, DateTimeOffset now, CancellationToken cancellationToken)
    {
        await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
        TicketEvent? ticketEvent = await db.TicketEvents.AsNoTracking()
            .FirstOrDefaultAsync(e => e.ContentKey == evt.ContentKey, cancellationToken);
        if (ticketEvent is null)
        {
            return null;
        }

        List<TicketTier> tiers = await db.TicketTiers.AsNoTracking()
            .Where(t => t.TicketEventId == ticketEvent.Id)
            .OrderBy(t => t.SortOrder).ThenBy(t => t.Id)
            .ToListAsync(cancellationToken);
        Dictionary<int, int> held = await BookingService.HeldAsync(db, ticketEvent.Id, cancellationToken);
        SalesState state = StateOf(ticketEvent, tiers, held, evt, now);
        List<TierView> views =
        [
            .. tiers.Where(t => t.IsActive).Select(t => new TierView(
                t.Id,
                t.NameVi,
                t.NameEn,
                t.DescriptionVi,
                t.DescriptionEn,
                t.Price,
                Math.Max(0, t.Capacity - held.GetValueOrDefault(t.Id)))),
        ];
        return new TicketCatalogView(
            state,
            ticketEvent.OpenFromUtc,
            ticketEvent.CloseAtUtc,
            ticketEvent.MaxPerBooking,
            ticketEvent.PaymentNoteVi,
            ticketEvent.PaymentNoteEn,
            views);
    }

    public async Task<IReadOnlyDictionary<Guid, SalesState>> GetStatesAsync(
        IReadOnlyCollection<EventRef> events, DateTimeOffset now, CancellationToken cancellationToken)
    {
        if (events.Count == 0)
        {
            return new Dictionary<Guid, SalesState>();
        }

        Guid[] keys = [.. events.Select(e => e.ContentKey).Distinct()];
        await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
        List<TicketEvent> ticketEvents = await db.TicketEvents.AsNoTracking()
            .Where(e => keys.Contains(e.ContentKey))
            .ToListAsync(cancellationToken);
        int[] ids = [.. ticketEvents.Select(e => e.Id)];
        ILookup<int, TicketTier> tiersByEvent = (await db.TicketTiers.AsNoTracking()
            .Where(t => ids.Contains(t.TicketEventId))
            .ToListAsync(cancellationToken)).ToLookup(t => t.TicketEventId);
        Dictionary<Guid, EventRef> refs = events.GroupBy(e => e.ContentKey).ToDictionary(g => g.Key, g => g.First());

        Dictionary<Guid, SalesState> states = [];
        foreach (TicketEvent ticketEvent in ticketEvents)
        {
            Dictionary<int, int> held = await BookingService.HeldAsync(db, ticketEvent.Id, cancellationToken);
            states[ticketEvent.ContentKey] = StateOf(ticketEvent, [.. tiersByEvent[ticketEvent.Id]], held, refs[ticketEvent.ContentKey], now);
        }

        return states;
    }

    private static SalesState StateOf(
        TicketEvent ticketEvent, IReadOnlyList<TicketTier> tiers, Dictionary<int, int> held, EventRef evt, DateTimeOffset now)
    {
        List<TierStock> stock = [.. tiers.Select(t => new TierStock(t.Id, t.IsActive, t.Capacity, held.GetValueOrDefault(t.Id)))];
        return SalesRules.Evaluate(
            new SalesConfig(ticketEvent.SalesEnabled, ticketEvent.OpenFromUtc, ticketEvent.CloseAtUtc),
            stock,
            evt.Start,
            evt.End,
            now);
    }
}
