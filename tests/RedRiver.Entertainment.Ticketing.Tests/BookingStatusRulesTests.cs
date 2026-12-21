using RedRiver.Entertainment.Ticketing.Model;
using RedRiver.Entertainment.Ticketing.Rules;

namespace RedRiver.Entertainment.Ticketing.Tests;

public class BookingStatusRulesTests
{
    [Theory]
    [InlineData(BookingStatus.New, BookingStatus.Contacted)]
    [InlineData(BookingStatus.New, BookingStatus.Paid)]
    [InlineData(BookingStatus.Contacted, BookingStatus.Paid)]
    [InlineData(BookingStatus.New, BookingStatus.Cancelled)]
    [InlineData(BookingStatus.Contacted, BookingStatus.Cancelled)]
    public void Allowed_moves(BookingStatus from, BookingStatus to) =>
        Assert.True(BookingStatusRules.CanMove(from, to, null));

    [Theory]
    [InlineData(BookingStatus.Contacted, BookingStatus.New)]
    [InlineData(BookingStatus.Paid, BookingStatus.New)]
    [InlineData(BookingStatus.Paid, BookingStatus.Contacted)]
    [InlineData(BookingStatus.New, BookingStatus.New)]
    [InlineData(BookingStatus.Paid, BookingStatus.Paid)]
    public void Disallowed_moves(BookingStatus from, BookingStatus to) =>
        Assert.False(BookingStatusRules.CanMove(from, to, "ghi chú"));

    [Fact]
    public void Paid_to_cancelled_requires_a_note()
    {
        Assert.False(BookingStatusRules.CanMove(BookingStatus.Paid, BookingStatus.Cancelled, null));
        Assert.False(BookingStatusRules.CanMove(BookingStatus.Paid, BookingStatus.Cancelled, "   "));
        Assert.True(BookingStatusRules.CanMove(BookingStatus.Paid, BookingStatus.Cancelled, "Hoàn tiền"));
    }

    [Theory]
    [InlineData(BookingStatus.New)]
    [InlineData(BookingStatus.Contacted)]
    [InlineData(BookingStatus.Paid)]
    [InlineData(BookingStatus.Cancelled)]
    public void Cancelled_is_terminal(BookingStatus to) =>
        Assert.False(BookingStatusRules.CanMove(BookingStatus.Cancelled, to, "ghi chú"));

    [Fact]
    public void Only_cancelled_bookings_release_stock()
    {
        Assert.True(BookingStatusRules.HoldsStock(BookingStatus.New));
        Assert.True(BookingStatusRules.HoldsStock(BookingStatus.Contacted));
        Assert.True(BookingStatusRules.HoldsStock(BookingStatus.Paid));
        Assert.False(BookingStatusRules.HoldsStock(BookingStatus.Cancelled));
    }
}
