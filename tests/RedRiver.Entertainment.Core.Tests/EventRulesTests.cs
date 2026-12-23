using RedRiver.Entertainment.Core.Events;

namespace RedRiver.Entertainment.Core.Tests;

public class EventRulesTests
{
    private static readonly DateTimeOffset _start = new(2027, 1, 16, 20, 0, 0, TimeSpan.FromHours(7));
    private static readonly DateTimeOffset _end = _start.AddHours(2);

    private static EventState At(
        DateTimeOffset now,
        string? mode = "Không bán vé",
        string? noTicket = null,
        string? url = null,
        bool countdown = true,
        bool hasEnd = true) =>
        EventRules.Evaluate(new EventInput(_start, hasEnd ? _end : null, mode, noTicket, url, countdown), now);

    [Fact]
    public void Ended_event_is_past_exactly_at_end()
    {
        EventState state = At(_end);
        Assert.True(state.IsPast);
        Assert.Equal(TicketBadge.Past, state.Badge);
        Assert.Equal(TicketBlock.Ended, state.Block);
        Assert.False(At(_end.AddMinutes(-1)).IsPast);
    }

    [Fact]
    public void Past_beats_external_link()
    {
        EventState state = At(_end, "Liên kết ngoài", url: "https://ve.example/x");
        Assert.Equal(TicketBlock.Ended, state.Block);
        Assert.Null(state.TicketUrl);
    }

    [Fact]
    public void Countdown_runs_only_before_start_and_when_enabled()
    {
        Assert.Equal(_start, At(_start.AddMinutes(-1)).CountdownTo);
        Assert.Null(At(_start).CountdownTo);
        Assert.Null(At(_start.AddDays(-1), countdown: false).CountdownTo);
    }

    [Theory]
    [InlineData(null, TicketBlock.Hidden)]
    [InlineData("Không hiện gì", TicketBlock.Hidden)]
    [InlineData("Vào cửa tự do", TicketBlock.FreeEntry)]
    [InlineData("Nút liên hệ", TicketBlock.Contact)]
    public void No_ticket_mode_follows_editor_choice(string? choice, TicketBlock expected)
    {
        EventState state = At(_start.AddDays(-1), noTicket: choice);
        Assert.Equal(TicketBadge.NoTicket, state.Badge);
        Assert.Equal(expected, state.Block);
    }

    [Theory]
    [InlineData(BookingPhase.Soon, TicketBadge.Soon)]
    [InlineData(BookingPhase.Open, TicketBadge.Open)]
    [InlineData(BookingPhase.SoldOut, TicketBadge.SoldOut)]
    [InlineData(BookingPhase.Closed, TicketBadge.Closed)]
    public void Booking_phase_replaces_contact_block_in_website_mode(BookingPhase phase, TicketBadge badge)
    {
        EventState state = EventRules.WithBooking(At(_start.AddDays(-1), "Đặt chỗ trên website"), "Đặt chỗ trên website", phase);
        Assert.Equal(TicketBlock.Booking, state.Block);
        Assert.Equal(badge, state.Badge);
        Assert.False(state.IsPast);
    }

    [Fact]
    public void Booking_phase_never_changes_past_other_modes_or_unconfigured_events()
    {
        EventState past = At(_end, "Đặt chỗ trên website");
        Assert.Equal(past, EventRules.WithBooking(past, "Đặt chỗ trên website", BookingPhase.Open));
        EventState external = At(_start.AddDays(-1), "Liên kết ngoài", url: "https://ve.example/x");
        Assert.Equal(external, EventRules.WithBooking(external, "Liên kết ngoài", BookingPhase.Open));
        EventState website = At(_start.AddDays(-1), "Đặt chỗ trên website");
        Assert.Equal(website, EventRules.WithBooking(website, "Đặt chỗ trên website", null));
        Assert.Equal(TicketBlock.Contact, website.Block);
    }

    [Fact]
    public void Website_booking_shows_soon_and_contact_until_phase_8()
    {
        EventState state = At(_start.AddDays(-1), "Đặt chỗ trên website");
        Assert.Equal(TicketBadge.Enquiry, state.Badge);
        Assert.Equal(TicketBlock.Contact, state.Block);
    }

    [Fact]
    public void External_mode_links_out()
    {
        EventState state = At(_start.AddDays(-1), "Liên kết ngoài", url: "https://ve.example/x");
        Assert.Equal(TicketBadge.External, state.Badge);
        Assert.Equal(TicketBlock.External, state.Block);
        Assert.Equal("https://ve.example/x", state.TicketUrl);
    }

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("www.abc.vn")]
    [InlineData("  ")]
    [InlineData(null)]
    public void External_mode_with_bad_url_falls_back_to_contact(string? url)
    {
        EventState state = At(_start.AddDays(-1), "Liên kết ngoài", url: url);
        Assert.Equal(TicketBlock.Contact, state.Block);
        Assert.Null(state.TicketUrl);
    }

    [Fact]
    public void Missing_end_uses_start()
    {
        Assert.True(At(_start, hasEnd: false).IsPast);
        Assert.False(At(_start.AddMinutes(-1), hasEnd: false).IsPast);
    }

    [Fact]
    public void Empty_picker_date_is_null_and_others_are_vietnam_time()
    {
        Assert.Null(EventRules.Local(default));
        Assert.Equal(_start, EventRules.Local(new DateTime(2027, 1, 16, 20, 0, 0, DateTimeKind.Utc)));
    }

    [Fact]
    public void Upcoming_drops_ended_and_undated_sorts_by_start_and_takes_three()
    {
        (string Name, DateTimeOffset? Start)[] events =
        [
            ("d", _start.AddDays(4)),
            ("a", _start.AddDays(1)),
            ("old", _start.AddDays(-9)),
            ("undated", null),
            ("c", _start.AddDays(3)),
            ("b", _start.AddDays(2)),
        ];

        IReadOnlyList<(string Name, DateTimeOffset? Start)> result =
            EventRules.Upcoming(events, e => e.Start, e => e.Start?.AddHours(2), _start);

        Assert.Equal(["a", "b", "c"], result.Select(e => e.Name));
    }

    private sealed record Item(string Name, DateTimeOffset? Start, DateTimeOffset? End = null, bool Star = false);

    private static string? Featured(DateTimeOffset now, params Item[] items) =>
        EventRules.Featured(items, i => i.Star, i => i.Start, i => i.End, now)?.Name;

    [Fact]
    public void Featured_is_nearest_starred_event_not_yet_ended()
    {
        Item plain = new("plain", _start.AddDays(-1), _start.AddDays(5));
        Item later = new("later", _start.AddDays(7), Star: true);
        Item running = new("running", _start, _end, true);
        Assert.Equal("running", Featured(_start.AddMinutes(1), plain, later, running));
        Assert.Equal("later", Featured(_end, plain, later, running));
        Assert.Null(Featured(_start, plain, new Item("no-date", null, Star: true)));
    }

    [Fact]
    public void Held_lists_ended_events_newest_first()
    {
        Item[] all =
        [
            new("old", _start.AddDays(-30)),
            new("recent", _start, _end),
            new("future", _start.AddDays(30)),
            new("no-date", null),
        ];
        Assert.Equal(["recent", "old"], EventRules.Held(all, i => i.Start, i => i.End, _end).Select(i => i.Name));
        Assert.Equal(["old"], EventRules.Held(all, i => i.Start, i => i.End, _end.AddMinutes(-1)).Select(i => i.Name));
        Assert.Single(EventRules.Held(all, i => i.Start, i => i.End, _end, take: 1));
    }
}
