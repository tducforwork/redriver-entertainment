namespace RedRiver.Entertainment.Ticketing.Services;

/// <summary>Ô CSV an toàn: chặn chèn công thức khi mở bằng Excel và bao dấu nháy khi cần.</summary>
public static class CsvSafe
{
    public static string Cell(string? value)
    {
        string text = value ?? string.Empty;
        // Ô bắt đầu bằng ký tự công thức (hoặc tab/CR, Excel bỏ qua khi đọc) được thêm dấu nháy đơn phía trước.
        if (text.Length > 0 && text[0] is '=' or '+' or '-' or '@' or '\t' or '\r')
        {
            text = "'" + text;
        }

        return text.IndexOfAny([',', '"', '\n', '\r']) >= 0 ? "\"" + text.Replace("\"", "\"\"") + "\"" : text;
    }
}
