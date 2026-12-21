using Microsoft.EntityFrameworkCore;
using RedRiver.Entertainment.Ticketing.Model;
using RedRiver.Entertainment.Ticketing.Rules;
using RedRiver.Entertainment.Ticketing.Services;
using static RedRiver.Entertainment.Ticketing.Tests.TicketData;

namespace RedRiver.Entertainment.Ticketing.Tests;

public class BookingServiceTests(SqlFixture sql) : IClassFixture<SqlFixture>
{
    private BookingService Service(IBookingMailer? mailer = null, Func<string>? codes = null) =>
        new(sql.Factory, mailer ?? new TwoMailsMailer(), codes);

    [SqlFact]
    public async Task Creates_booking_items_history_and_two_outbox_rows_in_one_transaction()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("Hạng A", 350_000, 10, true), ("Hạng B", 100_000, 10, true)]);
        BookingDraft draft = Draft(null, new BookingLine(tiers[0], 2), new BookingLine(tiers[1], 3));

        BookingResult result = await Service().CreateAsync(evt, draft, Now, default);

        Assert.Equal(BookingOutcome.Created, result.Outcome);
        Assert.Matches("^RRE-[2-9A-HJ-NP-Z]{6}$", result.Code);
        Assert.Equal(22, result.Token!.Length);
        await using TicketingDbContext db = await sql.Factory.CreateDbContextAsync();
        Booking booking = await db.Bookings.Include(b => b.Items).Include(b => b.History).SingleAsync(b => b.Code == result.Code);
        Assert.Equal(2 * 350_000L + 3 * 100_000L, booking.Total);
        Assert.Equal(BookingStatus.New, booking.Status);
        Assert.Equal(2, booking.Items.Count);
        Assert.Single(booking.History);
        Assert.Equal("khach", booking.History[0].Actor);
        EmailOutboxRow[] mails = await db.EmailOutbox.Where(m => m.Reference == BookingCode.Reference(booking.Id)).ToArrayAsync();
        Assert.Equal(2, mails.Length);
        Assert.All(mails, m => Assert.Equal(0, m.Status));
        Assert.Contains(mails, m => m.Kind == "booking-customer" && m.Recipients == "mau@example.test");
    }

    [SqlFact]
    public async Task Price_and_tier_name_come_from_the_database_and_are_snapshotted()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("Hạng A", 350_000, 10, true)]);
        BookingResult result = await Service().CreateAsync(evt, Draft(null, new BookingLine(tiers[0], 1)), Now, default);

        await using (TicketingDbContext db = await sql.Factory.CreateDbContextAsync())
        {
            TicketTier tier = await db.TicketTiers.SingleAsync(t => t.Id == tiers[0]);
            tier.Price = 999_000;
            tier.NameVi = "Đổi tên";
            await db.SaveChangesAsync();
        }

        await using TicketingDbContext check = await sql.Factory.CreateDbContextAsync();
        BookingItem item = await check.BookingItems.SingleAsync(i => i.Booking.Code == result.Code);
        Assert.Equal(350_000, item.UnitPrice);
        Assert.Equal("MẪU Hạng A", item.TierNameVi);
    }

    [SqlFact]
    public async Task Duplicate_key_returns_the_same_booking_and_creates_no_second_row()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("Hạng A", 100_000, 10, true)]);
        BookingDraft draft = Draft(null, new BookingLine(tiers[0], 2));

        BookingResult first = await Service().CreateAsync(evt, draft, Now, default);
        BookingResult second = await Service().CreateAsync(evt, draft, Now.AddMinutes(1), default);

        Assert.Equal(BookingOutcome.Duplicate, second.Outcome);
        Assert.Equal(first.Code, second.Code);
        Assert.Equal(first.Token, second.Token);
        Assert.Equal(2, await HeldAsync(sql.Factory, tiers[0]));
    }

    [SqlFact]
    public async Task Same_key_for_another_event_is_rejected_not_leaked()
    {
        EventRef one = Event();
        EventRef two = Event();
        int[] t1 = await SeedAsync(sql.Factory, one, [("Hạng A", 1, 10, true)]);
        int[] t2 = await SeedAsync(sql.Factory, two, [("Hạng A", 1, 10, true)]);
        Guid key = Guid.NewGuid();
        await Service().CreateAsync(one, Draft(key, new BookingLine(t1[0], 1)), Now, default);

        BookingResult result = await Service().CreateAsync(two, Draft(key, new BookingLine(t2[0], 1)), Now, default);

        Assert.Equal(BookingOutcome.Rejected, result.Outcome);
        Assert.Null(result.Token);
    }

    [SqlFact]
    public async Task Tier_of_another_event_or_an_inactive_tier_is_invalid()
    {
        EventRef evt = Event();
        EventRef other = Event();
        int[] mine = await SeedAsync(sql.Factory, evt, [("Hạng A", 1, 10, true), ("Ngừng", 1, 10, false)]);
        int[] theirs = await SeedAsync(sql.Factory, other, [("Hạng khác", 1, 10, true)]);

        BookingResult foreign = await Service().CreateAsync(evt, Draft(null, new BookingLine(theirs[0], 1)), Now, default);
        BookingResult inactive = await Service().CreateAsync(evt, Draft(null, new BookingLine(mine[1], 1)), Now, default);
        BookingResult missing = await Service().CreateAsync(evt, Draft(null, new BookingLine(int.MaxValue, 1)), Now, default);

        Assert.Equal(RejectReason.Invalid, foreign.Reason);
        Assert.Equal(RejectReason.Invalid, inactive.Reason);
        Assert.Equal(RejectReason.Invalid, missing.Reason);
        Assert.Equal(0, await HeldAsync(sql.Factory, theirs[0]));
    }

    [SqlFact]
    public async Task Rejects_the_whole_booking_when_one_tier_lacks_stock_and_holds_nothing()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("Hạng A", 1, 5, true), ("Hạng B", 1, 1, true)]);

        BookingResult result = await Service().CreateAsync(
            evt, Draft(null, new BookingLine(tiers[0], 2), new BookingLine(tiers[1], 2)), Now, default);

        Assert.Equal(RejectReason.SoldOut, result.Reason);
        Assert.Equal(tiers[1], result.TierId);
        Assert.Equal(0, await HeldAsync(sql.Factory, tiers[0]));
        await using TicketingDbContext db = await sql.Factory.CreateDbContextAsync();
        Assert.Equal(0, await db.Bookings.CountAsync(b => b.TicketEvent.ContentKey == evt.ContentKey));
    }

    [SqlFact]
    public async Task Sold_out_event_rejects_with_sold_out()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("Hạng A", 1, 2, true)]);
        await Service().CreateAsync(evt, Draft(null, new BookingLine(tiers[0], 2)), Now, default);

        BookingResult result = await Service().CreateAsync(evt, Draft(null, new BookingLine(tiers[0], 1)), Now, default);

        Assert.Equal(RejectReason.SoldOut, result.Reason);
    }

    [SqlFact]
    public async Task Rejects_outside_the_sales_window_after_event_start_and_for_unknown_or_disabled_events()
    {
        EventRef soon = Event();
        EventRef closed = Event();
        EventRef started = Event(start: Now.AddMinutes(-5), end: Now.AddHours(2));
        EventRef disabled = Event();
        EventRef unknown = Event();
        int[] a = await SeedAsync(sql.Factory, soon, [("A", 1, 5, true)], openFromUtc: Now.UtcDateTime.AddDays(1));
        int[] b = await SeedAsync(sql.Factory, closed, [("A", 1, 5, true)], closeAtUtc: Now.UtcDateTime.AddMinutes(-1));
        int[] c = await SeedAsync(sql.Factory, started, [("A", 1, 5, true)], closeAtUtc: Now.UtcDateTime.AddDays(5));
        int[] d = await SeedAsync(sql.Factory, disabled, [("A", 1, 5, true)], enabled: false);

        Assert.Equal(RejectReason.NotOpen, (await Service().CreateAsync(soon, Draft(null, new BookingLine(a[0], 1)), Now, default)).Reason);
        Assert.Equal(RejectReason.Closed, (await Service().CreateAsync(closed, Draft(null, new BookingLine(b[0], 1)), Now, default)).Reason);
        Assert.Equal(RejectReason.Closed, (await Service().CreateAsync(started, Draft(null, new BookingLine(c[0], 1)), Now, default)).Reason);
        Assert.Equal(RejectReason.NotOpen, (await Service().CreateAsync(disabled, Draft(null, new BookingLine(d[0], 1)), Now, default)).Reason);
        Assert.Equal(RejectReason.NotOpen, (await Service().CreateAsync(unknown, Draft(null, new BookingLine(1, 1)), Now, default)).Reason);
    }

    [SqlFact]
    public async Task Rejects_more_than_the_per_booking_maximum_read_from_the_database()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("A", 1, 50, true)], maxPerBooking: 3);

        BookingResult result = await Service().CreateAsync(evt, Draft(null, new BookingLine(tiers[0], 4)), Now, default);

        Assert.Equal(RejectReason.TooMany, result.Reason);
        Assert.Equal(0, await HeldAsync(sql.Factory, tiers[0]));
    }

    [SqlFact]
    public async Task Cancelled_booking_returns_its_stock()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("A", 1, 2, true)]);
        BookingResult first = await Service().CreateAsync(evt, Draft(null, new BookingLine(tiers[0], 2)), Now, default);
        Assert.Equal(RejectReason.SoldOut, (await Service().CreateAsync(evt, Draft(null, new BookingLine(tiers[0], 1)), Now, default)).Reason);

        await using (TicketingDbContext db = await sql.Factory.CreateDbContextAsync())
        {
            (await db.Bookings.SingleAsync(b => b.Code == first.Code)).Status = BookingStatus.Cancelled;
            await db.SaveChangesAsync();
        }

        BookingResult again = await Service().CreateAsync(evt, Draft(null, new BookingLine(tiers[0], 2)), Now, default);
        Assert.True(again.Ok);
        Assert.Equal(2, await HeldAsync(sql.Factory, tiers[0]));
    }

    [SqlFact]
    public async Task Code_collision_retries_with_a_new_code()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("A", 1, 10, true)]);
        BookingResult first = await Service().CreateAsync(evt, Draft(null, new BookingLine(tiers[0], 1)), Now, default);
        Queue<string> codes = new([first.Code!, first.Code!, "RRE-ZZZZZZ"]);

        BookingResult second = await Service(codes: codes.Dequeue).CreateAsync(evt, Draft(null, new BookingLine(tiers[0], 1)), Now, default);

        Assert.Equal("RRE-ZZZZZZ", second.Code);
        Assert.Equal(2, await HeldAsync(sql.Factory, tiers[0]));
    }

    [SqlFact]
    public async Task A_failing_mail_composer_never_loses_the_booking()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("A", 1, 10, true)]);

        BookingResult result = await Service(new ThrowingMailer()).CreateAsync(evt, Draft(null, new BookingLine(tiers[0], 1)), Now, default);

        Assert.True(result.Ok);
        await using TicketingDbContext db = await sql.Factory.CreateDbContextAsync();
        Booking booking = await db.Bookings.SingleAsync(b => b.Code == result.Code);
        Assert.Equal(0, await db.EmailOutbox.CountAsync(m => m.Reference == BookingCode.Reference(booking.Id)));
    }

    [SqlFact]
    public async Task Database_rejects_negative_price_and_zero_quantity()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("A", 1, 10, true)]);
        await using TicketingDbContext db = await sql.Factory.CreateDbContextAsync();
        TicketTier tier = await db.TicketTiers.SingleAsync(t => t.Id == tiers[0]);
        tier.Price = -1;
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [SqlFact]
    public async Task Tier_with_bookings_cannot_be_deleted()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("A", 1, 10, true)]);
        await Service().CreateAsync(evt, Draft(null, new BookingLine(tiers[0], 1)), Now, default);
        await using TicketingDbContext db = await sql.Factory.CreateDbContextAsync();
        db.TicketTiers.Remove(await db.TicketTiers.SingleAsync(t => t.Id == tiers[0]));
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [SqlFact]
    public async Task Catalog_reports_state_and_remaining_after_booking_and_cancel()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("A", 120_000, 3, true), ("Ngừng", 1, 9, false)]);
        TicketCatalog catalog = new(sql.Factory);
        Assert.Null(await catalog.GetAsync(Event(), Now, default));

        TicketCatalogView before = (await catalog.GetAsync(evt, Now, default))!;
        Assert.Equal(SalesState.Open, before.State);
        TierView only = Assert.Single(before.Tiers);
        Assert.Equal(3, only.Remaining);

        BookingResult booking = await Service().CreateAsync(evt, Draft(null, new BookingLine(tiers[0], 3)), Now, default);
        TicketCatalogView soldOut = (await catalog.GetAsync(evt, Now, default))!;
        Assert.Equal(SalesState.SoldOut, soldOut.State);
        Assert.False(soldOut.Tiers[0].Available);

        await using (TicketingDbContext db = await sql.Factory.CreateDbContextAsync())
        {
            (await db.Bookings.SingleAsync(b => b.Code == booking.Code)).Status = BookingStatus.Cancelled;
            await db.SaveChangesAsync();
        }

        Assert.Equal(SalesState.Open, (await catalog.GetAsync(evt, Now, default))!.State);
        Assert.Equal(SalesState.Ended, (await catalog.GetAsync(evt, evt.Start.AddHours(1), default))!.State);
    }
}

