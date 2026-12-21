using System.Globalization;
using System.Text;

namespace RedRiver.Entertainment.Ticketing.Services;

/// <summary>Một dòng đơn trong danh sách và xuất CSV.</summary>
public sealed record BookingRow(
    int Id,
    string Code,
    Guid EventContentKey,
    DateTime CreatedUtc,
    string Status,
    string Name,
    string Phone,
    string Email,
    string Culture,
    int Tickets,
    long Total,
    string Items,
    string? Note);

public static class BookingExport
{
    private static readonly string[] _header =
    [
        "Mã đơn", "Thời điểm (giờ Việt Nam)", "Sự kiện", "Trạng thái", "Họ và tên", "Điện thoại", "Email", "Ngôn ngữ",
        "Số vé", "Vé", "Tổng tạm tính (VND)", "Ghi chú của khách",
    ];

    /// <summary>UTF-8 có BOM để Excel đọc đúng tiếng Việt; dòng kết thúc CRLF.</summary>
    public static byte[] ToCsv(IEnumerable<BookingRow> rows, Func<Guid, string> eventName)
    {
        StringBuilder csv = new();
        csv.Append(string.Join(',', _header.Select(CsvSafe.Cell))).Append("\r\n");
        foreach (BookingRow row in rows)
        {
            string[] cells =
            [
                row.Code,
                row.CreatedUtc.AddHours(7).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture),
                eventName(row.EventContentKey),
                row.Status,
                row.Name,
                row.Phone,
                row.Email,
                row.Culture,
                row.Tickets.ToString(CultureInfo.InvariantCulture),
                row.Items,
                row.Total.ToString(CultureInfo.InvariantCulture),
                row.Note ?? string.Empty,
            ];
            csv.Append(string.Join(',', cells.Select(CsvSafe.Cell))).Append("\r\n");
        }

        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.ToString())];
    }
}
