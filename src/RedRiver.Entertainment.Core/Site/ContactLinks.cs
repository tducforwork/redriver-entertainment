using System.Text.RegularExpressions;

namespace RedRiver.Entertainment.Core.Site;

// Liên kết sang trang Liên hệ kèm nhu cầu và chủ đề, theo quy ước Phase 1; Phase 7 đọc hai tham số này.
public static partial class ContactLinks
{
    public static string Build(string contactUrl, string need, string? topic)
    {
        char separator = contactUrl.Contains('?', StringComparison.Ordinal) ? '&' : '?';
        string url = $"{contactUrl}{separator}need={Uri.EscapeDataString(need)}";
        return IsTopic(topic) ? $"{url}&topic={topic}" : url;
    }

    /// <summary>Mã `need` theo giá trị Data Type “RRE Nhu cầu”; trống hoặc lạ là thông tin chung.</summary>
    public static string NeedCode(string? choice) => choice switch
    {
        "Thuê hội trường" => "hall",
        "Thuê phòng VIP" => "vip",
        "Tổ chức sự kiện trọn gói" => "full-service",
        "Hợp tác biểu diễn/nghệ sĩ" => "artist",
        "Đặt vé/hỗ trợ đơn" => "ticket-support",
        _ => "general",
    };

    /// <summary>Chủ đề đầu tiên đúng dạng đường dẫn: ô nhập trong CMS, rồi đường dẫn của trang.</summary>
    public static string? Topic(string? chosen, string? fallback) =>
        new[] { chosen?.Trim(), fallback }.FirstOrDefault(IsTopic);

    /// <summary>Mã chủ đề hợp lệ: chữ thường, số, gạch nối, tối đa 80 ký tự.</summary>
    public static bool IsTopicCode(string? topic) => IsTopic(topic);

    private static bool IsTopic(string? topic) => topic is { Length: <= 80 } && Slug().IsMatch(topic);

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex Slug();
}
