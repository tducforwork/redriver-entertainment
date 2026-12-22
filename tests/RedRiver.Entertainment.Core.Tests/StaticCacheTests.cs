using RedRiver.Entertainment.Core.Site;

namespace RedRiver.Entertainment.Core.Tests;

public class StaticCacheTests
{
    [Theory]
    [InlineData("/assets/site.css", true, "public, max-age=31536000, immutable")]
    [InlineData("/assets/site.js", true, "public, max-age=31536000, immutable")]
    [InlineData("/assets/fonts/plusjakartasans.ttf", false, "public, max-age=2592000")]
    [InlineData("/assets/fonts/cormorantgaramond-latin.woff2", false, "public, max-age=2592000")]
    [InlineData("/assets/brand/redriver-entertainment-logo.png", false, "public, max-age=86400")]
    [InlineData("/assets/img/a.jpg", false, "public, max-age=86400")]
    public void Assets_get_a_lifetime_by_whether_the_url_is_versioned_or_a_font(string path, bool versioned, string expected) =>
        Assert.Equal(expected, StaticCache.ControlFor(path, versioned));

    [Fact]
    public void A_versioned_url_is_immutable_even_for_a_font() =>
        Assert.Equal("public, max-age=31536000, immutable", StaticCache.ControlFor("/assets/fonts/a.ttf", true));

    [Theory]
    [InlineData("/vi/")]
    [InlineData("/umbraco/api/x")]
    [InlineData("/media/abc/x.jpg")]
    [InlineData("/assetsfoo/site.css")]
    [InlineData("")]
    public void Pages_back_office_and_media_are_left_alone(string path) =>
        Assert.Null(StaticCache.ControlFor(path, true));

    [Fact]
    public void The_assets_prefix_is_case_insensitive() =>
        Assert.Equal("public, max-age=86400", StaticCache.ControlFor("/Assets/Brand/x.png", false));
}
