using RedRiver.Entertainment.Core.Site;

namespace RedRiver.Entertainment.Core.Tests;

public class ArticleOutlineTests
{
    [Fact]
    public void Duplicate_and_empty_headings_get_unique_ids()
    {
        Outline outline = ArticleOutline.Build("<h2>Giá vé</h2><h2> </h2><h3>Giá vé</h3>", []);
        Assert.Equal(["gia-ve", "gia-ve-2"], outline.Headings.Select(heading => heading.Id));
        Assert.Contains("<h3 id=\"gia-ve-2\">", outline.Html, StringComparison.Ordinal);
    }

    [Fact]
    public void Contents_shows_from_three_headings()
    {
        Assert.False(ArticleOutline.Build("<h2>a</h2><h2>b</h2>", []).ShowContents);
        Assert.True(ArticleOutline.Build("<h2>a</h2><h2>b</h2><h2>c</h2>", []).ShowContents);
    }
}
