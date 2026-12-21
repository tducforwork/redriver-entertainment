using RedRiver.Entertainment.Core.Site;

namespace RedRiver.Entertainment.Core.Tests;

public class SearchTextTests
{
    [Fact]
    public void Fold_removes_vietnamese_marks() => Assert.Equal("dem nhac", SearchText.Fold("Đêm Nhạc"));

    [Fact]
    public void Punctuation_only_has_no_tokens() => Assert.Empty(SearchText.Tokens("?!<>"));

    [Fact]
    public void Slug_joins_words() => Assert.Equal("tiec-cuoi", SearchText.Slug("Tiệc cưới!"));
}
