using System.Text;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace RedRiver.Entertainment.Core.Consult;

/// <summary>
/// Bản HTML của thư thông báo tư vấn. Viết bằng bảng và style nội dòng để hiển thị đúng trên Gmail, Outlook, điện thoại.
/// Mọi dữ liệu khách đều được mã hóa HTML; liên kết chỉ tạo từ email/điện thoại đã kiểm tra và địa chỉ của website.
/// </summary>
public static class ConsultMailHtml
{
    // Màu theo tokens.css của website.
    private const string _red = "#e51a28";
    private const string _redStrong = "#be1622";
    private const string _ink = "#202320";
    private const string _muted = "#626662";
    private const string _line = "#d9d7d1";
    private const string _warm = "#f7f6f3";
    private const string _font = "-apple-system,'Segoe UI',Roboto,Helvetica,Arial,sans-serif";

    public static string Render(ConsultDraft draft, string received, string needLabel, string? backofficeUrl)
    {
        StringBuilder rows = new();
        Row(rows, "Họ và tên", Text(draft.Name));
        if (draft.Organisation is not null)
        {
            Row(rows, "Công ty/tổ chức", Text(draft.Organisation));
        }

        if (draft.Email is not null)
        {
            Row(rows, "Email", Link($"mailto:{draft.Email}", draft.Email));
        }

        if (draft.Phone is not null)
        {
            Row(rows, "Điện thoại", Link($"tel:{Tel(draft.Phone)}", draft.Phone));
        }

        Row(rows, "Nhu cầu", Text(needLabel));
        if (draft.Topic is not null)
        {
            Row(rows, "Chủ đề", Text(draft.Topic));
        }

        if (draft.PreferredDate is { } day)
        {
            Row(rows, "Ngày dự kiến", Text(day.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)));
        }

        if (draft.Guests is { } guests)
        {
            Row(rows, "Số khách dự kiến", Text(guests.ToString(System.Globalization.CultureInfo.InvariantCulture)));
        }

        Row(rows, "Ngôn ngữ", draft.Culture == "en-US" ? "Tiếng Anh" : "Tiếng Việt");
        if (draft.Source is not null)
        {
            Row(rows, "Trang gửi", Text(draft.Source));
        }

        Row(rows, "Thời điểm", Text($"{received} (giờ Việt Nam)"));

        StringBuilder actions = new();
        if (draft.Email is not null)
        {
            Button(actions, $"mailto:{draft.Email}?subject={Uri.EscapeDataString("Red River Entertainment phản hồi yêu cầu tư vấn của Quý khách")}", "Trả lời khách", primary: true);
        }

        if (draft.Phone is not null)
        {
            Button(actions, $"tel:{Tel(draft.Phone)}", $"Gọi {draft.Phone}", primary: draft.Email is null);
        }

