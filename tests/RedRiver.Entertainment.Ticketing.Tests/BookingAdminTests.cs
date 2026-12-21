using Microsoft.EntityFrameworkCore;
using RedRiver.Entertainment.Ticketing.Model;
using RedRiver.Entertainment.Ticketing.Rules;
using RedRiver.Entertainment.Ticketing.Services;
using static RedRiver.Entertainment.Ticketing.Tests.TicketData;

namespace RedRiver.Entertainment.Ticketing.Tests;

public class BookingAdminTests(SqlFixture sql) : IClassFixture<SqlFixture>
{
    private BookingAdmin Admin() => new(sql.Factory);

    private BookingService Service() => new(sql.Factory, new TwoMailsMailer());

    private async Task<(EventRef Evt, int[] Tiers, BookingResult Booking, int BookingId)> OneBookingAsync(int quantity = 2)
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("A", 100_000, 10, true), ("B", 50_000, 5, true)]);
        BookingResult booking = await Service().CreateAsync(evt, Draft(null, new BookingLine(tiers[0], quantity)), Now, default);
        await using TicketingDbContext db = await sql.Factory.CreateDbContextAsync();
        int id = await db.Bookings.Where(b => b.Code == booking.Code).Select(b => b.Id).SingleAsync();
        return (evt, tiers, booking, id);
    }

    [SqlFact]
    public async Task Cannot_reduce_capacity_below_held_quantity()
    {
        (EventRef evt, int[] tiers, _, _) = await OneBookingAsync(4);
        int eventId = await Admin().EnsureEventAsync(evt.ContentKey, Now.UtcDateTime, default);

        AdminResult below = await Admin().SaveTierAsync(eventId, new TierEdit(tiers[0], "A", "A", null, null, 100_000, 3, 0, true), Now.UtcDateTime, default);
        AdminResult equal = await Admin().SaveTierAsync(eventId, new TierEdit(tiers[0], "A", "A", null, null, 100_000, 4, 0, true), Now.UtcDateTime, default);

        Assert.Equal(AdminError.Capacity, below.Error);
        Assert.True(equal.Ok);
    }

    [SqlFact]
    public async Task Cannot_delete_tier_with_bookings_only_deactivate()
    {
        (EventRef evt, int[] tiers, _, _) = await OneBookingAsync();
        int eventId = await Admin().EnsureEventAsync(evt.ContentKey, Now.UtcDateTime, default);

        Assert.Equal(AdminError.HasBookings, (await Admin().DeleteTierAsync(eventId, tiers[0], default)).Error);
        Assert.True((await Admin().DeleteTierAsync(eventId, tiers[1], default)).Ok);
        Assert.True((await Admin().SaveTierAsync(eventId, new TierEdit(tiers[0], "A", "A", null, null, 100_000, 10, 0, false), Now.UtcDateTime, default)).Ok);
        EventDetail detail = (await Admin().GetEventAsync(eventId, default))!;
        TierDetail tier = Assert.Single(detail.Tiers);
        Assert.False(tier.IsActive);
        Assert.True(tier.HasBookings);
    }

    [SqlFact]
    public async Task Price_change_does_not_change_existing_booking_items()
    {
        (EventRef evt, int[] tiers, BookingResult booking, int id) = await OneBookingAsync();
        int eventId = await Admin().EnsureEventAsync(evt.ContentKey, Now.UtcDateTime, default);

        await Admin().SaveTierAsync(eventId, new TierEdit(tiers[0], "Đổi tên", "Renamed", null, null, 999_000, 10, 0, true), Now.UtcDateTime, default);

        BookingDetail detail = (await Admin().GetAsync(id, default))!;
        Assert.Equal(100_000, detail.Lines[0].UnitPrice);
        Assert.Equal("MẪU A", detail.Lines[0].TierNameVi);
        Assert.Equal(200_000, detail.Total);
        BookingResult next = await Service().CreateAsync(evt, Draft(null, new BookingLine(tiers[0], 1)), Now, default);
        await using TicketingDbContext db = await sql.Factory.CreateDbContextAsync();
        Assert.Equal(999_000, (await db.Bookings.SingleAsync(b => b.Code == next.Code)).Total);
        Assert.NotNull(booking.Code);
    }

    [SqlFact]
    public async Task ChangeStatus_writes_history_in_same_transaction_and_cancel_frees_stock()
    {
        (EventRef _, int[] tiers, _, int id) = await OneBookingAsync(3);

        AdminResult contacted = await Admin().ChangeStatusAsync(id, BookingStatus.New, BookingStatus.Contacted, "Đã gọi", "nhan-vien-1", Now.UtcDateTime, default);
        AdminResult cancelled = await Admin().ChangeStatusAsync(id, BookingStatus.Contacted, BookingStatus.Cancelled, null, "nhan-vien-1", Now.UtcDateTime, default);

        Assert.True(contacted.Ok);
        Assert.True(cancelled.Ok);
        BookingDetail detail = (await Admin().GetAsync(id, default))!;
        Assert.Equal(BookingStatus.Cancelled, detail.Status);
        Assert.Equal([null, BookingStatus.New, BookingStatus.Contacted], detail.History.Select(h => h.From));
        Assert.Equal("nhan-vien-1", detail.History[^1].Actor);
        Assert.Equal("Đã gọi", detail.History[1].Note);
        Assert.Equal(0, await HeldAsync(sql.Factory, tiers[0]));
    }

    [SqlFact]
    public async Task Invalid_transition_is_rejected_and_state_unchanged()
    {
        (_, _, _, int id) = await OneBookingAsync();
        await Admin().ChangeStatusAsync(id, BookingStatus.New, BookingStatus.Paid, null, "a", Now.UtcDateTime, default);

        AdminResult back = await Admin().ChangeStatusAsync(id, BookingStatus.Paid, BookingStatus.New, null, "a", Now.UtcDateTime, default);
        AdminResult noNote = await Admin().ChangeStatusAsync(id, BookingStatus.Paid, BookingStatus.Cancelled, "  ", "a", Now.UtcDateTime, default);
        AdminResult stale = await Admin().ChangeStatusAsync(id, BookingStatus.New, BookingStatus.Cancelled, "x", "a", Now.UtcDateTime, default);

        Assert.Equal(AdminError.Transition, back.Error);
        Assert.Equal(AdminError.NoteRequired, noNote.Error);
        Assert.Equal(AdminError.Stale, stale.Error);
        BookingDetail detail = (await Admin().GetAsync(id, default))!;
        Assert.Equal(BookingStatus.Paid, detail.Status);
        Assert.Equal(2, detail.History.Count);
        Assert.Equal(AdminResult.Fail(AdminError.NotFound), await Admin().ChangeStatusAsync(int.MaxValue, BookingStatus.New, BookingStatus.Paid, null, "a", Now.UtcDateTime, default));
    }

    [SqlFact]
    public async Task Paid_can_be_cancelled_only_with_a_note()
    {
        (_, _, _, int id) = await OneBookingAsync();
        await Admin().ChangeStatusAsync(id, BookingStatus.New, BookingStatus.Paid, null, "a", Now.UtcDateTime, default);
        Assert.True((await Admin().ChangeStatusAsync(id, BookingStatus.Paid, BookingStatus.Cancelled, "Hoàn tiền", "a", Now.UtcDateTime, default)).Ok);
    }

    [SqlFact]
    public async Task Stats_sum_orders_tickets_and_revenue_by_status()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("A", 100_000, 50, true)]);
        List<int> ids = [];
        foreach (int quantity in new[] { 1, 2, 3 })
        {
            await Service().CreateAsync(evt, Draft(null, new BookingLine(tiers[0], quantity)), Now, default);
        }

        await using (TicketingDbContext db = await sql.Factory.CreateDbContextAsync())
        {
            ids = await db.Bookings.Where(b => b.TicketEvent.ContentKey == evt.ContentKey).OrderBy(b => b.Id).Select(b => b.Id).ToListAsync();
        }

        await Admin().ChangeStatusAsync(ids[1], BookingStatus.New, BookingStatus.Paid, null, "a", Now.UtcDateTime, default);
        await Admin().ChangeStatusAsync(ids[2], BookingStatus.New, BookingStatus.Cancelled, null, "a", Now.UtcDateTime, default);
        int eventId = await Admin().EnsureEventAsync(evt.ContentKey, Now.UtcDateTime, default);

        IReadOnlyList<StatusStat> stats = await Admin().StatsAsync(eventId, default);

        Assert.Equal(new StatusStat(BookingStatus.New, 1, 1, 100_000), stats.Single(s => s.Status == BookingStatus.New));
        Assert.Equal(new StatusStat(BookingStatus.Paid, 1, 2, 200_000), stats.Single(s => s.Status == BookingStatus.Paid));
        Assert.Equal(new StatusStat(BookingStatus.Cancelled, 1, 3, 300_000), stats.Single(s => s.Status == BookingStatus.Cancelled));
        Assert.Equal(new StatusStat(BookingStatus.Contacted, 0, 0, 0), stats.Single(s => s.Status == BookingStatus.Contacted));
    }

    [SqlFact]
    public async Task List_filters_searches_pages_and_export_respects_the_filter()
    {
        EventRef one = Event();
        EventRef two = Event();
        int[] t1 = await SeedAsync(sql.Factory, one, [("A", 1, 100, true)]);
        int[] t2 = await SeedAsync(sql.Factory, two, [("A", 1, 100, true)]);
        for (int i = 0; i < 23; i++)
        {
            await Service().CreateAsync(one, Draft(null, new BookingLine(t1[0], 1)) with { Phone = $"09000000{i:00}" }, Now.AddMinutes(i), default);
        }

        BookingResult other = await Service().CreateAsync(two, Draft(null, new BookingLine(t2[0], 1)) with { Name = "MẪU Người_khác%" }, Now, default);
        int idOne = await Admin().EnsureEventAsync(one.ContentKey, Now.UtcDateTime, default);
        int idTwo = await Admin().EnsureEventAsync(two.ContentKey, Now.UtcDateTime, default);

        BookingPage first = await Admin().ListAsync(new BookingFilter(idOne, null, null, null, null, 1), default);
        BookingPage second = await Admin().ListAsync(new BookingFilter(idOne, null, null, null, null, 2), default);
        BookingPage beyond = await Admin().ListAsync(new BookingFilter(idOne, null, null, null, null, 99), default);
        BookingPage byPhone = await Admin().ListAsync(new BookingFilter(idOne, null, null, null, "0900000005", 1), default);
        BookingPage byCode = await Admin().ListAsync(new BookingFilter(null, null, null, null, other.Code, 1), default);
        BookingPage wildcard = await Admin().ListAsync(new BookingFilter(null, null, null, null, "%", 1), default);
        BookingPage underscore = await Admin().ListAsync(new BookingFilter(idTwo, null, null, null, "Người_khác%", 1), default);
        BookingPage byStatus = await Admin().ListAsync(new BookingFilter(idOne, BookingStatus.Paid, null, null, null, 1), default);
        IReadOnlyList<BookingRow> exported = await Admin().ListAllAsync(new BookingFilter(idTwo, null, null, null, null, 1), 5000, default);

        Assert.Equal(23, first.Total);
        Assert.Equal(20, first.Rows.Count);
        Assert.Equal(3, second.Rows.Count);
        Assert.Equal(2, beyond.Page);
        Assert.Equal(3, beyond.Rows.Count);
        Assert.Single(byPhone.Rows);
        Assert.Equal(other.Code, Assert.Single(byCode.Rows).Code);
        Assert.Equal(1, wildcard.Total); // chỉ đơn có dấu % thật trong tên, không phải mọi đơn
        Assert.Equal(1, underscore.Total);
        Assert.Equal(0, byStatus.Total);
        Assert.Equal(other.Code, Assert.Single(exported).Code);
        Assert.True(first.Rows[0].CreatedUtc >= first.Rows[^1].CreatedUtc);
    }

    [SqlFact]
    public async Task Date_filter_uses_vietnam_day_boundaries()
    {
        EventRef evt = Event();
        int[] tiers = await SeedAsync(sql.Factory, evt, [("A", 1, 100, true)]);
        // 21/12/2026 00:30 giờ VN = 20/12 17:30 UTC; 21/12 23:30 giờ VN = 21/12 16:30 UTC.
        DateTimeOffset early = new(2026, 12, 21, 0, 30, 0, TimeSpan.FromHours(7));
        DateTimeOffset late = new(2026, 12, 21, 23, 30, 0, TimeSpan.FromHours(7));
        await Service().CreateAsync(evt, Draft(null, new BookingLine(tiers[0], 1)), early, default);
        await Service().CreateAsync(evt, Draft(null, new BookingLine(tiers[0], 1)), late, default);
        int eventId = await Admin().EnsureEventAsync(evt.ContentKey, Now.UtcDateTime, default);
        DateOnly day = new(2026, 12, 21);

        BookingPage page = await Admin().ListAsync(new BookingFilter(eventId, null, day, day, null, 1), default);
        BookingPage before = await Admin().ListAsync(new BookingFilter(eventId, null, null, day.AddDays(-1), null, 1), default);

        Assert.Equal(2, page.Total);
        Assert.Equal(0, before.Total);
    }

    [SqlFact]
    public async Task Resend_resets_only_failed_booking_mails()
    {
        (_, _, _, int id) = await OneBookingAsync();
        await using (TicketingDbContext db = await sql.Factory.CreateDbContextAsync())
        {
            Guid reference = BookingCode.Reference(id);
            EmailOutboxRow[] rows = await db.EmailOutbox.Where(m => m.Reference == reference).OrderBy(m => m.Kind).ToArrayAsync();
            rows[0].Status = 3;
            rows[0].Attempts = 4;
            rows[0].ErrorCode = "SocketException";
            rows[1].Status = 2;
            await db.SaveChangesAsync();
        }

        Assert.True(await Admin().FailedEmailCountAsync(default) >= 1);
        int reset = await Admin().ResendEmailAsync(id, Now.UtcDateTime, default);

        Assert.Equal(1, reset);
        BookingDetail detail = (await Admin().GetAsync(id, default))!;
        Assert.Contains(detail.Emails, e => e.Status == 0 && e.Attempts == 0 && e.ErrorCode is null);
        Assert.Contains(detail.Emails, e => e.Status == 2);
        Assert.Equal(0, await Admin().ResendEmailAsync(id, Now.UtcDateTime, default));
    }

    [SqlFact]
    public async Task Config_validation_rejects_bad_limits_and_dates()
    {
        EventRef evt = Event();
        int eventId = await Admin().EnsureEventAsync(evt.ContentKey, Now.UtcDateTime, default);
        DateTime t = Now.UtcDateTime;

        Assert.Equal(AdminError.Invalid, (await Admin().SaveConfigAsync(eventId, new ConfigEdit(true, null, null, 0, null, null), t, default)).Error);
        Assert.Equal(AdminError.Invalid, (await Admin().SaveConfigAsync(eventId, new ConfigEdit(true, null, null, 101, null, null), t, default)).Error);
        Assert.Equal(AdminError.Invalid, (await Admin().SaveConfigAsync(eventId, new ConfigEdit(true, t, t, 5, null, null), t, default)).Error);
        Assert.Equal(AdminError.NotFound, (await Admin().SaveConfigAsync(int.MaxValue, new ConfigEdit(true, null, null, 5, null, null), t, default)).Error);
        Assert.True((await Admin().SaveConfigAsync(eventId, new ConfigEdit(true, t, t.AddDays(1), 5, " MẪU ", null), t, default)).Ok);
        EventDetail detail = (await Admin().GetEventAsync(eventId, default))!;
        Assert.Equal("MẪU", detail.PaymentNoteVi);
        Assert.Null(detail.PaymentNoteEn);
        Assert.Equal(await Admin().EnsureEventAsync(evt.ContentKey, t, default), eventId);
    }

    [SqlFact]
    public async Task Tier_validation_rejects_empty_names_negative_price_and_foreign_tier()
    {
        EventRef evt = Event();
        EventRef other = Event();
        int[] foreign = await SeedAsync(sql.Factory, other, [("A", 1, 5, true)]);
        int eventId = await Admin().EnsureEventAsync(evt.ContentKey, Now.UtcDateTime, default);
        DateTime t = Now.UtcDateTime;

        Assert.Equal(AdminError.Invalid, (await Admin().SaveTierAsync(eventId, new TierEdit(null, " ", "A", null, null, 1, 1, 0, true), t, default)).Error);
        Assert.Equal(AdminError.Invalid, (await Admin().SaveTierAsync(eventId, new TierEdit(null, "A", "A", null, null, -1, 1, 0, true), t, default)).Error);
        Assert.Equal(AdminError.Invalid, (await Admin().SaveTierAsync(eventId, new TierEdit(null, "A", "A", null, null, 1, -1, 0, true), t, default)).Error);
        Assert.Equal(AdminError.NotFound, (await Admin().SaveTierAsync(eventId, new TierEdit(foreign[0], "A", "A", null, null, 1, 5, 0, true), t, default)).Error);
        Assert.Equal(AdminError.NotFound, (await Admin().DeleteTierAsync(eventId, foreign[0], default)).Error);
        AdminResult created = await Admin().SaveTierAsync(eventId, new TierEdit(null, "Mới", "New", "mô tả", null, 0, 5, 2, true), t, default);
        Assert.True(created.Ok);
        Assert.Equal(0, (await Admin().GetEventAsync(eventId, default))!.Tiers.Single().Price);
    }
}
