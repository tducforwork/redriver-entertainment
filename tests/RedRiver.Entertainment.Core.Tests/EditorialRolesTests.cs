using RedRiver.Entertainment.Core.Security;

namespace RedRiver.Entertainment.Core.Tests;

public class EditorialRolesTests
{
    [Fact]
    public void Four_groups_beside_the_administrator() =>
        Assert.Equal(
            ["rrEditor", "rrReviewer", "rrTicketManager", "rrTicketViewer"],
            EditorialRoles.All.Select(role => role.Alias));

    [Theory]
    [InlineData(DocumentPermissions.Publish)]
    [InlineData(DocumentPermissions.Unpublish)]
    [InlineData(DocumentPermissions.Delete)]
    [InlineData(DocumentPermissions.Move)]
    public void Editor_cannot_publish_or_remove(string permission) =>
        Assert.DoesNotContain(permission, EditorialRoles.Editor.Permissions);

    [Fact]
    public void Ticket_groups_have_no_content_access()
    {
        foreach (EditorialRole role in new[] { EditorialRoles.TicketManager, EditorialRoles.TicketViewer })
        {
            Assert.Empty(role.Sections);
            Assert.Empty(role.Permissions);
        }
    }

    [Fact]
    public void No_group_may_change_permissions_domains_or_public_access()
    {
        string[] banned =
        [
            DocumentPermissions.Permissions,
            DocumentPermissions.CultureAndHostnames,
            DocumentPermissions.PublicAccess,
        ];
        Assert.All(EditorialRoles.All, role => Assert.Empty(role.Permissions.Intersect(banned)));
    }
}
