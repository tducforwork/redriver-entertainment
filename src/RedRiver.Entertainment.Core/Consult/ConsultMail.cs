using System.Globalization;
using RedRiver.Entertainment.Core.Mail;

namespace RedRiver.Entertainment.Core.Consult;

/// <summary>Thư thông báo cho người phụ trách: tiếng Việt, bản HTML kèm bản chữ thường.</summary>
public static class ConsultMail
{
    public const string Kind = "consult";

    private const int _subjectLimit = 150;

    private static readonly Dictionary<string, string> _needs = new()
    {
        ["hall"] = "Thuê hội trường",
        ["vip"] = "Thuê phòng VIP",
        ["full-service"] = "Tổ chức sự kiện trọn gói",
        ["artist"] = "Hợp tác biểu diễn/nghệ sĩ",
        ["ticket-support"] = "Đặt vé/hỗ trợ đơn",
        [ConsultNeeds.General] = "Thông tin chung",
    };

    /// <summary>Tên nhu cầu trong thư (tiếng Việt, không phụ thuộc nội dung CMS).</summary>
    public static string NeedLabel(string code) => _needs.GetValueOrDefault(code, code);

    /// <summary>Địa chỉ mở khu vực Tư vấn; null khi máy chủ chưa khai báo địa chỉ ứng dụng.</summary>
    public static string? BackofficeUrl(string? applicationUrl) =>
        Uri.TryCreate(applicationUrl, UriKind.Absolute, out Uri? url) && url.Scheme is "https" or "http"
            ? new Uri(url, "/umbraco/section/tu-van").AbsoluteUri
            : null;

    /// <summary>Soạn thư; null khi không có người nhận (không có hộp thư chung): khi đó không xếp thư vào hàng đợi.</summary>
    public static OutboxMessage? Compose(
        ConsultRequest request, IReadOnlyList<string> to, string? backofficeUrl)
    {
        if (to.Count == 0)
        {
            return null;
        }

        ConsultDraft draft = request.Draft;
        string need = NeedLabel(draft.Need);
        // Việt Nam không đổi giờ mùa nên cộng cố định.
        string received = request.ReceivedUtc.AddHours(7).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
        string?[] lines =
        [
            "Red River Entertainment nhận được một yêu cầu tư vấn.",
            string.Empty,
            $"Thời điểm: {received} (giờ Việt Nam)",
            $"Họ và tên: {draft.Name}",
            draft.Organisation is null ? null : $"Công ty/tổ chức: {draft.Organisation}",
            draft.Email is null ? null : $"Email: {draft.Email}",
            draft.Phone is null ? null : $"Điện thoại: {draft.Phone}",
            $"Nhu cầu: {need}",
            draft.Topic is null ? null : $"Chủ đề: {draft.Topic}",
            draft.PreferredDate is null
                ? null
                : $"Ngày dự kiến: {draft.PreferredDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}",
            draft.Guests is null ? null : $"Số khách dự kiến: {draft.Guests.Value.ToString(CultureInfo.InvariantCulture)}",
            $"Ngôn ngữ: {(draft.Culture == "en-US" ? "Tiếng Anh" : "Tiếng Việt")}",
            draft.Source is null ? null : $"Trang gửi: {draft.Source}",
            string.Empty,
            "Nội dung:",
            draft.Message,
            backofficeUrl is null ? null : $"\nXử lý tại: {backofficeUrl}",
        ];
        string subject = $"[Red River Entertainment] Yêu cầu tư vấn: {need} — {draft.Name}";
        return new OutboxMessage(
            Guid.NewGuid(),
            Kind,
            request.Id,
            to,
            draft.Email,
            OneLine(subject),
            string.Join('\n', lines.Where(line => line is not null)),
            ConsultMailHtml.Render(draft, received, need, backofficeUrl));
    }

    // Tiêu đề thư là một dòng; dữ liệu khách đã được gộp dòng nhưng giữ thêm một lớp bảo vệ ở đây.
    private static string OneLine(string subject)
    {
        string flat = string.Join(' ', subject.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return flat.Length > _subjectLimit ? flat[.._subjectLimit] : flat;
    }
}
