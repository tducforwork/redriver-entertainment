namespace RedRiver.Entertainment.Core.Consult;

public sealed record RecipientSettings(string? General, IReadOnlyDictionary<string, string?> Needs);

/// <summary>
/// Người nhận thông báo: hộp thư của nhu cầu nếu có, không thì hộp thư chung (không gộp hai danh sách).
/// Không có hộp thư chung thì không gửi, vì đó là nơi nhận mặc định.
/// </summary>
public static class ConsultRecipients
{
    public static IReadOnlyList<string> For(RecipientSettings settings, string need)
    {
        string[] general = Split(settings.General);
        if (general.Length == 0)
        {
            return [];
        }

        string[] own = Split(settings.Needs.FirstOrDefault(pair => string.Equals(pair.Key, need, StringComparison.OrdinalIgnoreCase)).Value);
        return own.Length > 0 ? own : general;
    }

    /// <summary>Tách danh sách cách nhau bởi ";" hoặc ",", bỏ trùng; mục không phải email bị bỏ qua.</summary>
    public static string[] Split(string? list) =>
        [.. Parts(list).Where(ConsultForm.IsEmail).Distinct(StringComparer.OrdinalIgnoreCase)];

    /// <summary>Các mục không phải email trong danh sách (để báo lỗi khi lưu cấu hình).</summary>
    public static string[] Invalid(string? list) => [.. Parts(list).Where(part => !ConsultForm.IsEmail(part))];

    private static IEnumerable<string> Parts(string? list) =>
        (list ?? string.Empty).Split([';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
