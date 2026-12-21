using RedRiver.Entertainment.Core.Consult;
using RedRiver.Entertainment.Core.Mail;

namespace RedRiver.Entertainment.Core.Tests;

public class ConsultMailTests
{
    private static ConsultRequest Request(
        string name = "Nguyen Van A",
        string? email = "a@example.com",
        string message = "Can thue hoi truong.",
        string? topic = null,
        DateOnly? date = null,
        int? guests = null) =>
        new(
            Guid.NewGuid(),
            new DateTime(2026, 12, 21, 3, 0, 0, DateTimeKind.Utc),
            new ConsultDraft(Guid.NewGuid(), "H", name, null, email, email is null ? "0912345678" : null, "hall", topic, date, guests, message, "vi-VN", "/vi/contact"),
            ConsultStatus.New);

    private static readonly string[] _to = ["office@example.com"];

    [Fact]
    public void Subject_has_no_line_break_even_if_a_field_does()
    {
        OutboxMessage mail = ConsultMail.Compose(Request(name: "A\r\nBcc: x@evil.example"), _to, null)!;
        Assert.DoesNotContain('\n', mail.Subject);
        Assert.DoesNotContain('\r', mail.Subject);
        Assert.True(mail.Subject.Length <= 150);
    }

    [Fact]
    public void Html_encodes_markup_in_the_message()
    {
        OutboxMessage mail = ConsultMail.Compose(Request(message: "<script>alert(1)</script> noi dung"), _to, null)!;
        Assert.DoesNotContain("<script>", mail.Html);
        Assert.Contains("&lt;script&gt;", mail.Html);
    }

    [Fact]
    public void Reply_to_is_the_customer_email_only_when_there_is_one()
    {
        Assert.Equal("a@example.com", ConsultMail.Compose(Request(), _to, null)!.ReplyTo);
        Assert.Null(ConsultMail.Compose(Request(email: null), _to, null)!.ReplyTo);
    }

    [Fact]
    public void Body_has_need_date_and_guests_when_present()
    {
        OutboxMessage mail = ConsultMail.Compose(Request(date: new DateOnly(2027, 1, 16), guests: 250), _to, "https://x.example/umbraco/section/tu-van")!;
        Assert.Contains("Nhu cầu: Thuê hội trường", mail.Body);
        Assert.Contains("Ngày dự kiến: 16/01/2027", mail.Body);
        Assert.Contains("Số khách dự kiến: 250", mail.Body);
        Assert.Contains("Thời điểm: 21/12/2026 10:00", mail.Body);
        Assert.Contains("Xử lý tại: https://x.example/umbraco/section/tu-van", mail.Body);
    }

    [Fact]
    public void Body_omits_absent_optional_lines()
    {
        OutboxMessage mail = ConsultMail.Compose(Request(), _to, null)!;
        Assert.DoesNotContain("Ngày dự kiến", mail.Body);
        Assert.DoesNotContain("Số khách", mail.Body);
        Assert.DoesNotContain("Xử lý tại", mail.Body);
    }

    [Fact]
    public void No_recipients_means_no_mail() => Assert.Null(ConsultMail.Compose(Request(), [], null));

    [Fact]
    public void Message_links_back_to_the_request()
    {
        ConsultRequest request = Request();
        OutboxMessage mail = ConsultMail.Compose(request, _to, null)!;
        Assert.Equal(request.Id, mail.Reference);
        Assert.Equal(ConsultMail.Kind, mail.Kind);
    }

    [Theory]
    [InlineData("https://localhost:5181/", "https://localhost:5181/umbraco/section/tu-van")]
    [InlineData("not a url", null)]
    [InlineData(null, null)]
    public void Backoffice_url_needs_an_absolute_http_address(string? app, string? expected) =>
        Assert.Equal(expected, ConsultMail.BackofficeUrl(app));
}
