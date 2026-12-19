using RedRiver.Entertainment.Core.Content;
using RedRiver.Entertainment.Core.Security;

namespace RedRiver.Entertainment.Core.Tests;

public class ProtectionRulesTests
{
    [Theory]
    [InlineData(ContentAliases.HomePage)]
    [InlineData(ContentAliases.SiteSettings)]
    public void Only_one_home_page_and_one_settings_node(string alias)
    {
        Assert.NotNull(ProtectionRules.Singleton(alias, anotherExists: true));
        Assert.Null(ProtectionRules.Singleton(alias, anotherExists: false));
    }

    [Fact]
    public void Other_types_may_repeat() =>
        Assert.Null(ProtectionRules.Singleton(ContentAliases.EventPage, anotherExists: true));

    [Theory]
    [InlineData("rrEditor")]
    [InlineData("rrReviewer")]
    public void Only_the_administrator_changes_settings(string group)
    {
        Assert.False(ProtectionRules.CanChangeSettings([group]));
        Assert.True(ProtectionRules.CanChangeSettings([group, "admin"]));
    }

    [Fact]
    public void Editor_cannot_remove_media()
    {
        Assert.False(ProtectionRules.CanRemoveMedia(["rrEditor"]));
        Assert.True(ProtectionRules.CanRemoveMedia(["rrEditor", "rrReviewer"]));
        Assert.True(ProtectionRules.CanRemoveMedia(["admin"]));
    }
}
