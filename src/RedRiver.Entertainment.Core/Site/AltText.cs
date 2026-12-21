namespace RedRiver.Entertainment.Core.Site;

/// <summary>
/// Chọn văn bản thay thế (alt) của ảnh: giá trị người gọi truyền vào trước, rồi alt của ảnh theo ngôn ngữ trang, rồi alt ở
/// ngôn ngữ còn lại (đọc được còn hơn rỗng). Rỗng khi không có gì; ảnh trang trí để alt rỗng là hợp lệ.
/// </summary>
public static class AltText
{
    public static string Pick(string? explicitAlt, string? vi, string? en, string? cultureName)
    {
        if (!string.IsNullOrWhiteSpace(explicitAlt))
        {
            return explicitAlt.Trim();
        }

        bool english = cultureName?.StartsWith("en", StringComparison.OrdinalIgnoreCase) == true;
        string? first = english ? en : vi;
        string? second = english ? vi : en;
        return (!string.IsNullOrWhiteSpace(first) ? first : second)?.Trim() ?? string.Empty;
    }
}
