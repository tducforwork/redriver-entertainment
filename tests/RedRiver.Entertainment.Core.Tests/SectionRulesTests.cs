using RedRiver.Entertainment.Core.Content;

namespace RedRiver.Entertainment.Core.Tests;

public class SectionRulesTests
{
    [Fact]
    public void Picked_items_win_over_latest()
    {
        DateTime[] all = [new(2026, 1, 1), new(2026, 3, 1), new(2026, 2, 1), new(2026, 4, 1)];
        Assert.Equal([all[3], all[1], all[2]], SectionRules.PickedOrLatest([], all, d => d, 3));
        Assert.Equal([all[0]], SectionRules.PickedOrLatest([all[0]], all, d => d, 3));
    }

    [Fact]
    public void Facts_need_label_and_value()
    {
        IReadOnlyList<(string Label, string Value)> facts =
            SectionRules.Facts([("Sức chứa", " 500 "), ("Diện tích", ""), (null, "3")]);
        Assert.Equal([("Sức chứa", "500")], facts);
    }

    [Theory]
    [InlineData("700 khách", "700", "khách")]
    [InlineData("1 200 m²", "1 200", "m²")]
    [InlineData("60+", "60+", null)]
    [InlineData("Tầng 6", "Tầng 6", null)]
    public void Figure_splits_into_number_and_unit(string value, string number, string? unit)
    {
        Assert.Equal((number, unit), SectionRules.SplitFigure(value));
    }
}
