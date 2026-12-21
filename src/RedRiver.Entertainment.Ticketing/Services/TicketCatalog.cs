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
        List<TierStock> stock = [.. tiers.Select(t => new TierStock(t.Id, t.IsActive, t.Capacity, held.GetValueOrDefault(t.Id)))];
        SalesState state = SalesRules.Evaluate(
            new SalesConfig(ticketEvent.SalesEnabled, ticketEvent.OpenFromUtc, ticketEvent.CloseAtUtc),
            stock,
            evt.Start,
            evt.End,
            now);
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
}
