using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RedRiver.Entertainment.Ticketing.Model;
using RedRiver.Entertainment.Ticketing.Rules;

namespace RedRiver.Entertainment.Ticketing.Services;

/// <summary>Đơn hiển thị cho khách trên trang xác nhận.</summary>
public sealed record BookingView(
    string Code,
    string Culture,
    BookingStatus Status,
    string Name,
    long Total,
    Guid EventContentKey,
    IReadOnlyList<SnapshotLine> Lines,
    string? PaymentNoteVi,
    string? PaymentNoteEn,
    DateTime CreatedUtc);

public interface IBookingLookup
{
    /// <summary>Null khi sai mã đơn hoặc sai mã truy cập: hai trường hợp không phân biệt được từ bên ngoài.</summary>
    Task<BookingView?> FindAsync(string? code, string? token, CancellationToken cancellationToken);
}

public sealed class BookingLookup(IDbContextFactory<TicketingDbContext> contexts) : IBookingLookup
{
    public async Task<BookingView?> FindAsync(string? code, string? token, CancellationToken cancellationToken)
    {
        if (!BookingCode.IsWellFormed(code) || token is not { Length: Booking.TokenLength })
        {
            return null;
        }

        await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
        Booking? booking = await db.Bookings.AsNoTracking()
            .Include(b => b.Items)
            .Include(b => b.TicketEvent)
            .FirstOrDefaultAsync(b => b.Code == code, cancellationToken);
        // So sánh thời gian hằng, cả khi không có đơn, để thời gian trả lời không lộ mã đơn nào tồn tại.
        byte[] expected = Encoding.UTF8.GetBytes(booking?.AccessToken ?? new string('-', Booking.TokenLength));
        bool match = CryptographicOperations.FixedTimeEquals(expected, Encoding.UTF8.GetBytes(token));
        if (booking is null || !match)
        {
            return null;
        }

        return new BookingView(
            booking.Code,
            booking.Culture,
            booking.Status,
            booking.Name,
            booking.Total,
            booking.TicketEvent.ContentKey,
            [.. booking.Items.OrderBy(i => i.Id).Select(i => new SnapshotLine(i.TierNameVi, i.TierNameEn, i.Quantity, i.UnitPrice))],
            booking.TicketEvent.PaymentNoteVi,
            booking.TicketEvent.PaymentNoteEn,
            booking.CreatedUtc);
    }
}