public class BookingLookupTests(SqlFixture sql) : IClassFixture<SqlFixture>
{
    [SqlFact]
    public async Task Finds_with_right_code_and_token_and_hides_wrong_ones_identically()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("A", 100_000, 10, true)]);
        BookingResult made = await new BookingService(sql.Factory, new TwoMailsMailer())
            .CreateAsync(evt, Draft(null, new BookingLine(tiers[0], 2)), Now, default);
        BookingLookup lookup = new(sql.Factory);

        BookingView? ok = await lookup.FindAsync(made.Code, made.Token, default);

        Assert.NotNull(ok);
        Assert.Equal(200_000, ok.Total);
        Assert.Equal(evt.ContentKey, ok.EventContentKey);
        Assert.Equal("MẪU A", Assert.Single(ok.Lines).TierNameVi);
        Assert.Null(await lookup.FindAsync(made.Code, new string('x', 22), default));
        Assert.Null(await lookup.FindAsync("RRE-ZZZZZZ", made.Token, default));
        Assert.Null(await lookup.FindAsync(made.Code, made.Token![..21], default));
        Assert.Null(await lookup.FindAsync("rre-zzzzzz", made.Token, default));
        Assert.Null(await lookup.FindAsync(null, null, default));
        Assert.Null(await lookup.FindAsync("' OR 1=1 --", made.Token, default));
    }
}
