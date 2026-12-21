namespace RedRiver.Entertainment.Web.Ticketing;

/// <summary>Mục cấu hình <c>Ticketing</c> của máy chủ. SMTP không nằm ở đây mà ở <c>Umbraco:CMS:Global:Smtp</c>.</summary>
public sealed class TicketingOptions
{
    public const string Section = "Ticketing";

    /// <summary>Mặc định tắt: máy chủ chỉ nhận đơn khi được bật rõ ràng ở từng môi trường.</summary>
    public bool AcceptBookings { get; set; }

    public int PermitLimit { get; set; } = 10;

    public int WindowMinutes { get; set; } = 10;

    /// <summary>Kích thước tối đa thân yêu cầu đặt vé (byte).</summary>
    public int MaxBodyBytes { get; set; } = 65536;

    public RecipientsSection Recipients { get; set; } = new();

    /// <summary>Địa chỉ gốc công khai cho liên kết trong thư khách (ví dụ <c>https://localhost:44397</c>); trống thì dùng <see cref="StaffBaseUrl"/>.</summary>
    public string? PublicBaseUrl { get; set; }

    /// <summary>Địa chỉ gốc cho liên kết mở khu quản lý trong thư nhân viên.</summary>
    public string? StaffBaseUrl { get; set; }

    public sealed class RecipientsSection
    {
        /// <summary>Hộp thư nhận đơn mới, phân tách bằng dấu chấm phẩy. Trống thì không gửi thư nội bộ.</summary>
        public string? Orders { get; set; }
    }
}
