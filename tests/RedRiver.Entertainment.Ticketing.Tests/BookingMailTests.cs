using RedRiver.Entertainment.Core.Mail;
using RedRiver.Entertainment.Ticketing.Mail;
using RedRiver.Entertainment.Ticketing.Services;

namespace RedRiver.Entertainment.Ticketing.Tests;

public class BookingMailTests
{
    private static readonly DateTimeOffset _start = new(2027, 1, 16, 20, 0, 0, TimeSpan.FromHours(7));

    private static BookingSnapshot Snapshot(
        string culture = "vi",
        string name = "MẪU Nguyễn Văn A",
        string email = "mau@example.test",
        string? note = "Ghi chú MẪU",
        string? paymentVi = "MẪU: chuyển khoản",
        string? paymentEn = "SAMPLE: bank transfer",
        string titleVi = "MẪU Đêm nhạc") =>
        new(
            Guid.NewGuid(),
            "RRE-24A7KQ",
            "AbCdEfGhIjKlMnOpQrStUv",
            culture,
            name,
            "0912345678",
            email,
            note,
            2 * 350_000 + 100_000,
            new EventRef(Guid.NewGuid(), _start, null, titleVi, "SAMPLE Concert"),
            [new SnapshotLine("MẪU Hạng A", "SAMPLE Tier A", 2, 350_000), new SnapshotLine("MẪU Hạng B", "SAMPLE Tier B", 1, 100_000)],
            paymentVi,
            paymentEn,
            new DateTime(2026, 12, 21, 5, 0, 0, DateTimeKind.Utc));

    private sealed class Settings(string? publicUrl = "https://rre.example.test", string? staffUrl = "https://rre.example.test", params string[] to)
        : IBookingMailSettings
    {
        public string? PublicBaseUrl { get; } = publicUrl;

        public string? StaffBaseUrl { get; } = staffUrl;

        public IReadOnlyList<string> StaffRecipients { get; } = to;
    }

    [Fact]
    public void Customer_mail_in_vietnamese_has_code_lines_total_payment_and_link_with_token()
    {
        OutboxMessage mail = BookingMail.ForCustomer(Snapshot(), "https://rre.example.test");

        Assert.Equal(BookingMail.CustomerKind, mail.Kind);
        Assert.Equal(["mau@example.test"], mail.To);
        Assert.Null(mail.ReplyTo);
        Assert.Equal("Xác nhận giữ chỗ RRE-24A7KQ — MẪU Đêm nhạc", mail.Subject);
        Assert.Contains("RRE-24A7KQ", mail.Body);
        Assert.Contains("MẪU Hạng A × 2: 700.000 ₫", mail.Body);
        Assert.Contains("Tổng tạm tính: 800.000 ₫", mail.Body);
        Assert.Contains("MẪU: chuyển khoản", mail.Body);
        Assert.Contains("20:00", mail.Body);
        Assert.Contains("https://rre.example.test/vi/booking/RRE-24A7KQ?t=AbCdEfGhIjKlMnOpQrStUv", mail.Body);
        Assert.Contains("chưa phải vé điện tử", mail.Body);
    }

    [Fact]
    public void Customer_mail_in_english_uses_english_names_payment_and_link()
    {
        OutboxMessage mail = BookingMail.ForCustomer(Snapshot("en"), "https://rre.example.test");

        Assert.Equal("Booking received RRE-24A7KQ — SAMPLE Concert", mail.Subject);
        Assert.Contains("SAMPLE Tier A × 2: VND 700,000", mail.Body);
        Assert.Contains("SAMPLE: bank transfer", mail.Body);
        Assert.Contains("https://rre.example.test/en/booking/RRE-24A7KQ?t=", mail.Body);
        Assert.Contains("not an e-ticket", mail.Body);
        Assert.DoesNotContain("MẪU Hạng", mail.Body);
    }

    [Fact]
    public void Empty_payment_note_uses_staff_will_contact_text()
    {
        Assert.Contains("Nhân viên sẽ liên hệ", BookingMail.ForCustomer(Snapshot(paymentVi: "  "), null).Body);
        Assert.Contains("Our staff will contact you", BookingMail.ForCustomer(Snapshot("en", paymentEn: null), null).Body);
    }

    [Fact]
    public void No_base_url_means_no_link_but_still_the_code()
    {
        OutboxMessage mail = BookingMail.ForCustomer(Snapshot(), null);
        Assert.DoesNotContain("http", mail.Body);
        Assert.Contains("RRE-24A7KQ", mail.Body);
        Assert.Null(BookingMail.ConfirmationUrl("không-phải-url", Snapshot()));
        Assert.Null(BookingMail.ConfirmationUrl("javascript:alert(1)", Snapshot()));
    }

