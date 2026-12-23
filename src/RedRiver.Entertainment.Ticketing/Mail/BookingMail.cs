using System.Globalization;
using System.Net;
using System.Text;
using RedRiver.Entertainment.Core.Consult;
using RedRiver.Entertainment.Core.Mail;
using RedRiver.Entertainment.Ticketing.Services;

namespace RedRiver.Entertainment.Ticketing.Mail;

/// <summary>Địa chỉ gốc và người nhận cấu hình ở máy chủ; thay đổi có hiệu lực không cần khởi động lại.</summary>
public interface IBookingMailSettings
{
    /// <summary>Địa chỉ gốc công khai cho liên kết trong thư khách; null thì thư chỉ có mã đơn.</summary>
    string? PublicBaseUrl { get; }

    /// <summary>Địa chỉ gốc cho liên kết mở khu quản lý trong thư nhân viên.</summary>
    string? StaffBaseUrl { get; }

    /// <summary>Hộp thư nhận đơn mới; rỗng thì không có thư nội bộ.</summary>
    IReadOnlyList<string> StaffRecipients { get; }
}

/// <summary>
/// Thư của đơn vé (thiết kế Phase 8 mục 6): cho khách theo ngôn ngữ đã đặt, cho người phụ trách bằng tiếng Việt.
/// Thư nhân viên không chứa mã truy cập. Mọi dữ liệu khách được mã hóa trong HTML và gộp một dòng trong tiêu đề.
/// </summary>
public static class BookingMail
{
    public const string CustomerKind = "booking-customer";
    public const string StaffKind = "booking-staff";

    private const int _subjectLimit = 150;

    private static readonly CultureInfo _vi = CultureInfo.GetCultureInfo("vi-VN");
    private static readonly CultureInfo _en = CultureInfo.GetCultureInfo("en-US");

    public static OutboxMessage ForCustomer(BookingSnapshot booking, string? publicBaseUrl)
    {
        bool vi = booking.Culture != "en";
        CultureInfo culture = vi ? _vi : _en;
        string title = OneLine(vi ? booking.Event.TitleVi : booking.Event.TitleEn);
        string when = Time(booking.Event.Start, vi);
        string payment = Payment(booking, vi);
        string? link = ConfirmationUrl(publicBaseUrl, booking);
        string[] lines = [.. booking.Lines.Select(l => $"- {Tier(l, vi)} × {l.Quantity}: {Money(l.UnitPrice * l.Quantity, vi)}")];

        List<string?> text = vi
            ?
            [
                $"Kính gửi Quý khách {booking.Name},",
                string.Empty,
                $"Red River Entertainment trân trọng cảm ơn và đã nhận yêu cầu giữ chỗ của Quý khách. Mã đơn: {booking.Code}",
                $"Sự kiện: {title}",
                $"Thời gian: {when}",
                string.Empty,
                .. lines,
                $"Tổng tạm tính: {Money(booking.Total, vi)}",
                string.Empty,
                "Thanh toán:",
                payment,
                string.Empty,
                "Thư này chưa phải vé điện tử. Đơn được xác nhận sau khi nhân viên của chúng tôi liên hệ và nhận thanh toán.",
                link is null ? null : $"Xem đơn: {link}",
            ]
            :
            [
                $"Dear {booking.Name},",
                string.Empty,
                $"Thank you. Red River Entertainment has received your booking request. Booking code: {booking.Code}",
                $"Event: {title}",
                $"Time: {when}",
                string.Empty,
                .. lines,
                $"Estimated total: {Money(booking.Total, vi)}",
                string.Empty,
                "Payment:",
                payment,
                string.Empty,
                "This is not an e-ticket. Your booking is confirmed once our staff contact you and payment is received.",
                link is null ? null : $"View your booking: {link}",
            ];
        string subject = OneLine(vi ? $"Xác nhận giữ chỗ {booking.Code} — {title}" : $"Booking received {booking.Code} — {title}");
        string html = Html(
            vi ? "Đã nhận yêu cầu giữ chỗ" : "Booking request received",
            [
                (vi ? "Mã đơn" : "Booking code", booking.Code),
                (vi ? "Sự kiện" : "Event", title),
                (vi ? "Thời gian" : "Time", when),
                (vi ? "Tổng tạm tính" : "Estimated total", Money(booking.Total, vi)),
            ],
            lines,
            payment,
            link,
            vi ? "Xem đơn" : "View your booking");
        return new OutboxMessage(
            Guid.NewGuid(),
            CustomerKind,
            booking.Reference,
            [booking.Email],
            null,
            Truncate(subject),
            string.Join('\n', text.Where(line => line is not null)),
            html);
    }

