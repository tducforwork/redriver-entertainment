using System.Globalization;

namespace RedRiver.Entertainment.Core.Events;

// Chữ thứ, tháng ghi tại đây để không phụ thuộc dữ liệu culture của máy chủ.
public static class EventDates
{
    private static readonly string[] _vietnameseDays =
        ["Chủ nhật", "thứ Hai", "thứ Ba", "thứ Tư", "thứ Năm", "thứ Sáu", "thứ Bảy"];

    public static string Time(DateTimeOffset value, string culture) =>
        value.ToString(IsEnglish(culture) ? "h:mm tt" : "HH:mm", CultureInfo.InvariantCulture);

    public static string Full(DateTimeOffset value, string culture) =>
        IsEnglish(culture)
            ? $"{Time(value, culture)} {value.ToString("dddd d MMM yyyy", CultureInfo.InvariantCulture)}"
            : $"{Time(value, culture)} {_vietnameseDays[(int)value.DayOfWeek]} {value.ToString("dd'/'MM'/'yyyy", CultureInfo.InvariantCulture)}";

    private static bool IsEnglish(string culture) => culture.StartsWith("en", StringComparison.OrdinalIgnoreCase);
}