    [Fact]
    public void Staff_mail_is_vietnamese_with_reply_to_valid_customer_email_and_no_token()
    {
        OutboxMessage mail = BookingMail.ForStaff(Snapshot("en"), ["nv1@example.test", "nv2@example.test"], "https://rre.example.test")!;

        Assert.Equal(BookingMail.StaffKind, mail.Kind);
        Assert.Equal(["nv1@example.test", "nv2@example.test"], mail.To);
        Assert.Equal("mau@example.test", mail.ReplyTo);
        Assert.Contains("Đơn vé mới RRE-24A7KQ", mail.Subject);
        Assert.Contains("Ngôn ngữ: Tiếng Anh", mail.Body);
        Assert.Contains("Ghi chú của khách", mail.Body);
        Assert.Contains("https://rre.example.test/quan-ly-ve", mail.Body);
        Assert.DoesNotContain("AbCdEfGhIjKlMnOpQrStUv", mail.Body);
        Assert.DoesNotContain("AbCdEfGhIjKlMnOpQrStUv", mail.Html);
    }

    [Fact]
    public void Staff_mail_is_null_without_recipients() =>
        Assert.Null(BookingMail.ForStaff(Snapshot(), [], "https://rre.example.test"));

    [Fact]
    public void Staff_mail_has_no_reply_to_when_customer_email_is_not_valid() =>
        Assert.Null(BookingMail.ForStaff(Snapshot(email: "khong-hop-le"), ["nv@example.test"], null)!.ReplyTo);

    [Fact]
    public void Html_encodes_every_customer_field_including_note_and_name()
    {
        BookingSnapshot booking = Snapshot(name: "<script>alert(1)</script>", note: "<img src=x onerror=alert(2)>\n<b>đậm</b>");
        foreach (OutboxMessage mail in new[] { BookingMail.ForCustomer(booking, "https://rre.example.test"), BookingMail.ForStaff(booking, ["nv@example.test"], "https://rre.example.test")! })
        {
            Assert.DoesNotContain("<script>", mail.Html);
            Assert.DoesNotContain("<img", mail.Html);
            Assert.DoesNotContain("<b>đậm", mail.Html);
        }

        Assert.Contains("&lt;img", BookingMail.ForStaff(booking, ["nv@example.test"], null)!.Html);
    }

    [Fact]
    public void Line_breaks_in_name_or_event_title_cannot_reach_the_subject()
    {
        BookingSnapshot booking = Snapshot(titleVi: "Đêm nhạc\r\nBcc: ke-xau@example.test");
        foreach (OutboxMessage mail in new[] { BookingMail.ForCustomer(booking, null), BookingMail.ForStaff(booking, ["nv@example.test"], null)! })
        {
            Assert.DoesNotContain('\r', mail.Subject);
            Assert.DoesNotContain('\n', mail.Subject);
        }
    }

    [Fact]
    public void Subject_is_capped()
    {
        BookingSnapshot booking = Snapshot(titleVi: new string('a', 400));
        Assert.True(BookingMail.ForCustomer(booking, null).Subject.Length <= 150);
        Assert.True(BookingMail.ForStaff(booking, ["nv@example.test"], null)!.Subject.Length <= 150);
    }

    [Fact]
    public void Mailer_returns_customer_mail_and_staff_mail_only_when_recipients_exist()
    {
        Assert.Equal(
            [BookingMail.CustomerKind, BookingMail.StaffKind],
            new BookingMailer(new Settings(to: "nv@example.test")).Compose(Snapshot()).Select(m => m.Kind));
        Assert.Equal(
            [BookingMail.CustomerKind],
            new BookingMailer(new Settings()).Compose(Snapshot()).Select(m => m.Kind));
    }

    [Fact]
    public void Reference_matches_the_booking_for_both_mails()
    {
        BookingSnapshot booking = Snapshot();
        Assert.All(new BookingMailer(new Settings(to: "nv@example.test")).Compose(booking), m => Assert.Equal(booking.Reference, m.Reference));
    }

    [Theory]
    [InlineData(0, "0 ₫", "VND 0")]
    [InlineData(1_234_567, "1.234.567 ₫", "VND 1,234,567")]
    public void Money_format(long amount, string vi, string en)
    {
        Assert.Equal(vi, BookingMail.Money(amount, true));
        Assert.Equal(en, BookingMail.Money(amount, false));
    }
}
