using Microsoft.EntityFrameworkCore;
using RedRiver.Entertainment.Ticketing.Model;
using RedRiver.Entertainment.Ticketing.Rules;
using RedRiver.Entertainment.Ticketing.Services;
using static RedRiver.Entertainment.Ticketing.Tests.TicketData;

namespace RedRiver.Entertainment.Ticketing.Tests;

public class ConcurrencyTests(SqlFixture sql) : IClassFixture<SqlFixture>
{
    private BookingService Service() => new(sql.Factory, new TwoMailsMailer());

    [SqlFact]
    public async Task Fifty_parallel_requests_never_exceed_capacity()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("A", 100_000, 10, true)]);
        Random random = new(42);
        int[] quantities = [.. Enumerable.Range(0, 50).Select(_ => random.Next(1, 4))];

        BookingResult[] results = await Task.WhenAll(quantities.Select(quantity =>
            Task.Run(() => Service().CreateAsync(evt, Draft(null, new BookingLine(tiers[0], quantity)), Now, default))));

        int held = await HeldAsync(sql.Factory, tiers[0]);
        Assert.True(held <= 10, $"Đã giữ {held} vé, vượt 10");
        Assert.All(results.Where(r => !r.Ok), r => Assert.Equal(RejectReason.SoldOut, r.Reason));
        Assert.True(results.Count(r => r.Ok) >= 4);
        await using TicketingDbContext db = await sql.Factory.CreateDbContextAsync();
        Assert.Equal(results.Count(r => r.Ok), await db.Bookings.CountAsync(b => b.TicketEvent.ContentKey == evt.ContentKey));
        // Hết vé thì một lượt nữa phải bị từ chối; còn vé thì đơn nhỏ vừa còn được.
        int left = 10 - held;
        BookingResult extra = await Service().CreateAsync(evt, Draft(null, new BookingLine(tiers[0], left + 1)), Now, default);
        Assert.Equal(RejectReason.SoldOut, extra.Reason);
    }

    [SqlFact]
    public async Task Parallel_requests_over_two_tiers_in_opposite_order_do_not_deadlock_or_oversell()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("A", 1, 8, true), ("B", 1, 8, true)]);

        Task<BookingResult>[] tasks = [.. Enumerable.Range(0, 40).Select(i => Task.Run(() =>
            Service().CreateAsync(
                evt,
                Draft(null, i % 2 == 0
                    ? [new BookingLine(tiers[0], 1), new BookingLine(tiers[1], 1)]
                    : [new BookingLine(tiers[1], 1), new BookingLine(tiers[0], 1)]),
                Now,
                default)))];
        BookingResult[] results = await Task.WhenAll(tasks).WaitAsync(TimeSpan.FromSeconds(60));

        Assert.True(await HeldAsync(sql.Factory, tiers[0]) <= 8);
        Assert.True(await HeldAsync(sql.Factory, tiers[1]) <= 8);
        Assert.Equal(8, results.Count(r => r.Ok));
    }

    [SqlFact]
    public async Task Parallel_submissions_with_the_same_key_create_exactly_one_booking()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("A", 1, 10, true)]);
        BookingDraft draft = Draft(null, new BookingLine(tiers[0], 2));

        BookingResult[] results = await Task.WhenAll(Enumerable.Range(0, 12).Select(_ =>
            Task.Run(() => Service().CreateAsync(evt, draft, Now, default))));

        Assert.All(results, r => Assert.True(r.Ok));
        Assert.Single(results.Select(r => r.Code).Distinct());
        Assert.Equal(1, results.Count(r => r.Outcome == BookingOutcome.Created));
        Assert.Equal(2, await HeldAsync(sql.Factory, tiers[0]));
    }
}
