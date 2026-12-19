using System.Text.Json;

namespace RedRiver.Entertainment.Core.Content;

// Đọc giá trị thô mà Umbraco lưu cho ô chọn trang và danh sách thả xuống.
public static class PickerValues
{
    private const string _documentPrefix = "umb://document/";

    // Ô chọn trang lưu "umb://document/{guid},umb://document/{guid}".
    public static IReadOnlyList<Guid> Documents(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? []
            : value
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(udi => udi.StartsWith(_documentPrefix, StringComparison.OrdinalIgnoreCase))
                .Select(udi => Guid.TryParse(udi[_documentPrefix.Length..], out Guid key) ? key : Guid.Empty)
                .Where(key => key != Guid.Empty)
                .ToArray();

    // Danh sách thả xuống lưu mảng JSON: ["Liên kết ngoài"].
    public static string? DropdownSingle(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return value.TrimStart().StartsWith('[')
            ? JsonSerializer.Deserialize<string[]>(value)?.FirstOrDefault()
            : value;
    }
}
