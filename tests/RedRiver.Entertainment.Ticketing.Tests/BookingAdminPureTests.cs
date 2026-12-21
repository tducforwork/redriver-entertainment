using System.Text;
using RedRiver.Entertainment.Ticketing.Model;
using RedRiver.Entertainment.Ticketing.Rules;
using RedRiver.Entertainment.Ticketing.Services;

namespace RedRiver.Entertainment.Ticketing.Tests;

public class BookingFilterTests
{
    [Fact]
    public void Parse_drops_unknown_values_and_clamps_page()
    {
        BookingFilter filter = BookingFilter.Parse("abc", "Hacked", "31/12/2026", "2026-02-30", "   ", "-5");
        Assert.Equal(new BookingFilter(null, null, null, null, null, 1), filter);
        Assert.Equal(1, BookingFilter.Parse(null, null, null, null, null, "0").Page);
        Assert.Equal(BookingFilter.MaxPage, BookingFilter.Parse(null, null, null, null, null, "999999999999").Page);
    }

    [Fact]
    public void Parse_keeps_valid_values_and_trims_search()
    {
        BookingFilter filter = BookingFilter.Parse("7", "paid", "2026-12-01", "2026-12-31", "  RRE-24  ", "3");
        Assert.Equal(7, filter.EventId);
        Assert.Equal(BookingStatus.Paid, filter.Status);
        Assert.Equal(new DateOnly(2026, 12, 1), filter.From);
        Assert.Equal(new DateOnly(2026, 12, 31), filter.To);
        Assert.Equal("RRE-24", filter.Search);
        Assert.Equal(3, filter.Page);
    }

    [Theory]
    [InlineData("2")]
    [InlineData("99")]
    [InlineData("-1")]
    public void Numeric_status_is_not_accepted(string value) =>
        Assert.Null(BookingFilter.Parse(null, value, null, null, null, null).Status);

    [Fact]
    public void Search_is_capped_and_round_trips_through_query()
    {
        BookingFilter filter = BookingFilter.Parse("2", "New", "2026-12-01", null, new string('a', 300), "4");
        Assert.Equal(BookingFilter.SearchLimit, filter.Search!.Length);
        Assert.Equal(["event", "status", "from", "q"], filter.ToQuery().Select(p => p.Key));
    }
}

public class CsvSafeTests
{
    [Theory]
    [InlineData("=1+1", "'=1+1")]
    [InlineData("+x", "'+x")]
    [InlineData("-x", "'-x")]
    [InlineData("@x", "'@x")]
    [InlineData("\tx", "'\tx")]
    [InlineData("abc", "abc")]
    [InlineData("", "")]
    public void Neutralises_formula_prefixes(string input, string expected) => Assert.Equal(expected, CsvSafe.Cell(input));

    [Fact]
    public void Doubles_quotes_and_wraps_commas_and_line_breaks()
    {
        Assert.Equal("\"a,b\"", CsvSafe.Cell("a,b"));
        Assert.Equal("\"nói \"\"xin chào\"\"\"", CsvSafe.Cell("nói \"xin chào\""));
        Assert.Equal("\"dòng 1\ndòng 2\"", CsvSafe.Cell("dòng 1\ndòng 2"));
        Assert.Equal("\"'=HYPERLINK(\"\"x\"\",\"\"y\"\")\"", CsvSafe.Cell("=HYPERLINK(\"x\",\"y\")"));
        Assert.Equal(string.Empty, CsvSafe.Cell(null));
    }
}

public class BookingExportTests
{
    private static BookingRow Row(string name, string? note = null) => new(
        1, "RRE-24A7KQ", Guid.Empty, new DateTime(2026, 12, 21, 5, 0, 0, DateTimeKind.Utc), "New", name, "0912345678",
        "mau@example.test", "vi", 3, 800_000, "MẪU Hạng A × 2; MẪU Hạng B × 1", note);

    [Fact]
    public void Csv_has_bom_header_vietnam_time_and_crlf()
    {
        byte[] bytes = BookingExport.ToCsv([Row("MẪU Khách")], _ => "MẪU Đêm nhạc");
        Assert.Equal([0xEF, 0xBB, 0xBF], bytes[..3]);
        string text = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
        string[] lines = text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(2, lines.Length);
        Assert.StartsWith("Mã đơn,", lines[0]);
        Assert.StartsWith("RRE-24A7KQ,21/12/2026 12:00,MẪU Đêm nhạc,New,MẪU Khách,", lines[1]);
        Assert.Contains("800000", lines[1]);
    }

    [Fact]
    public void Customer_fields_cannot_inject_formulas()
    {
        byte[] bytes = BookingExport.ToCsv([Row("=cmd|' /C calc'!A0", "@SUM(1+1)")], _ => "x");
        string text = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
        Assert.Contains(",'=cmd|' /C calc'!A0,", text);
        Assert.Contains(",'@SUM(1+1)", text);
    }
}
