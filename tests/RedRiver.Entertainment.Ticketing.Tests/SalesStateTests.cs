using RedRiver.Entertainment.Ticketing.Rules;

namespace RedRiver.Entertainment.Ticketing.Tests;

public class SalesStateTests
{
    private static readonly DateTimeOffset _start = new(2027, 1, 16, 20, 0, 0, TimeSpan.FromHours(7));
    private static readonly DateTimeOffset _now = new(2026, 12, 21, 12, 0, 0, TimeSpan.FromHours(7));

    private static SalesConfig Config(bool enabled = true, DateTime? open = null, DateTime? close = null) =>
        new(enabled, open, close);

    private static TierStock[] Tiers(int capacity = 10, int held = 0, bool active = true) =>
        [new TierStock(1, active, capacity, held)];

    private static SalesState Eval(SalesConfig? config, TierStock[] tiers, DateTimeOffset? now = null, DateTimeOffset? end = null) =>
        SalesRules.Evaluate(config, tiers, _start, end, now ?? _now);

    [Fact]
    public void Not_configured_without_config() => Assert.Equal(SalesState.NotConfigured, Eval(null, Tiers()));

    [Fact]
    public void Not_configured_when_disabled() => Assert.Equal(SalesState.NotConfigured, Eval(Config(enabled: false), Tiers()));

    [Fact]
    public void Not_configured_without_an_active_tier()
    {
        Assert.Equal(SalesState.NotConfigured, Eval(Config(), []));
        Assert.Equal(SalesState.NotConfigured, Eval(Config(), Tiers(active: false)));
    }

    [Fact]
    public void Soon_before_open_time() =>
        Assert.Equal(SalesState.Soon, Eval(Config(open: _now.UtcDateTime.AddDays(1)), Tiers()));

    [Fact]
    public void Open_in_the_window_with_stock() =>
        Assert.Equal(SalesState.Open, Eval(Config(open: _now.UtcDateTime.AddDays(-1), close: _now.UtcDateTime.AddDays(1)), Tiers()));

    [Fact]
    public void Open_when_no_limits() => Assert.Equal(SalesState.Open, Eval(Config(), Tiers()));

    [Fact]
    public void Closed_after_close_time() =>
        Assert.Equal(SalesState.Closed, Eval(Config(close: _now.UtcDateTime.AddMinutes(-1)), Tiers()));

    [Fact]
    public void Closed_at_exact_close_time() =>
        Assert.Equal(SalesState.Closed, Eval(Config(close: _now.UtcDateTime), Tiers()));

    [Fact]
    public void Closed_when_event_started_even_if_close_time_is_later()
    {
        DateTimeOffset during = _start.AddMinutes(30);
        Assert.Equal(SalesState.Closed, Eval(Config(close: _start.UtcDateTime.AddDays(1)), Tiers(), during, end: _start.AddHours(3)));
    }

    [Fact]
    public void Ended_after_event_end() =>
        Assert.Equal(SalesState.Ended, Eval(Config(), Tiers(), _start.AddHours(4), end: _start.AddHours(3)));

    [Fact]
    public void Ended_after_start_when_event_has_no_end() =>
        Assert.Equal(SalesState.Ended, Eval(Config(), Tiers(), _start.AddMinutes(1)));

    [Fact]
    public void Ended_wins_even_when_not_configured() =>
        Assert.Equal(SalesState.Ended, Eval(null, [], _start.AddDays(1)));

    [Fact]
    public void Sold_out_only_when_every_active_tier_has_none_left() =>
        Assert.Equal(SalesState.SoldOut, Eval(Config(), [new TierStock(1, true, 5, 5), new TierStock(2, true, 3, 3)]));

    [Fact]
    public void Open_when_one_active_tier_still_has_stock() =>
        Assert.Equal(SalesState.Open, Eval(Config(), [new TierStock(1, true, 5, 5), new TierStock(2, true, 3, 2)]));

    [Fact]
    public void Inactive_tier_stock_does_not_keep_sales_open() =>
        Assert.Equal(SalesState.SoldOut, Eval(Config(), [new TierStock(1, true, 5, 5), new TierStock(2, false, 9, 0)]));

    [Fact]
    public void Soon_wins_over_sold_out_before_open_time() =>
        Assert.Equal(SalesState.Soon, Eval(Config(open: _now.UtcDateTime.AddDays(1)), Tiers(capacity: 1, held: 1)));

    [Fact]
    public void Remaining_is_never_negative() => Assert.Equal(0, new TierStock(1, true, 3, 5).Remaining);
}
