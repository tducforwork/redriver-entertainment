using System.Text.RegularExpressions;

namespace RedRiver.Entertainment.Core.Site;

/// <summary>
/// Mã phân tích nhập ở Cấu hình website (tab “Mã phân tích”). Mã sai dạng trả null để không lọt vào đoạn script.
/// </summary>
public sealed partial record AnalyticsCodes(string? AnalyticsId, string? TagManagerId, string? HeadCode)
{
    public static AnalyticsCodes None { get; } = new(null, null, null);

    /// <param name="enabled">False ở máy phát triển, trang xem trước và trang có mã truy cập trong địa chỉ.</param>
    public static AnalyticsCodes From(bool enabled, string? analyticsId, string? tagManagerId, string? headCode) =>
        enabled
            ? new(
                Match(MeasurementId(), analyticsId),
                Match(ContainerId(), tagManagerId),
                string.IsNullOrWhiteSpace(headCode) ? null : headCode.Trim())
            : None;

    private static string? Match(Regex pattern, string? value)
    {
        string code = value?.Trim().ToUpperInvariant() ?? string.Empty;
        return pattern.IsMatch(code) ? code : null;
    }

    [GeneratedRegex(@"\AG-[A-Z0-9]{4,20}\z")]
    private static partial Regex MeasurementId();

    [GeneratedRegex(@"\AGTM-[A-Z0-9]{4,12}\z")]
    private static partial Regex ContainerId();
}
