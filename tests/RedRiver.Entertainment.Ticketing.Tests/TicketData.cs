using Microsoft.EntityFrameworkCore;
using RedRiver.Entertainment.Core.Mail;
using RedRiver.Entertainment.Ticketing.Model;
using RedRiver.Entertainment.Ticketing.Rules;
using RedRiver.Entertainment.Ticketing.Services;

namespace RedRiver.Entertainment.Ticketing.Tests;

/// <summary>Dữ liệu và công cụ chung cho test tích hợp.</summary>
internal static class TicketData
{
    public static readonly DateTimeOffset Now = new(2026, 12, 21, 12, 0, 0, TimeSpan.FromHours(7));

    public static EventRef Event(Guid? key = null, DateTimeOffset? start = null, DateTimeOffset? end = null) =>
        new(key ?? Guid.NewGuid(), start ?? new DateTimeOffset(2027, 1, 16, 20, 0, 0, TimeSpan.FromHours(7)), end, "MẪU Đêm nhạc", "SAMPLE Concert");

    /// <summary>Tạo cấu hình bán và các hạng; trả Id hạng theo thứ tự đã truyền.</summary>
    public static async Task<int[]> SeedAsync(
        IDbContextFactory<TicketingDbContext> factory,
        EventRef evt,
        (string Name, long Price, int Capacity, bool Active)[] tiers,
        bool enabled = true,
        DateTime? openFromUtc = null,
        DateTime? closeAtUtc = null,
        int maxPerBooking = 10)
    {
        await using TicketingDbContext db = await factory.CreateDbContextAsync();
        TicketEvent ticketEvent = new()
        {
            ContentKey = evt.ContentKey,
            SalesEnabled = enabled,
            OpenFromUtc = openFromUtc,
            CloseAtUtc = closeAtUtc,
            MaxPerBooking = maxPerBooking,
            PaymentNoteVi = "MẪU: chuyển khoản",
            PaymentNoteEn = "SAMPLE: bank transfer",
            CreatedUtc = Now.UtcDateTime,
            UpdatedUtc = Now.UtcDateTime,
            Tiers =
            [
                .. tiers.Select((t, i) => new TicketTier
                {
                    NameVi = $"MẪU {t.Name}",
                    NameEn = $"SAMPLE {t.Name}",
                    Price = t.Price,
                    Capacity = t.Capacity,
                    IsActive = t.Active,
                    SortOrder = i,
                }),
            ],
        };
        db.TicketEvents.Add(ticketEvent);
        await db.SaveChangesAsync();
        return [.. ticketEvent.Tiers.OrderBy(t => t.SortOrder).Select(t => t.Id)];
    }

    public static BookingDraft Draft(Guid? key = null, params BookingLine[] lines) =>
        new(key ?? Guid.NewGuid(), "vi", "MẪU Nguyễn Văn A", "0912345678", "mau@example.test", "Ghi chú MẪU", lines);

    public static async Task<int> HeldAsync(IDbContextFactory<TicketingDbContext> factory, int tierId)
    {
        await using TicketingDbContext db = await factory.CreateDbContextAsync();
        return await db.BookingItems.Where(i => i.TicketTierId == tierId && i.Booking.Status != BookingStatus.Cancelled)
            .SumAsync(i => (int?)i.Quantity) ?? 0;
    }
}

/// <summary>Soạn hai thư cố định để kiểm tra xếp hàng cùng giao dịch.</summary>
internal sealed class TwoMailsMailer : IBookingMailer
{
    public IReadOnlyList<OutboxMessage> Compose(BookingSnapshot booking) =>
    [
        new(Guid.NewGuid(), "booking-customer", booking.Reference, [booking.Email], null, $"Đơn {booking.Code}", "Nội dung MẪU", "<p>MẪU</p>"),
        new(Guid.NewGuid(), "booking-staff", booking.Reference, ["nhan-vien@example.test"], booking.Email, $"Đơn mới {booking.Code}", "Nội dung MẪU", null),
    ];
}

internal sealed class ThrowingMailer : IBookingMailer
{
    public IReadOnlyList<OutboxMessage> Compose(BookingSnapshot booking) => throw new InvalidOperationException("lỗi soạn thư giả");
}
