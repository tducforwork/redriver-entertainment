using System.Text.Json;
using RedRiver.Entertainment.Core.Site.Seo;

namespace RedRiver.Entertainment.Core.Tests;

public class SeoTests
{
    private static readonly TimeSpan _vn = TimeSpan.FromHours(7);

    [Theory]
    [InlineData("https://example.vn", "/vi/about", "https://example.vn/vi/about")]
    [InlineData("https://example.vn/", "vi/about", "https://example.vn/vi/about")]
    [InlineData("https://example.vn", "https://cdn.example.vn/a.jpg", "https://cdn.example.vn/a.jpg")]
    public void Absolute_joins_the_configured_base(string baseUrl, string path, string expected) =>
        Assert.Equal(expected, SeoUrls.Absolute(baseUrl, path));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not a url")]
    [InlineData("ftp://example.vn")]
    [InlineData("https://example.vn/path")]
    public void A_bad_or_missing_base_gives_no_absolute_url(string? baseUrl) =>
        Assert.Null(SeoUrls.Absolute(baseUrl, "/vi/about"));

    [Fact]
    public void Robots_blocks_everything_outside_production()
    {
        Assert.Equal("User-agent: *\nDisallow: /\n", RobotsTxt.Build(false, "https://example.vn"));
    }

    [Fact]
    public void Robots_in_production_allows_the_site_blocks_private_areas_and_names_the_sitemap()
    {
        string text = RobotsTxt.Build(true, "https://example.vn");
        Assert.Contains("Disallow: /umbraco\n", text, StringComparison.Ordinal);
        Assert.Contains("Disallow: /quan-ly-ve\n", text, StringComparison.Ordinal);
        Assert.Contains("Disallow: /vi/booking/\n", text, StringComparison.Ordinal);
        Assert.Contains("Allow: /\n", text, StringComparison.Ordinal);
        Assert.Contains("Sitemap: https://example.vn/sitemap.xml", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Disallow: /\n", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Robots_in_production_without_a_base_omits_the_sitemap_line()
    {
        Assert.DoesNotContain("Sitemap:", RobotsTxt.Build(true, null), StringComparison.Ordinal);
    }

    [Fact]
    public void Sitemap_lists_each_page_with_both_language_alternates_and_lastmod()
    {
        SitemapEntry entry = new(
            "https://example.vn/vi/about",
            new DateTimeOffset(2026, 12, 1, 3, 0, 0, _vn),
            [new SitemapAlternate("vi", "https://example.vn/vi/about"), new SitemapAlternate("en", "https://example.vn/en/about")]);
        string xml = SitemapBuilder.Build([entry, entry with { Url = "https://example.vn/vi/about" }]);

        Assert.Equal(1, xml.Split("<loc>").Length - 1);
        Assert.Contains("<loc>https://example.vn/vi/about</loc>", xml, StringComparison.Ordinal);
        Assert.Contains("<lastmod>2026-11-30</lastmod>", xml, StringComparison.Ordinal);
        Assert.Contains("hreflang=\"en\"", xml, StringComparison.Ordinal);
        Assert.Contains("href=\"https://example.vn/en/about\"", xml, StringComparison.Ordinal);
        Assert.Contains("xmlns:xhtml=\"http://www.w3.org/1999/xhtml\"", xml, StringComparison.Ordinal);
    }

    [Fact]
    public void Sitemap_escapes_special_characters_in_urls()
    {
        string xml = SitemapBuilder.Build([new SitemapEntry("https://example.vn/vi/news?a=1&b=2", null, [])]);
        Assert.Contains("a=1&amp;b=2", xml, StringComparison.Ordinal);
        Assert.DoesNotContain("<lastmod>", xml, StringComparison.Ordinal);
    }

    private static JsonElement Parse(string json) => JsonDocument.Parse(json).RootElement;

    [Fact]
    public void Organization_has_type_name_url_logo_and_social_links_without_empties()
    {
        JsonElement data = Parse(JsonLd.Organization("Red River Entertainment", null, "https://example.vn/vi/", "https://example.vn/logo.png", ["https://facebook.com/x", null, " "]));
        Assert.Equal("https://schema.org", data.GetProperty("@context").GetString());
        Assert.Equal("Organization", data.GetProperty("@type").GetString());
        Assert.False(data.TryGetProperty("legalName", out _));
        Assert.Single(data.GetProperty("sameAs").EnumerateArray());
    }

    [Fact]
    public void Breadcrumbs_are_numbered_from_one()
    {
        JsonElement data = Parse(JsonLd.BreadcrumbList([new("Trang chủ", "https://example.vn/vi/"), new("Sự kiện", "https://example.vn/vi/events")]));
        JsonElement second = data.GetProperty("itemListElement")[1];
        Assert.Equal(2, second.GetProperty("position").GetInt32());
        Assert.Equal("Sự kiện", second.GetProperty("name").GetString());
    }

    [Fact]
    public void Article_has_dates_publisher_and_defaults_modified_to_published()
    {
        JsonElement data = Parse(JsonLd.Article(new("Tiêu đề", "https://example.vn/vi/news/a", "vi", new DateTimeOffset(2026, 11, 12, 0, 0, 0, _vn), null, "Mô tả", "https://example.vn/a.jpg", "Red River", null)));
        Assert.Equal("Article", data.GetProperty("@type").GetString());
        Assert.Equal("2026-11-12", data.GetProperty("datePublished").GetString());
        Assert.Equal("2026-11-12", data.GetProperty("dateModified").GetString());
        Assert.Equal("Red River", data.GetProperty("publisher").GetProperty("name").GetString());
    }

    private static EventData Sample(IReadOnlyList<EventOffer>? offers = null, bool cancelled = false) => new(
        "Đêm nhạc", "https://example.vn/vi/events/a", "vi",
        new DateTimeOffset(2027, 1, 16, 20, 0, 0, _vn), new DateTimeOffset(2027, 1, 16, 22, 0, 0, _vn),
        "Mô tả", ["https://example.vn/p.jpg"], "Tầng 6 Sông Hồng Gamuda", null, cancelled, offers ?? []);

    [Fact]
    public void Event_dates_carry_the_vietnam_offset()
    {
        JsonElement data = Parse(JsonLd.Event(Sample()));
        Assert.Equal("2027-01-16T20:00:00+07:00", data.GetProperty("startDate").GetString());
        Assert.Equal("2027-01-16T22:00:00+07:00", data.GetProperty("endDate").GetString());
        Assert.Equal("https://schema.org/EventScheduled", data.GetProperty("eventStatus").GetString());
        Assert.Equal("Tầng 6 Sông Hồng Gamuda", data.GetProperty("location").GetProperty("name").GetString());
    }

    [Fact]
    public void Event_without_prices_has_no_offers()
    {
        Assert.False(Parse(JsonLd.Event(Sample())).TryGetProperty("offers", out _));
    }

    [Fact]
    public void Event_with_prices_has_offers_in_vnd_including_free_tickets_and_sold_out()
    {
        JsonElement data = Parse(JsonLd.Event(Sample([
            new("Thường", 0, "https://schema.org/InStock", "https://example.vn/vi/events/a", new DateTimeOffset(2026, 12, 1, 0, 0, 0, _vn)),
            new("VIP", 500000, "https://schema.org/SoldOut", "https://example.vn/vi/events/a", null),
        ])));
        JsonElement offers = data.GetProperty("offers");
        Assert.Equal(2, offers.GetArrayLength());
        Assert.Equal("0", offers[0].GetProperty("price").GetString());
        Assert.Equal("VND", offers[0].GetProperty("priceCurrency").GetString());
        Assert.Equal("2026-12-01T00:00:00+07:00", offers[0].GetProperty("validFrom").GetString());
        Assert.Equal("https://schema.org/SoldOut", offers[1].GetProperty("availability").GetString());
        Assert.False(offers[1].TryGetProperty("validFrom", out _));
    }

    [Fact]
    public void Cancelled_event_is_marked_cancelled() =>
        Assert.Equal("https://schema.org/EventCancelled", Parse(JsonLd.Event(Sample(cancelled: true))).GetProperty("eventStatus").GetString());

    [Fact]
    public void A_closing_script_tag_in_text_cannot_escape_the_script_element()
    {
        string json = JsonLd.Event(Sample() with { Name = "</script><script>alert(1)</script> & 'x'" });
        Assert.DoesNotContain("<", json, StringComparison.Ordinal);
        Assert.DoesNotContain(">", json, StringComparison.Ordinal);
        Assert.Equal("</script><script>alert(1)</script> & 'x'", Parse(json).GetProperty("name").GetString());
    }

    [Fact]
    public void Vietnamese_letters_are_kept_readable() =>
        Assert.Contains("Đêm nhạc", JsonLd.Event(Sample()), StringComparison.Ordinal);
}

public class SitemapEncodingTests
{
    [Fact]
    public void Sitemap_declares_utf8()
    {
        string xml = SitemapBuilder.Build([new SitemapEntry("https://example.vn/vi/", null, [])]);
        Assert.StartsWith("<?xml version=\"1.0\" encoding=\"utf-8\"?>", xml, StringComparison.Ordinal);
    }
}
