using RedRiver.Entertainment.Core.Consult;

namespace RedRiver.Entertainment.Core.Tests;

public class ConsultRecipientsTests
{
    private static RecipientSettings Settings(string? general, params (string Need, string? List)[] needs) =>
        new(general, needs.ToDictionary(item => item.Need, item => item.List));

    [Fact]
    public void Need_list_replaces_general_not_merges() =>
        Assert.Equal(["hall@example.com"], ConsultRecipients.For(Settings("all@example.com", ("hall", "hall@example.com")), "hall"));

    [Fact]
    public void Need_without_own_list_uses_general() =>
        Assert.Equal(["all@example.com"], ConsultRecipients.For(Settings("all@example.com", ("hall", " ")), "hall"));

    [Fact]
    public void No_general_means_no_recipients() =>
        Assert.Empty(ConsultRecipients.For(Settings(null, ("hall", "hall@example.com")), "hall"));

    [Fact]
    public void Split_dedups_case_insensitive_and_skips_non_emails() =>
        Assert.Equal(["a@example.com"], ConsultRecipients.Split("a@example.com; A@Example.com, not-an-email"));

    [Fact]
    public void Invalid_lists_the_bad_entries() =>
        Assert.Equal(["x", "y@"], ConsultRecipients.Invalid("a@example.com, x; y@"));
}
