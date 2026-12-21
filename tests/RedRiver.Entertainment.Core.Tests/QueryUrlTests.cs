using RedRiver.Entertainment.Core.Site;

namespace RedRiver.Entertainment.Core.Tests;

public class QueryUrlTests
{
    [Fact]
    public void Keep_drops_unknown_parameters()
    {
        Dictionary<string, string> request = new() { ["tab"] = "past", ["utm"] = "x", ["q"] = "a b", ["page"] = "" };
        Assert.Equal("?tab=past&q=a%20b", QueryUrl.Keep(request));
        Assert.Equal(string.Empty, QueryUrl.Keep([]));
    }
}
