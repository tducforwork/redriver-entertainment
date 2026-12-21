using RedRiver.Entertainment.Ticketing.Rules;

namespace RedRiver.Entertainment.Ticketing.Tests;

public class BookingTotalsTests
{
    [Fact]
    public void Sums_price_times_quantity() =>
        Assert.Equal(2 * 350_000L + 3 * 100_000L, BookingTotals.Sum([(350_000L, 2), (100_000L, 3)]));

    [Fact]
    public void Free_tickets_total_zero() => Assert.Equal(0, BookingTotals.Sum([(0L, 5)]));

    [Fact]
    public void Empty_is_zero() => Assert.Equal(0, BookingTotals.Sum([]));

    [Fact]
    public void Does_not_overflow_int_range() =>
        Assert.Equal(10L * 5_000_000_000L, BookingTotals.Sum([(5_000_000_000L, 10)]));

    [Fact]
    public void Overflow_of_long_throws() =>
        Assert.Throws<OverflowException>(() => BookingTotals.Sum([(long.MaxValue, 2)]));
}
