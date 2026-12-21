using RedRiver.Entertainment.Core.Security;

namespace RedRiver.Entertainment.Core.Tests;

public class EditorialRolesTests
{
    [Fact]
    public void Five_groups_beside_the_administrator() =>
        Assert.Equal(
            ["rrEditor", "rrReviewer", "rrTicketManager", "rrTicketViewer", "rrConsult"],
            EditorialRoles.All.Select(role => role.Alias));

    [Fact]
    public void Consult_role_has_only_consult_section_and_no_document_permissions()
    {
        Assert.Equal([EditorialRoles.ConsultSection], EditorialRoles.Consult.Sections);
        Assert.Equal("RedRiver.Entertainment.Section.Consult", EditorialRoles.ConsultSection);
        Assert.Empty(EditorialRoles.Consult.Permissions);
    }

    [Fact]
    public void Editor_Reviewer_and_ticket_roles_do_not_have_consult_section()
    {
        foreach (EditorialRole role in new[]
            { EditorialRoles.Editor, EditorialRoles.Reviewer, EditorialRoles.TicketManager, EditorialRoles.TicketViewer })
        {
            Assert.DoesNotContain(EditorialRoles.ConsultSection, role.Sections);
        }
    }

    [Fact]
    public void All_contains_consult_role_once() =>
        Assert.Single(EditorialRoles.All, role => role.Alias == "rrConsult");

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
