using RedRiver.Entertainment.Core.Site;

namespace RedRiver.Entertainment.Core.Tests;

public class AltTextTests
{
    [Fact]
    public void An_explicit_alt_wins() =>
        Assert.Equal("Tên bài", AltText.Pick(" Tên bài ", "vi", "en", "en-US"));

    [Theory]
    [InlineData("vi-VN", "Sân khấu")]
    [InlineData("en-US", "Stage")]
    [InlineData("EN", "Stage")]
    [InlineData(null, "Sân khấu")]
    public void The_alt_follows_the_page_language(string? culture, string expected) =>
        Assert.Equal(expected, AltText.Pick(null, "Sân khấu", "Stage", culture));

    [Fact]
    public void A_missing_english_alt_falls_back_to_vietnamese() =>
        Assert.Equal("Sân khấu", AltText.Pick(null, "Sân khấu", null, "en-US"));

    [Fact]
    public void A_missing_vietnamese_alt_falls_back_to_english() =>
        Assert.Equal("Stage", AltText.Pick(null, " ", "Stage", "vi-VN"));

    [Fact]
    public void Nothing_gives_an_empty_alt_for_a_decorative_image() =>
        Assert.Equal(string.Empty, AltText.Pick(null, " ", null, "vi-VN"));
}
