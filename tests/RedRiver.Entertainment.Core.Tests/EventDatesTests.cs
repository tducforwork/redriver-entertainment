using RedRiver.Entertainment.Core.Events;

namespace RedRiver.Entertainment.Core.Tests;

public class EventDatesTests
{
    private static readonly DateTimeOffset _start = new(2027, 1, 16, 20, 0, 0, TimeSpan.FromHours(7));

    [Fact]
    public void Full_date_per_culture()
    {
        Assert.Equal("20:00 thứ Bảy 16/01/2027", EventDates.Full(_start, "vi-VN"));
        Assert.Equal("8:00 PM Saturday 16 Jan 2027", EventDates.Full(_start, "en-US"));
    }

    [Fact]
    public void Time_only_and_sunday()
    {
        Assert.Equal("20:00", EventDates.Time(_start, "vi-VN"));
        Assert.Equal("8:00 PM", EventDates.Time(_start, "en-US"));
        Assert.Equal("20:00 Chủ nhật 17/01/2027", EventDates.Full(_start.AddDays(1), "vi-VN"));
    }
}
