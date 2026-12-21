using Microsoft.Extensions.Options;
using RedRiver.Entertainment.Core.Consult;
using RedRiver.Entertainment.Ticketing.Mail;

namespace RedRiver.Entertainment.Web.Ticketing;

/// <summary>Đọc cấu hình thư đặt vé từ mục <c>Ticketing</c>; địa chỉ nhận sai bị bỏ, không làm hỏng đơn.</summary>
public sealed class BookingMailSettings(IOptionsMonitor<TicketingOptions> options) : IBookingMailSettings
{
    public string? PublicBaseUrl => Clean(options.CurrentValue.PublicBaseUrl);

    public string? StaffBaseUrl => Clean(options.CurrentValue.StaffBaseUrl);

    public IReadOnlyList<string> StaffRecipients =>
        [.. ConsultRecipients.Split(options.CurrentValue.Recipients.Orders).Where(ConsultForm.IsEmail)];

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
