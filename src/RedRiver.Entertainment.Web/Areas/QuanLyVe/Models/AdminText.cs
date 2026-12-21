using System.Globalization;
using RedRiver.Entertainment.Ticketing.Model;
using RedRiver.Entertainment.Ticketing.Services;

namespace RedRiver.Entertainment.Web.Areas.QuanLyVe.Models;

/// <summary>Nhãn tiếng Việt của khu quản lý vé.</summary>
public static class AdminText
{
    private static readonly CultureInfo _vi = CultureInfo.GetCultureInfo("vi-VN");

    public static string Status(BookingStatus status) => status switch
    {
        BookingStatus.New => "Mới",
        BookingStatus.Contacted => "Đã liên hệ",
        BookingStatus.Paid => "Đã thanh toán",
        _ => "Đã hủy",
    };

    public static string Money(long vnd) => string.Create(_vi, $"{vnd:N0} ₫");

    /// <summary>Giờ Việt Nam (UTC+7, không đổi giờ mùa).</summary>
    public static string Time(DateTime utc) => utc.AddHours(7).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

    /// <summary>Giá trị cho ô <c>datetime-local</c>.</summary>
    public static string Local(DateTime? utc) => utc?.AddHours(7).ToString("yyyy-MM-dd'T'HH:mm", CultureInfo.InvariantCulture) ?? string.Empty;

    public static string Email(int status) => status switch
    {
        0 => "Chờ gửi",
        1 => "Đang gửi",
        2 => "Đã gửi",
        _ => "Lỗi",
    };

    public static string EmailKind(string kind) => kind == "booking-staff" ? "Thư cho người phụ trách" : "Thư cho khách";

    public static string? Message(string? code) => code switch
    {
        null or "" => null,
        "config" => "Đã lưu cấu hình bán vé.",
        "tier" => "Đã lưu hạng vé.",
        "deleted" => "Đã xóa hạng vé.",
        "status" => "Đã đổi trạng thái đơn.",
        "resent" => "Đã đặt các thư lỗi về chờ gửi lại.",
        AdminError.Invalid => "Dữ liệu chưa hợp lệ. Kiểm tra tên hạng, giá, số lượng, thời gian và độ dài.",
        AdminError.Capacity => "Không giảm sức chứa xuống dưới số vé đang được giữ.",
        AdminError.HasBookings => "Hạng vé đã có đơn nên không xóa được. Hãy ngừng dùng hạng này.",
        AdminError.Transition => "Không chuyển được sang trạng thái này.",
        AdminError.NoteRequired => "Hủy đơn đã thanh toán cần ghi chú lý do.",
        AdminError.Stale => "Đơn vừa được người khác thay đổi. Trang đã tải lại, hãy kiểm tra rồi thử lại.",
        AdminError.NotFound => "Không tìm thấy mục này.",
        "nothing-to-resend" => "Không có thư lỗi nào để gửi lại.",
        _ => "Không thực hiện được.",
    };

    public static bool IsError(string? code) => code is not (null or "config" or "tier" or "deleted" or "status" or "resent");
}
