using System.Globalization;

namespace RedRiver.Entertainment.Core.Consult;

/// <summary>Bộ lọc danh sách ở Backoffice; giá trị không hiểu được thì bỏ qua.</summary>
public sealed record ConsultFilter(
    DateTime? FromUtc,
    DateTime? ToUtcExclusive,
    string? Need,
    ConsultStatus? Status,
    bool EmailFailed,
    string? Search,
    int Page)
{
    public const int PageSize = 20;
    public const int SearchLimit = 100;

    private const int _lastPage = 100000;

    public static ConsultFilter Parse(
        string? from, string? to, string? need, string? status, bool emailFailed, string? search, int page)
    {
        string text = (search ?? string.Empty).Trim();
        return new(
            StartOfDay(from),
            StartOfDay(to)?.AddDays(1),
            ConsultNeeds.IsValid(need) ? need : null,
            ParseStatus(status),
            emailFailed,
            text.Length == 0 ? null : text.Length > SearchLimit ? text[..SearchLimit] : text,
            Math.Clamp(page, 1, _lastPage));
    }

    /// <summary>Chỉ nhận tên trạng thái, không nhận số.</summary>
    public static ConsultStatus? ParseStatus(string? value)
    {
        foreach (ConsultStatus status in Enum.GetValues<ConsultStatus>())
        {
            if (string.Equals(status.ToString(), value, StringComparison.OrdinalIgnoreCase))
            {
                return status;
            }
        }

        return null;
    }

    // Ngày theo giờ Việt Nam (không đổi giờ mùa) nên đầu ngày là 17:00 UTC hôm trước.
    private static DateTime? StartOfDay(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly day)
        && day.Year is >= 2000 and <= 9000
            ? day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc).AddHours(-7)
            : null;
}

/// <summary>Cảnh báo chung ở đầu danh sách; chỉ nêu vấn đề cần xử lý trước.</summary>
public static class ConsultWarning
{
    public static string? For(bool mailConfigured, bool hasRecipients, bool hasFailedEmail) =>
        !mailConfigured ? "smtp" : !hasRecipients ? "recipients" : hasFailedEmail ? "failed" : null;
}
