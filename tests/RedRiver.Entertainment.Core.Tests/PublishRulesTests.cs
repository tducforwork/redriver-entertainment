using RedRiver.Entertainment.Core.Content;

namespace RedRiver.Entertainment.Core.Tests;

public class PublishRulesTests
{
    private static readonly DateTime _start = new(2027, 1, 16, 20, 0, 0);

    [Fact]
    public void End_must_be_after_start() => Assert.NotNull(PublishRules.EventTimes(_start, _start, null));

    [Fact]
    public void Doors_must_not_open_after_start() =>
        Assert.NotNull(PublishRules.EventTimes(_start, _start.AddHours(2), _start.AddMinutes(1)));

    [Fact]
    public void Valid_times_pass()
    {
        Assert.Null(PublishRules.EventTimes(_start, _start.AddHours(2), _start));
        Assert.Null(PublishRules.EventTimes(_start, _start.AddHours(2), null));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("www.abc.vn")]
    [InlineData("/ve")]
    [InlineData("javascript:alert(1)")]
    [InlineData("ftp://abc.vn")]
    public void External_mode_rejects_bad_link(string? url) =>
        Assert.NotNull(PublishRules.ExternalTicket(PublishRules.ExternalMode, url));

    [Fact]
    public void External_mode_accepts_web_link_and_other_modes_ignore_it()
    {
        Assert.Null(PublishRules.ExternalTicket(PublishRules.ExternalMode, "https://ticketbox.vn/a"));
        Assert.Null(PublishRules.ExternalTicket("Không bán vé", null));
    }

    [Fact]
    public void Partner_not_allowed_is_named()
    {
        Assert.Contains("B", PublishRules.PartnersNotAllowed([("A", true), ("B", false)]));
        Assert.Null(PublishRules.PartnersNotAllowed([("A", true)]));
    }
}