        // Mã hóa từng dòng rồi mới nối bằng <br> (bộ mã hóa biến ký tự xuống dòng thành &#xA;).
        string message = string.Join("<br>", draft.Message.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n').Select(Text));
        string backoffice = backofficeUrl is null
            ? string.Empty
            : $"""
              <tr><td style="padding:8px 32px 0;font:14px/1.6 {_font};color:{_muted}">
                Cập nhật trạng thái xử lý tại <a href="{Attr(backofficeUrl)}" style="color:{_redStrong};font-weight:600;text-decoration:underline">mục Tư vấn trong Backoffice</a>.
              </td></tr>
              """;

        return $"""
            <!DOCTYPE html>
            <html lang="vi">
            <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width,initial-scale=1">
            <meta name="color-scheme" content="light">
            <title>Yêu cầu tư vấn mới</title>
            </head>
            <body style="margin:0;padding:0;background:{_warm}">
            <div style="display:none;max-height:0;overflow:hidden;opacity:0">{Text(draft.Name)} quan tâm {Text(needLabel)}: {Text(Preview(draft.Message))}</div>
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="background:{_warm}">
            <tr><td align="center" style="padding:24px 12px">
              <table role="presentation" width="600" cellpadding="0" cellspacing="0" border="0" style="width:100%;max-width:600px;background:#ffffff;border:1px solid {_line};border-radius:8px;overflow:hidden">
                <tr><td style="height:4px;background:{_red};font-size:0;line-height:0">&nbsp;</td></tr>
                <tr><td style="padding:24px 32px;background:{_ink}">
                  <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0"><tr>
                    <td style="font:700 18px/1 {_font};letter-spacing:3px;color:#ffffff">RED RIVER ENTERTAINMENT</td>
                    <td align="right" style="font:12px/1 {_font};letter-spacing:1px;text-transform:uppercase;color:#c9c7c1">Yêu cầu tư vấn mới</td>
                  </tr></table>
                </td></tr>
                <tr><td style="padding:28px 32px 4px">
                  <span style="display:inline-block;padding:5px 12px;border-radius:999px;background:#fdecee;color:{_redStrong};font:600 12px/1.2 {_font};letter-spacing:.5px;text-transform:uppercase">{Text(needLabel)}</span>
                </td></tr>
                <tr><td style="padding:12px 32px 0;font:700 24px/1.3 {_font};color:{_ink}">{Text(draft.Name)}</td></tr>
                <tr><td style="padding:6px 32px 0;font:14px/1.5 {_font};color:{_muted}">{Text(draft.Organisation ?? "Khách cá nhân")} · {Text(received)}</td></tr>
                <tr><td style="padding:24px 32px 0">
                  <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr><td style="padding:18px 20px;background:{_warm};border-left:4px solid {_red};border-radius:4px;font:15px/1.65 {_font};color:{_ink}">
                      <div style="font:600 12px/1.2 {_font};letter-spacing:.5px;text-transform:uppercase;color:{_muted};padding-bottom:8px">Nội dung</div>
                      {message}
                    </td></tr>
                  </table>
                </td></tr>
                <tr><td style="padding:24px 32px 0">{actions}</td></tr>
                <tr><td style="padding:24px 32px 0">
                  <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="border-top:1px solid {_line}">
            {rows}
                  </table>
                </td></tr>
            {backoffice}
                <tr><td style="padding:28px 32px;font:12px/1.6 {_font};color:{_muted}">
                  Thư tự động từ form Liên hệ của website Red River Entertainment. Bấm <strong>Trả lời</strong> trong hộp thư để phản hồi trực tiếp khách.
                </td></tr>
              </table>
            </td></tr>
            </table>
            </body>
            </html>
            """;
    }

    private static void Row(StringBuilder rows, string label, string valueHtml) =>
        rows.Append($"""
                    <tr>
                      <td width="150" valign="top" style="padding:12px 12px 12px 0;border-bottom:1px solid {_line};font:13px/1.5 {_font};color:{_muted}">{label}</td>
                      <td valign="top" style="padding:12px 0;border-bottom:1px solid {_line};font:600 14px/1.5 {_font};color:{_ink};word-break:break-word">{valueHtml}</td>
                    </tr>

            """);

    private static void Button(StringBuilder actions, string href, string label, bool primary) =>
        actions.Append(primary
            ? $"""<a href="{Attr(href)}" style="display:inline-block;margin:0 8px 8px 0;padding:12px 22px;border-radius:6px;background:{_red};color:#ffffff;font:600 14px/1 {_font};text-decoration:none">{Text(label)}</a>"""
            : $"""<a href="{Attr(href)}" style="display:inline-block;margin:0 8px 8px 0;padding:11px 21px;border-radius:6px;border:1px solid {_ink};color:{_ink};font:600 14px/1 {_font};text-decoration:none">{Text(label)}</a>""");

    private static readonly HtmlEncoder _encoder = HtmlEncoder.Create(UnicodeRanges.All);

    private static string Text(string value) => _encoder.Encode(value);

    private static string Attr(string value) => _encoder.Encode(value);

    private static string Link(string href, string text) =>
        $"""<a href="{Attr(href)}" style="color:{_redStrong};text-decoration:none">{Text(text)}</a>""";

    // Số điện thoại cho liên kết tel: chỉ giữ chữ số và dấu + ở đầu.
    private static string Tel(string phone)
    {
        string digits = new([.. phone.Where(char.IsAsciiDigit)]);
        return phone.TrimStart().StartsWith('+') ? "+" + digits : digits;
    }

    private static string Preview(string message)
    {
        string flat = string.Join(' ', message.Split((char[])['\r', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries));
        return flat.Length <= 90 ? flat : flat[..90] + "…";
    }
}
