using RedRiver.Entertainment.Core.Site;

namespace RedRiver.Entertainment.Core.Tests;

public class ContactLinksTests
{
    [Theory]
    [InlineData("su-kien-dem-nhac", true)]
    [InlineData("hall2", true)]
    [InlineData("<script>", false)]
    [InlineData("Hall", false)]
    [InlineData("a--b", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Topic_codes_are_lowercase_slugs(string? topic, bool expected) =>
        Assert.Equal(expected, ContactLinks.IsTopicCode(topic));

    [Fact]
    public void Topic_code_over_80_characters_is_rejected() =>
        Assert.False(ContactLinks.IsTopicCode(new string('a', 81)));

    [Theory]
    [InlineData("zzz", "general")]
    [InlineData(null, "general")]
    [InlineData("Thuê hội trường", "hall")]
    public void Unknown_need_choice_is_general(string? choice, string expected) =>
        Assert.Equal(expected, ContactLinks.NeedCode(choice));

    [Fact]
    public void Every_need_code_from_the_picker_is_a_consult_need()
    {
        string[] choices =
        [
            "Thuê hội trường", "Thuê phòng VIP", "Tổ chức sự kiện trọn gói", "Hợp tác biểu diễn/nghệ sĩ", "Đặt vé/hỗ trợ đơn", "x",
        ];
        foreach (string choice in choices)
        {
            Assert.True(RedRiver.Entertainment.Core.Consult.ConsultNeeds.IsValid(ContactLinks.NeedCode(choice)));
        }
    }

    [Theory]
    [InlineData("https://localhost:44397/vi/events/x?a=1", "localhost:44397", "/vi/events/x")]
    [InlineData("https://evil.example/vi", "localhost:44397", null)]
    [InlineData("not a url", "localhost:44397", null)]
    [InlineData(null, "localhost:44397", null)]
    public void Local_path_keeps_same_host_path_only(string? url, string host, string? expected) =>
        Assert.Equal(expected, WebLinks.LocalPath(url, host));
}
