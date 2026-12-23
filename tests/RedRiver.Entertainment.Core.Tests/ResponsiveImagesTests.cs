using RedRiver.Entertainment.Core.Site;

namespace RedRiver.Entertainment.Core.Tests;

public class ResponsiveImagesTests
{
    private static string Url(int width) => $"/m.jpg?width={width}";

    [Fact]
    public void A_wide_image_lists_every_step_up_to_its_width_in_ascending_order() =>
        Assert.Equal(
            "/m.jpg?width=480 480w, /m.jpg?width=768 768w, /m.jpg?width=1200 1200w, /m.jpg?width=1600 1600w",
            ResponsiveImages.SrcSet(1600, 4000, Url));

    [Fact]
    public void Steps_at_or_above_the_source_width_are_skipped_so_nothing_is_upscaled() =>
        Assert.Equal(
            "/m.jpg?width=480 480w, /m.jpg?width=768 768w, /m.jpg?width=1600 1600w",
            ResponsiveImages.SrcSet(1600, 1000, Url));

    [Fact]
    public void A_full_bleed_image_offers_a_width_for_common_desktop_screens() =>
        Assert.EndsWith(
            "/m.jpg?width=1200 1200w, /m.jpg?width=1440 1440w, /m.jpg?width=1920 1920w, /m.jpg?width=2560 2560w",
            ResponsiveImages.SrcSet(2560, 2560, Url));

    [Theory]
    [InlineData(480)]
    [InlineData(300)]
    public void A_target_no_wider_than_the_smallest_step_has_no_srcset(int width) =>
        Assert.Null(ResponsiveImages.SrcSet(width, 4000, Url));

    [Fact]
    public void An_unknown_source_width_keeps_every_step_below_the_target() =>
        Assert.Equal(
            "/m.jpg?width=480 480w, /m.jpg?width=768 768w, /m.jpg?width=1000 1000w",
            ResponsiveImages.SrcSet(1000, 0, Url));

    [Fact]
    public void The_target_is_always_the_last_candidate() =>
        Assert.EndsWith("/m.jpg?width=768 768w", ResponsiveImages.SrcSet(768, 4000, Url));
}
