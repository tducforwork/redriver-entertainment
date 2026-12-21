using RedRiver.Entertainment.Core.News;
using RedRiver.Entertainment.Core.Site;

namespace RedRiver.Entertainment.Core.Tests;

public class NewsListTests
{
    private static ArticleFacts Article(int id, int day, string? category = null, int? eventId = null, int? spaceId = null) =>
        new(id, $"Bài {id}", new DateTime(2026, 1, day), category, eventId, spaceId);

    [Fact]
    public void Cms_category_maps_to_code()
    {
        Assert.Equal("activities", NewsList.CategoryCode("Hoạt động"));
        Assert.Equal("events", NewsList.CategoryCode("Sự kiện đã tổ chức"));
        Assert.Equal("knowledge", NewsList.CategoryCode("Kiến thức tổ chức sự kiện"));
        Assert.Null(NewsList.CategoryCode("lạ"));
    }

    [Fact]
    public void Query_drops_unknown_category_and_cuts_search()
    {
        NewsQuery query = NewsQuery.Parse("x", "  " + new string('a', 150) + " ", "abc");
        Assert.Null(query.Category);
        Assert.Equal(100, query.Search!.Length);
        Assert.Equal(1, query.Page);
        Assert.False(NewsQuery.Parse(null, "   ", null).HasFilter);
    }

    [Fact]
    public void Search_cut_never_leaves_a_lone_surrogate()
    {
        NewsQuery query = NewsQuery.Parse(null, new string('a', 99) + "😀", null);
        Assert.Equal(99, query.Search!.Length);
        Assert.NotEmpty(SearchText.Tokens(query.Search));
    }

    [Fact]
    public void Query_url_keeps_order_and_omits_page_one()
    {
        NewsQuery query = NewsQuery.Parse("knowledge", "a b", "2");
        Assert.Equal("/n?category=knowledge&q=a%20b", query.Url("/n"));
        Assert.Equal("/n?category=knowledge&q=a%20b&page=2", query.Url("/n", 2));
        Assert.Equal("/n", NewsQuery.Parse(null, null, null).Url("/n"));
    }

    [Fact]
    public void Filter_uses_category_and_hits_newest_first()
    {
        ArticleFacts[] all = [Article(1, 1, "events"), Article(2, 2, "events"), Article(3, 3, "knowledge")];
        Assert.Equal([2, 1], NewsList.Filter(all, NewsQuery.Parse("events", null, null), null).Select(a => a.Id));
        Assert.Equal([1], NewsList.Filter(all, NewsQuery.Parse(null, "x", null), new HashSet<int> { 1 }).Select(a => a.Id));
    }

    [Fact]
    public void Featured_falls_back_to_newest()
    {
        ArticleFacts[] all = [Article(1, 1), Article(2, 2)];
        Assert.Equal(1, NewsList.Featured(all, 1)!.Id);
        Assert.Equal(2, NewsList.Featured(all, null)!.Id);
        Assert.Equal(2, NewsList.Featured(all, 99)!.Id);
        Assert.Null(NewsList.Featured([], null));
    }

    [Fact]
    public void Related_prefers_same_event_or_space_then_category_and_never_fills()
    {
        ArticleFacts current = Article(1, 1, "events", eventId: 10, spaceId: 20);
        ArticleFacts[] all =
        [
            current,
            Article(2, 9, "events"),
            Article(3, 2, "knowledge", spaceId: 20),
            Article(4, 3, "knowledge", eventId: 10),
            Article(5, 8, "knowledge"),
        ];
        Assert.Equal([4, 3, 2], NewsList.Related(current, all, 3).Select(a => a.Id));
        Assert.Empty(NewsList.Related(Article(6, 1), all, 3));
    }

    [Fact]
    public void Slice_clamps_page_999_to_last()
    {
        Paged<int> paged = Paged<int>.Slice([.. Enumerable.Range(1, 10)], 999, 9);
        Assert.Equal((2, 2), (paged.Page, paged.TotalPages));
        Assert.Equal([10], paged.Items);
    }
}
