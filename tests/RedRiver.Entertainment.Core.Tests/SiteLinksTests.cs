using RedRiver.Entertainment.Core.Site;

namespace RedRiver.Entertainment.Core.Tests;

public class SiteLinksTests
{
    [Theory]
    [InlineData(" https://a.vn/x ", "https://a.vn/x")]
    [InlineData("http://a.vn", "http://a.vn")]
    [InlineData("javascript:alert(1)", null)]
    [InlineData("www.a.vn", null)]
    [InlineData("/vi/", null)]
    [InlineData(null, null)]
    public void Only_absolute_web_links_pass(string? input, string? expected) =>
        Assert.Equal(expected, WebLinks.Http(input));

    [Fact]
    public void Phone_link_keeps_digits_and_plus()
    {
        Assert.Equal("tel:+842412345678", WebLinks.Phone("+84 24 1234 5678"));
        Assert.Null(WebLinks.Phone(" "));
        Assert.Null(WebLinks.Phone("chờ"));
    }

    [Theory]
    [InlineData("https://youtu.be/dQw4w9WgXcQ", "dQw4w9WgXcQ")]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ", "dQw4w9WgXcQ")]
    [InlineData("https://evil.example/watch?v=dQw4w9WgXcQ", null)]
    [InlineData("javascript:alert(1)", null)]
    public void Youtube_id_only_from_youtube(string url, string? expected) =>
        Assert.Equal(expected, WebLinks.YouTubeId(url));

    [Fact]
    public void Contact_link_carries_need_and_slug_topic()
    {
        Assert.Equal(
            "/vi/contact/?need=ticket-support&topic=sample-concert",
            ContactLinks.Build("/vi/contact/", "ticket-support", "sample-concert"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Đêm nhạc")]
    [InlineData("a&need=hall")]
    public void Contact_link_drops_topic_that_is_not_a_slug(string? topic) =>
        Assert.Equal("/c/?need=ticket-support", ContactLinks.Build("/c/", "ticket-support", topic));
}
