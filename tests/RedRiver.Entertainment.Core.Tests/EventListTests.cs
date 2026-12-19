using RedRiver.Entertainment.Core.Events;

namespace RedRiver.Entertainment.Core.Tests;

public class EventListTests
{
    private static readonly DateTimeOffset _now = new(2027, 1, 16, 20, 0, 0, TimeSpan.FromHours(7));

    private static int[] Ids(IEnumerable<EventFacts> events, string? tab, DateTimeOffset now, string? type = null) =>
        [.. EventList.Filter(events, EventListQuery.Parse(tab, type, null, ["concert"]), now).Select(e => e.Id)];

    [Fact]
    public void Ongoing_event_stays_upcoming_until_end()
    {
        EventFacts[] events = [new(1, _now.AddHours(-1), _now, null)];
        Assert.Equal([1], Ids(events, null, _now.AddMinutes(-1)));
        Assert.Empty(Ids(events, "past", _now.AddMinutes(-1)));
        Assert.Empty(Ids(events, null, _now));
        Assert.Equal([1], Ids(events, "past", _now));
    }

    [Fact]
    public void Missing_start_is_left_out()
    {
        EventFacts[] events = [new(1, null, null, null)];
        Assert.Empty(Ids(events, null, _now));
        Assert.Empty(Ids(events, "past", _now));
    }

    [Fact]
    public void Upcoming_ascends_past_descends_and_type_filters()
    {
        EventFacts[] events =
        [
            new(1, _now.AddDays(2), null, "concert"),
            new(2, _now.AddDays(1), null, null),
            new(3, _now.AddDays(-2), null, null),
            new(4, _now.AddDays(-1), null, null),
        ];
        Assert.Equal([2, 1], Ids(events, null, _now));
        Assert.Equal([4, 3], Ids(events, "past", _now));
        Assert.Equal([1], Ids(events, null, _now, "concert"));
    }

    [Theory]
    [InlineData("x", "nope", "abc")]
    [InlineData(null, null, "0")]
    [InlineData(null, "", "-1")]
    public void Bad_parameters_fall_back(string? tab, string? type, string? page) =>
        Assert.Equal(new EventListQuery(false, null, 1), EventListQuery.Parse(tab, type, page, ["concert"]));

    [Fact]
    public void Url_keeps_tab_and_type_and_omits_page_one()
    {
        EventListQuery query = EventListQuery.Parse("past", "concert", null, ["concert"]);
        Assert.Equal("/e?tab=past&type=concert", query.Url("/e"));
        Assert.Equal("/e?tab=past&type=concert&page=2", query.Url("/e", 2));
    }
}
