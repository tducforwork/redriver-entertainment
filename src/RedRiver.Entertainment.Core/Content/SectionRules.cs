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

    /// <summary>Tách "700 khách" thành số và đơn vị để đơn vị in nhỏ hơn; giá trị không mở đầu bằng chữ số thì giữ nguyên.</summary>
    public static (string Number, string? Unit) SplitFigure(string value)
    {
        string[] words = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int digits = words.TakeWhile(word => char.IsAsciiDigit(word[0])).Count();
        return digits == 0 || digits == words.Length
            ? (value, null)
            : (string.Join(' ', words[..digits]), string.Join(' ', words[digits..]));
    }
}
