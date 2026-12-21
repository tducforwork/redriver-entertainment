using RedRiver.Entertainment.Ticketing.Rules;

namespace RedRiver.Entertainment.Ticketing.Tests;

public class BookingFormTests
{
    private static readonly string _key = Guid.NewGuid().ToString();

    private static BookingInput Valid(Func<BookingInput, BookingInput>? change = null)
    {
        BookingInput input = new(
            _key, "vi", "Nguyễn Văn A", "0912 345 678", "a@example.com", "Ghi chú", true,
            [new BookingLine(1, 2)], null);
        return change is null ? input : change(input);
    }

    private static BookingCheck Check(BookingInput input, int max = 10) => BookingForm.Check(input, max);

    [Fact]
    public void Valid_input_gives_draft_without_errors()
    {
        BookingCheck check = Check(Valid());
        Assert.Empty(check.Errors);
        Assert.NotNull(check.Draft);
        Assert.Equal("vi", check.Draft!.Culture);
        Assert.Equal(Guid.Parse(_key), check.Draft.Key);
        Assert.Equal([new BookingLine(1, 2)], check.Draft.Lines);
    }

    [Theory]
    [InlineData("name")]
    [InlineData("phone")]
    [InlineData("email")]
    public void Required_fields(string field)
    {
        BookingInput input = field switch
        {
            "name" => Valid(i => i with { Name = "  " }),
            "phone" => Valid(i => i with { Phone = null }),
            _ => Valid(i => i with { Email = "" }),
        };
        Assert.Equal("required", Check(input).Errors[field]);
    }

    [Theory]
    [InlineData("a@b")]
    [InlineData("khong-phai-email")]
    [InlineData("a@b.com, c@d.com")]
    [InlineData("a@b.com\r\nBcc: x@y.com")]
    public void Email_must_be_one_valid_address(string email) =>
        Assert.Equal("format", Check(Valid(i => i with { Email = email })).Errors["email"]);

    [Theory]
    [InlineData("+84 912.345-678", null)]
    [InlineData("(024) 3822 1234", null)]
    [InlineData("123", "short")]
    [InlineData("abc12345678", "format")]
    [InlineData("1234567890123456", "long")]
    public void Phone_formats(string phone, string? error)
    {
        BookingCheck check = Check(Valid(i => i with { Phone = phone }));
        if (error is null)
        {
            Assert.DoesNotContain("phone", check.Errors.Keys);
        }
        else
        {
            Assert.Equal(error, check.Errors["phone"]);
        }
    }

    [Fact]
    public void Line_breaks_in_single_line_fields_are_flattened_so_headers_cannot_be_injected()
    {
        BookingCheck check = Check(Valid(i => i with { Name = "An\r\nBcc: x@y.com" }));
        Assert.Equal("An Bcc: x@y.com", check.Draft!.Name);
        Assert.DoesNotContain('\n', check.Draft.Name);
    }

    [Fact]
    public void Name_note_length_limits()
    {
        Assert.Equal("long", Check(Valid(i => i with { Name = new string('a', 101) })).Errors["name"]);
        Assert.Equal("long", Check(Valid(i => i with { Note = new string('a', 1001) })).Errors["note"]);
        Assert.DoesNotContain("note", Check(Valid(i => i with { Note = new string('a', 1000) })).Errors.Keys);
    }

    [Fact]
    public void Empty_note_becomes_null() => Assert.Null(Check(Valid(i => i with { Note = "  " })).Draft!.Note);

    [Fact]
    public void Consent_is_required() =>
        Assert.Equal("required", Check(Valid(i => i with { Consent = false })).Errors["consent"]);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("khong-phai-guid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public void Key_must_be_a_real_guid(string? key) =>
        Assert.Equal("required", Check(Valid(i => i with { Key = key })).Errors["key"]);

    [Fact]
    public void No_tickets_selected_is_required()
    {
        Assert.Equal("required", Check(Valid(i => i with { Lines = [] })).Errors["tickets"]);
        Assert.Equal("required", Check(Valid(i => i with { Lines = [new BookingLine(1, 0)] })).Errors["tickets"]);
    }

    [Fact]
    public void Zero_quantity_lines_are_dropped_and_duplicates_merged()
    {
        BookingCheck check = Check(Valid(i => i with { Lines = [new BookingLine(1, 1), new BookingLine(2, 0), new BookingLine(1, 2)] }));
        Assert.Equal([new BookingLine(1, 3)], check.Draft!.Lines);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(11)]
    public void Quantity_out_of_range(int quantity) =>
        Assert.Equal("range", Check(Valid(i => i with { Lines = [new BookingLine(1, quantity)] })).Errors["tickets"]);

    [Fact]
    public void Total_over_the_maximum_is_range_error_even_across_tiers() =>
        Assert.Equal("range", Check(Valid(i => i with { Lines = [new BookingLine(1, 6), new BookingLine(2, 5)] })).Errors["tickets"]);

    [Fact]
    public void Exactly_the_maximum_is_allowed() =>
        Assert.Empty(Check(Valid(i => i with { Lines = [new BookingLine(1, 6), new BookingLine(2, 4)] })).Errors);

    [Fact]
    public void Int_overflow_attempt_is_a_range_error() =>
        Assert.Equal("range", Check(Valid(i => i with { Lines = [new BookingLine(1, int.MaxValue), new BookingLine(2, int.MaxValue)] })).Errors["tickets"]);

    [Fact]
    public void Too_many_distinct_lines_is_a_range_error() =>
        Assert.Equal("range", Check(Valid(i => i with { Lines = [.. Enumerable.Range(1, 21).Select(id => new BookingLine(id, 1))] }), 100).Errors["tickets"]);

    [Fact]
    public void Trap_filled_marks_trapped_and_gives_no_draft()
    {
        BookingCheck check = Check(Valid(i => i with { Trap = "http://spam" }));
        Assert.True(check.IsTrapped);
        Assert.Null(check.Draft);
    }

    [Theory]
    [InlineData("en", "en")]
    [InlineData("en-US", "en")]
    [InlineData("vi", "vi")]
    [InlineData("fr", "vi")]
    [InlineData(null, "vi")]
    public void Culture_falls_back_to_vietnamese(string? culture, string expected) =>
        Assert.Equal(expected, Check(Valid(i => i with { Culture = culture })).Draft!.Culture);
}
