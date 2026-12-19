namespace RedRiver.Entertainment.Core.Content;

// Quy tắc chọn nội dung cho các section trang giới thiệu (thiết kế Phase 5).
public static class SectionRules
{
    /// <summary>Mục nhân viên chọn tay; chưa chọn thì lấy mới nhất.</summary>
    public static IReadOnlyList<T> PickedOrLatest<T>(
        IReadOnlyList<T> picked,
        IEnumerable<T> all,
        Func<T, DateTime> date,
        int take) =>
        picked.Count > 0 ? [.. picked.Take(take)] : [.. all.OrderByDescending(date).Take(take)];

    /// <summary>Con số, thông số chỉ hiện khi có đủ tên và giá trị.</summary>
    public static IReadOnlyList<(string Label, string Value)> Facts(IEnumerable<(string? Label, string? Value)> items) =>
        [.. items
            .Where(item => !string.IsNullOrWhiteSpace(item.Label) && !string.IsNullOrWhiteSpace(item.Value))
            .Select(item => (item.Label!.Trim(), item.Value!.Trim()))];
}
