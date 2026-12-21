using RedRiver.Entertainment.Core.Consult;

namespace RedRiver.Entertainment.Core.Tests;

public class ConsultFormTests
{
    private static readonly DateOnly _today = new(2026, 12, 21);
    private static readonly string _key = "6f1d2c9e-5a0b-4c3d-8e7f-1a2b3c4d5e6f";

    private static ConsultInput Input(
        string? name = "Nguyen Van A",
        string? email = "a@example.com",
        string? phone = null,
        string? need = "hall",
        string? date = null,
        string? guests = null,
        string? message = "Can thue hoi truong.",
        bool consent = true,
        string? trap = null,
        string? topic = null,
        string? organisation = null,
        string? culture = "vi",
        string? source = "/vi/contact",
        string? key = null) =>
        new(name, organisation, email, phone, need, topic, date, guests, message, consent, culture, source, key ?? _key, trap);

    private static ConsultCheck Check(ConsultInput input) => ConsultForm.Check(input, _today);

    [Fact]
    public void Email_only_is_valid()
    {
        ConsultCheck check = Check(Input());
        Assert.Empty(check.Errors);
        Assert.NotNull(check.Draft);
    }

    [Fact]
    public void Phone_only_is_valid()
    {
        ConsultCheck check = Check(Input(email: null, phone: "+84 912.345-678"));
        Assert.Empty(check.Errors);
        Assert.Equal("+84 912.345-678", check.Draft!.Phone);
    }

    [Fact]
    public void Neither_email_nor_phone_reports_required_on_both()
    {
        ConsultCheck check = Check(Input(email: " ", phone: null));
        Assert.Equal("required", check.Errors["email"]);
        Assert.Equal("required", check.Errors["phone"]);
        Assert.Null(check.Draft);
    }

    [Theory]
    [InlineData("name")]
    [InlineData("topic")]
    [InlineData("organisation")]
    public void Line_break_in_single_line_fields_is_collapsed(string field)
    {
        const string value = "a\r\nBcc: x@evil.example";
        ConsultCheck check = field switch
        {
            "name" => Check(Input(name: value)),
            "topic" => Check(Input(topic: value)),
            _ => Check(Input(organisation: value)),
        };
        ConsultDraft draft = check.Draft!;
        foreach (string? text in new[] { draft.Name, draft.Topic, draft.Organisation })
        {
            Assert.DoesNotContain('\n', text ?? string.Empty);
            Assert.DoesNotContain('\r', text ?? string.Empty);
        }
    }

    [Fact]
    public void Line_break_in_email_is_format_error()
    {
        Assert.Equal("format", Check(Input(email: "a@example.com\r\nBcc: x@evil.example")).Errors["email"]);
    }

    [Theory]
    [InlineData("+84 912.345-678", null)]
    [InlineData("1234567", "short")]
    [InlineData("abc12345678", "format")]
    [InlineData("1234567890123456", "long")]
    public void Phone_formats(string phone, string? error)
    {
        ConsultCheck check = Check(Input(email: null, phone: phone));
        if (error is null)
        {
            Assert.DoesNotContain("phone", check.Errors.Keys);
        }
        else
        {
            Assert.Equal(error, check.Errors["phone"]);
        }
    }

    [Theory]
    [InlineData("zzz")]
    [InlineData("")]
    [InlineData(null)]
    public void Unknown_or_missing_need_is_an_error(string? need) =>
        Assert.Contains("need", Check(Input(need: need)).Errors.Keys);

    [Fact]
    public void Every_known_need_code_is_accepted()
    {
        foreach (string code in ConsultNeeds.Codes)
        {
            Assert.Empty(Check(Input(need: code)).Errors);
        }
    }

    [Theory]
    [InlineData("2026-12-20", "range")]
    [InlineData("2026-12-21", null)]
    [InlineData("2031-12-21", null)]
    [InlineData("2031-12-22", "range")]
    [InlineData("21/12/2026", "format")]
    public void Date_rules(string date, string? error)
    {
        ConsultCheck check = Check(Input(date: date));
        if (error is null)
        {
            Assert.Empty(check.Errors);
            Assert.Equal(DateOnly.Parse(date), check.Draft!.PreferredDate);
        }
        else
        {
            Assert.Equal(error, check.Errors["preferredDate"]);
        }
    }

    [Theory]
    [InlineData("0", "range")]
    [InlineData("100001", "range")]
    [InlineData("abc", "format")]
    [InlineData("-5", "format")]
    [InlineData("250", null)]
    public void Guests_rules(string guests, string? error)
    {
        ConsultCheck check = Check(Input(guests: guests));
        if (error is null)
        {
            Assert.Equal(250, check.Draft!.Guests);
        }
        else
        {
            Assert.Equal(error, check.Errors["guests"]);
        }
    }

    [Fact]
    public void Message_length_is_10_to_2000()
    {
        Assert.Equal("short", Check(Input(message: "ngan")).Errors["message"]);
        Assert.Equal("long", Check(Input(message: new string('a', 2001))).Errors["message"]);
        Assert.Empty(Check(Input(message: new string('a', 2000))).Errors);
        Assert.Equal("required", Check(Input(message: "  ")).Errors["message"]);
    }

    [Fact]
    public void Missing_consent_is_required_error() =>
        Assert.Equal("required", Check(Input(consent: false)).Errors["consent"]);

    [Fact]
    public void Trap_filled_with_valid_data_keeps_draft_and_flags_trap()
    {
        ConsultCheck check = Check(Input(trap: "x"));
        Assert.True(check.IsTrapped);
        Assert.NotNull(check.Draft);
    }

    [Theory]
    [InlineData("not-a-guid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public void Invalid_key_is_required_error(string key) =>
        Assert.Equal("required", Check(Input(key: key)).Errors["key"]);

    [Fact]
    public void Same_content_gives_same_hash_whatever_the_key_or_case()
    {
        ConsultDraft first = Check(Input()).Draft!;
        ConsultDraft second = Check(Input(name: "NGUYEN VAN A", key: Guid.NewGuid().ToString())).Draft!;
        Assert.Equal(first.ContentHash, second.ContentHash);
        Assert.NotEqual(first.Key, second.Key);
        Assert.NotEqual(first.ContentHash, Check(Input(message: "Noi dung khac hoan toan.")).Draft!.ContentHash);
    }

    [Theory]
    [InlineData("en", "en-US")]
    [InlineData("en-US", "en-US")]
    [InlineData("vi", "vi-VN")]
    [InlineData("fr", "vi-VN")]
    [InlineData(null, "vi-VN")]
    public void Culture_falls_back_to_vietnamese(string? culture, string expected) =>
        Assert.Equal(expected, Check(Input(culture: culture)).Draft!.Culture);

    [Theory]
    [InlineData("/vi/contact?need=hall#x", "/vi/contact")]
    [InlineData("//evil.example/x", null)]
    [InlineData("https://evil.example/x", null)]
    [InlineData("/\\evil.example", null)]
    public void Source_keeps_local_path_only(string source, string? expected) =>
        Assert.Equal(expected, Check(Input(source: source)).Draft!.Source);
}