    /// <summary>Thư nội bộ tiếng Việt; null khi không có người nhận.</summary>
    public static OutboxMessage? ForStaff(BookingSnapshot booking, IReadOnlyList<string> recipients, string? staffBaseUrl)
    {
        if (recipients.Count == 0)
        {
            return null;
        }

        string title = OneLine(booking.Event.TitleVi);
        string created = booking.CreatedUtc.AddHours(7).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
        string[] lines = [.. booking.Lines.Select(l => $"- {l.TierNameVi} × {l.Quantity}: {Money(l.UnitPrice * l.Quantity, true)}")];
        string? manage = ManageUrl(staffBaseUrl);
        string?[] text =
        [
            "Red River Entertainment nhận được một đơn giữ chỗ vé mới.",
            string.Empty,
            $"Mã đơn: {booking.Code}",
            $"Thời điểm: {created} (giờ Việt Nam)",
            $"Sự kiện: {title} ({Time(booking.Event.Start, true)})",
            $"Họ và tên: {booking.Name}",
            $"Điện thoại: {booking.Phone}",
            $"Email: {booking.Email}",
            $"Ngôn ngữ: {(booking.Culture == "en" ? "Tiếng Anh" : "Tiếng Việt")}",
            string.Empty,
            .. lines,
            $"Tổng tạm tính: {Money(booking.Total, true)}",
            booking.Note is null ? null : $"\nGhi chú của khách:\n{booking.Note}",
            manage is null ? null : $"\nXử lý tại: {manage}",
        ];
        string html = Html(
            "Đơn giữ chỗ mới",
            [
                ("Mã đơn", booking.Code),
                ("Sự kiện", title),
                ("Khách", booking.Name),
                ("Điện thoại", booking.Phone),
                ("Email", booking.Email),
                ("Tổng tạm tính", Money(booking.Total, true)),
                .. booking.Note is null ? Array.Empty<(string, string)>() : [("Ghi chú", booking.Note)],
            ],
            lines,
            null,
            manage,
            "Mở khu quản lý");
        return new OutboxMessage(
            Guid.NewGuid(),
            StaffKind,
            booking.Reference,
            recipients,
            ConsultForm.IsEmail(booking.Email) ? booking.Email : null,
            Truncate(OneLine($"[Red River Entertainment] Đơn vé mới {booking.Code} — {title}")),
            string.Join('\n', text.Where(line => line is not null)),
            html);
    }

    public static string? ConfirmationUrl(string? baseUrl, BookingSnapshot booking) =>
        Absolute(baseUrl) is { } root
            ? new Uri(root, $"/{(booking.Culture == "en" ? "en" : "vi")}/booking/{Uri.EscapeDataString(booking.Code)}?t={Uri.EscapeDataString(booking.Token)}").AbsoluteUri
            : null;

    public static string? ManageUrl(string? baseUrl) => Absolute(baseUrl) is { } root ? new Uri(root, "/quan-ly-ve").AbsoluteUri : null;

    public static string Money(long vnd, bool vi) =>
        vi ? string.Create(_vi, $"{vnd:N0} ₫") : string.Create(_en, $"VND {vnd:N0}");

    private static Uri? Absolute(string? value) =>
        Uri.TryCreate(value, UriKind.Absolute, out Uri? uri) && uri.Scheme is "https" or "http" ? uri : null;

    private static string Time(DateTimeOffset start, bool vi) =>
        start.ToString(vi ? "HH:mm dddd dd/MM/yyyy" : "h:mm tt, dddd d MMMM yyyy", vi ? _vi : _en) + (vi ? " (giờ Việt Nam)" : " (Vietnam time)");

    private static string Tier(SnapshotLine line, bool vi) => OneLine(vi ? line.TierNameVi : line.TierNameEn);

    private static string Payment(BookingSnapshot booking, bool vi)
    {
        string? note = vi ? booking.PaymentNoteVi : booking.PaymentNoteEn;
        return string.IsNullOrWhiteSpace(note)
            ? vi
                ? "Nhân viên sẽ liên hệ với Quý khách để xác nhận và hướng dẫn thanh toán."
                : "Our staff will contact you to confirm and explain how to pay."
            : note.Trim();
    }

    // Tiêu đề thư là một dòng; dữ liệu đã được gộp dòng ở form nhưng giữ thêm một lớp bảo vệ ở đây.
    private static string OneLine(string value) =>
        string.Join(' ', new string([.. value.Where(c => !char.IsControl(c) || char.IsWhiteSpace(c))])
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static string Truncate(string subject) => subject.Length > _subjectLimit ? subject[.._subjectLimit] : subject;

    private static string Html(
        string heading,
        IEnumerable<(string Label, string Value)> rows,
        IEnumerable<string> lines,
        string? paymentNote,
        string? link,
        string linkText)
    {
        StringBuilder html = new();
        html.Append("<div style=\"font-family:Arial,sans-serif;font-size:15px;line-height:1.5;color:#222\">");
        html.Append("<h2 style=\"margin:0 0 12px\">").Append(WebUtility.HtmlEncode(heading)).Append("</h2><table cellpadding=\"4\">");
        foreach ((string label, string value) in rows)
        {
            html.Append("<tr><td><b>").Append(WebUtility.HtmlEncode(label)).Append("</b></td><td>")
                .Append(WebUtility.HtmlEncode(value).ReplaceLineEndings("<br>")).Append("</td></tr>");
        }

        html.Append("</table><ul>");
        foreach (string line in lines)
        {
            html.Append("<li>").Append(WebUtility.HtmlEncode(line.TrimStart('-', ' '))).Append("</li>");
        }

        html.Append("</ul>");
        if (paymentNote is not null)
        {
            html.Append("<p>").Append(WebUtility.HtmlEncode(paymentNote).ReplaceLineEndings("<br>")).Append("</p>");
        }

        if (link is not null)
        {
            html.Append("<p><a href=\"").Append(WebUtility.HtmlEncode(link)).Append("\">").Append(WebUtility.HtmlEncode(linkText)).Append("</a></p>");
        }

        return html.Append("</div>").ToString();
    }
}

/// <summary>Soạn hai thư của một đơn: khách (luôn có) và người phụ trách (khi có người nhận).</summary>
public sealed class BookingMailer(IBookingMailSettings settings) : IBookingMailer
{
    public IReadOnlyList<OutboxMessage> Compose(BookingSnapshot booking)
    {
        List<OutboxMessage> messages = [BookingMail.ForCustomer(booking, settings.PublicBaseUrl ?? settings.StaffBaseUrl)];
        if (BookingMail.ForStaff(booking, settings.StaffRecipients, settings.StaffBaseUrl) is { } staff)
        {
            messages.Add(staff);
        }

        return messages;
    }
}
