using RedRiver.Entertainment.Core.Site;

namespace RedRiver.Entertainment.Core.Tests;

public class AnalyticsCodesTests
{
    [Theory]
    [InlineData(" g-abc123def4 ", "G-ABC123DEF4")]
    [InlineData("UA-12345-1", null)]
    [InlineData("G-ABC\"><script>", null)]
    [InlineData("G-ABC1234\n", "G-ABC1234")]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void Only_ga4_ids_pass(string? input, string? expected) =>
        Assert.Equal(expected, AnalyticsCodes.From(true, input, null, null).AnalyticsId);

    [Theory]
    [InlineData("GTM-AB12CD3", "GTM-AB12CD3")]
    [InlineData("G-AB12CD3", null)]
    [InlineData("GTM-AB');alert(1)", null)]
    [InlineData(null, null)]
    public void Only_tag_manager_ids_pass(string? input, string? expected) =>
        Assert.Equal(expected, AnalyticsCodes.From(true, null, input, null).TagManagerId);

    [Fact]
    public void Head_code_is_kept_as_entered_and_blank_is_dropped()
    {
        Assert.Equal("<meta name=\"a\" />", AnalyticsCodes.From(true, null, null, " <meta name=\"a\" />\n").HeadCode);
        Assert.Null(AnalyticsCodes.From(true, null, null, "  \n").HeadCode);
    }

    [Fact]
    public void Nothing_is_sent_when_disabled() =>
        Assert.Equal(AnalyticsCodes.None, AnalyticsCodes.From(false, "G-ABC123DEF4", "GTM-AB12CD3", "<meta />"));
}
