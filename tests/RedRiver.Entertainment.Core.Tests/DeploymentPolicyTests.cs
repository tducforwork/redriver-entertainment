using RedRiver.Entertainment.Core;

namespace RedRiver.Entertainment.Core.Tests;

public class DeploymentPolicyTests
{
    [Theory]
    [InlineData("Development", true)]
    [InlineData("Staging", true)]
    [InlineData("Production", false)]
    [InlineData("production", false)]
    [InlineData("Unknown", true)]
    public void SearchIndexingIsOnlyAllowedInProduction(string environment, bool expected)
    {
        Assert.Equal(expected, DeploymentPolicy.PreventIndexing(environment));
    }
}
