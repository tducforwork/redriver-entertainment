using RedRiver.Entertainment.Core.Site;

namespace RedRiver.Entertainment.Core.Tests;

public class LegacyRedirectsTests
{
    // Bản sao độc lập của bảng ở docs/phase-0/chuyen-url-va-du-lieu-cho.md; scripts/check-redirects.mjs đối chiếu
    // trực tiếp với tài liệu đó trên website đang chạy.
    public static TheoryData<string, string> Moves => new()
    {
        { "/", "/vi/" },
        { "/intro/gioi-thieu.introduce", "/vi/about" },
        { "/intro/dich-vu.services", "/vi/spaces" },
        { "/intro/tin-tuc.news", "/vi/news" },
        { "/intro/dat-ve.ticket", "/vi/events" },
        { "/intro/lien-he.contact_company", "/vi/contact" },
        { "/page/lien-he.contact_company", "/vi/contact" },
        { "/page/dat-ve.ticket", "/vi/events" },
        { "/term-and-condition", "/vi/terms" },
        { "/new/tin-tuc.news", "/vi/news" },
        { "/article/khong-gian-quay-bar-iem-nhan-soi-ong-trong-moi-su-kien", "/vi/spaces/bar" },
        { "/article/at-phong-to-chuc-tiec-ruou-trai-nghiem-ang-cap-sang-trong-", "/vi/spaces/vip-rooms" },
        { "/article/tiec-sinh-nhat-thuong-luu-ang-cap-sang-trong-va-ay-cam-hung", "/vi/news" },
        { "/article/am-cuoi-hoanh-trang-vua-qua-khoanh-khac-yeu-thuong-ang-nho", "/vi/news" },
        { "/article/le-hoi-hoanh-trang-vua-qua-khoanh-khac-bung-no-ang-nho", "/vi/news" },
        { "/article/cai-tao-san-khau-nang-cap-trai-nghiem-su-kien", "/vi/news" },
        { "/article/tiec-cuoi-sang-trong-khi-tinh-yeu-thang-hoa-trong-khong-gian-hoan-hao", "/vi/news" },
        { "/article/tu-do-e-cu-nhac-cung-tao-nen-playlist-inh-nhat-cho-em-hoi-", "/vi/news" },
    };

    [Theory]
    [MemberData(nameof(Moves))]
    public void Every_row_of_the_phase_0_table_moves_permanently(string oldPath, string expected)
    {
        LegacyRedirect result = LegacyRedirects.Resolve(oldPath);
        Assert.Equal(LegacyRedirectKind.Moved, result.Kind);
        Assert.Equal(expected, result.Location);
    }

    [Theory]
    [InlineData("/Intro/Gioi-Thieu.Introduce", "/vi/about")]
    [InlineData("/intro/dich-vu.services/", "/vi/spaces")]
    [InlineData("/TERM-AND-CONDITION/", "/vi/terms")]
    public void Matching_ignores_case_and_a_trailing_slash(string oldPath, string expected) =>
        Assert.Equal(expected, LegacyRedirects.Resolve(oldPath).Location);

    [Theory]
    [InlineData("/login")]
    [InlineData("/LOGIN")]
    [InlineData("/login/")]
    public void Login_is_gone(string oldPath) =>
        Assert.Equal(LegacyRedirectKind.Gone, LegacyRedirects.Resolve(oldPath).Kind);

    [Theory]
    [InlineData("/vi/about")]
    [InlineData("/en/")]
    [InlineData("/umbraco")]
    [InlineData("/quan-ly-ve")]
    [InlineData("/media/abc/x.jpg")]
    [InlineData("/health/live")]
    [InlineData("/intro")]
    [InlineData("/login/extra")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("intro/dich-vu.services")]
    public void Other_paths_are_not_matched(string? path) =>
        Assert.Equal(LegacyRedirectKind.NotMatched, LegacyRedirects.Resolve(path).Kind);
}
