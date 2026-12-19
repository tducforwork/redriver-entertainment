namespace RedRiver.Entertainment.Ticketing.Tests;

public class DependencyTests
{
    [Fact]
    public void TicketingDoesNotDependOnUmbraco()
    {
        // Lock file liệt kê cả phụ thuộc gián tiếp nên bắt được cả trường hợp kéo Umbraco qua package khác.
        DirectoryInfo? root = new(AppContext.BaseDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "RedRiver.Entertainment.sln")))
        {
            root = root.Parent;
        }

        Assert.NotNull(root);
        string project = Path.Combine(root.FullName, "src", "RedRiver.Entertainment.Ticketing");
        foreach (string name in new[] { "packages.lock.json", "RedRiver.Entertainment.Ticketing.csproj" })
        {
            string content = File.ReadAllText(Path.Combine(project, name));
            Assert.DoesNotContain("Umbraco", content, StringComparison.OrdinalIgnoreCase);
        }
    }
}
