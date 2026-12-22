using RedRiver.Entertainment.Ticketing.Rules;
using RedRiver.Entertainment.Ticketing.Services;
using static RedRiver.Entertainment.Ticketing.Tests.TicketData;

namespace RedRiver.Entertainment.Ticketing.Tests;

public class CatalogStatesTests(SqlFixture sql) : IClassFixture<SqlFixture>
{
    private TicketCatalog Catalog() => new(sql.Factory);

    [SqlFact]
    public async Task States_for_many_events_match_the_single_event_lookup()
    {
        EventRef open = Event();
        EventRef soon = Event();
        EventRef soldOut = Event();
        EventRef unconfigured = Event();
        EventRef disabled = Event();
        await SeedAsync(sql.Factory, open, [("A", 100_000, 5, true)], openFromUtc: Now.UtcDateTime.AddDays(-1));
        await SeedAsync(sql.Factory, soon, [("A", 100_000, 5, true)], openFromUtc: Now.UtcDateTime.AddDays(3));
        int[] fullTier = await SeedAsync(sql.Factory, soldOut, [("A", 100_000, 1, true)]);
        await SeedAsync(sql.Factory, disabled, [("A", 100_000, 5, true)], enabled: false);
        BookingResult booked = await new BookingService(sql.Factory, new TwoMailsMailer())
            .CreateAsync(soldOut, Draft(null, new BookingLine(fullTier[0], 1)), Now, default);
        Assert.True(booked.Ok);

        EventRef[] all = [open, soon, soldOut, unconfigured, disabled];
        IReadOnlyDictionary<Guid, SalesState> states = await Catalog().GetStatesAsync(all, Now, default);

        Assert.Equal(SalesState.Open, states[open.ContentKey]);
        Assert.Equal(SalesState.Soon, states[soon.ContentKey]);
        Assert.Equal(SalesState.SoldOut, states[soldOut.ContentKey]);
        Assert.False(states.ContainsKey(unconfigured.ContentKey));
        foreach (EventRef evt in all)
        {
            TicketCatalogView? single = await Catalog().GetAsync(evt, Now, default);
            Assert.Equal(single?.State, states.TryGetValue(evt.ContentKey, out SalesState state) ? state : null);
        }
    }

    [SqlFact]
    public async Task States_for_no_events_is_empty()
    {
        Assert.Empty(await Catalog().GetStatesAsync([], Now, default));
    }
}
