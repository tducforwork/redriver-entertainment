using RedRiver.Entertainment.Core.Security;

namespace RedRiver.Entertainment.Core.Tests;

public class TicketAccessTests
{
    [Fact]
    public void Administrator_can_manage() =>
        Assert.Equal(TicketAccessLevel.Manage, TicketAccess.For(["admin"]));

    [Fact]
    public void Ticket_manager_can_manage() =>
        Assert.Equal(TicketAccessLevel.Manage, TicketAccess.For(["rrTicketManager"]));

    [Fact]
    public void Ticket_viewer_can_only_view() =>
        Assert.Equal(TicketAccessLevel.View, TicketAccess.For(["rrTicketViewer"]));

    [Fact]
    public void Manager_wins_when_user_has_both_groups() =>
        Assert.Equal(TicketAccessLevel.Manage, TicketAccess.For(["rrTicketViewer", "rrTicketManager"]));

    [Theory]
    [InlineData("rrEditor")]
    [InlineData("rrReviewer")]
    [InlineData("rrConsult")]
    [InlineData("sensitiveData")]
    [InlineData("writer")]
    public void Other_groups_have_no_access(string alias) =>
        Assert.Equal(TicketAccessLevel.None, TicketAccess.For([alias]));

    [Fact]
    public void No_groups_means_no_access() => Assert.Equal(TicketAccessLevel.None, TicketAccess.For([]));

    [Fact]
    public void Alias_must_match_exactly() =>
        Assert.Equal(TicketAccessLevel.None, TicketAccess.For(["RRTICKETMANAGER", "Admin"]));

    [Fact]
    public void Level_ordering_lets_manage_satisfy_view() =>
        Assert.True(TicketAccessLevel.Manage >= TicketAccessLevel.View);
}
