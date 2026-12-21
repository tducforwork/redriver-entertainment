using RedRiver.Entertainment.Core.Consult;

namespace RedRiver.Entertainment.Core.Tests;

public class ConsultFilterTests
{
    [Fact]
    public void Parse_drops_unknown_values_and_clamps_page()
    {
        ConsultFilter filter = ConsultFilter.Parse("x", "2026-13-40", "zzz", "5", false, "   ", -3);
        Assert.Null(filter.FromUtc);
        Assert.Null(filter.ToUtcExclusive);
        Assert.Null(filter.Need);
        Assert.Null(filter.Status);
        Assert.Null(filter.Search);
        Assert.Equal(1, filter.Page);
    }

    [Fact]
    public void Parse_reads_vietnam_days_and_names()
    {
        ConsultFilter filter = ConsultFilter.Parse("2026-12-21", "2026-12-21", "hall", "spam", true, "an", 2);
        Assert.Equal(new DateTime(2026, 12, 20, 17, 0, 0, DateTimeKind.Utc), filter.FromUtc);
        Assert.Equal(new DateTime(2026, 12, 21, 17, 0, 0, DateTimeKind.Utc), filter.ToUtcExclusive);
        Assert.Equal("hall", filter.Need);
        Assert.Equal(ConsultStatus.Spam, filter.Status);
        Assert.True(filter.EmailFailed);
    }

    [Fact]
    public void Search_is_cut_at_100_characters() =>
        Assert.Equal(100, ConsultFilter.Parse(null, null, null, null, false, new string('a', 300), 1).Search!.Length);
}
