namespace RedRiver.Entertainment.Core.Content;

// Quy tắc khi xuất bản mà cấu hình trường không tự chặn được.
// Trả null khi hợp lệ, ngược lại trả thông báo tiếng Việt cho biên tập viên.
public static class PublishRules
{
    /// <summary>Trùng giá trị trong Data Type “RRE Chế độ vé”.</summary>
    public const string ExternalMode = "Liên kết ngoài";

    public static string? EventTimes(DateTime? start, DateTime? end, DateTime? doors)
    {
        if (start is null)
        {
            return null;
        }

        if (end <= start)
        {
            return "Thời điểm kết thúc phải sau thời điểm bắt đầu.";
        }

        return doors > start ? "Giờ mở cửa không được sau giờ bắt đầu." : null;
    }

    public static string? ExternalTicket(string? mode, string? url)
    {
        if (mode != ExternalMode)
        {
            return null;
        }

        bool web = Uri.TryCreate(url?.Trim(), UriKind.Absolute, out Uri? link)
            && (link.Scheme == Uri.UriSchemeHttp || link.Scheme == Uri.UriSchemeHttps);
        return web ? null : "Chế độ “Liên kết ngoài” cần liên kết vé đầy đủ, bắt đầu bằng http:// hoặc https://.";
    }

    public static string? PartnersNotAllowed(IEnumerable<(string Name, bool Allowed)> partners)
    {
        string[] blocked = partners.Where(p => !p.Allowed).Select(p => p.Name).ToArray();
        return blocked.Length > 0
            ? $"Chỉ được chọn đối tác đã được phép công bố. Chưa được phép: {string.Join(", ", blocked)}."
            : null;
    }
}
