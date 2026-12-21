using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RedRiver.Entertainment.Core.Mail;
using RedRiver.Entertainment.Ticketing.Model;
using RedRiver.Entertainment.Ticketing.Rules;

namespace RedRiver.Entertainment.Ticketing.Services;

/// <summary>
/// Tạo đơn trong một giao dịch có khóa hạng vé (thiết kế Phase 8 mục 4): không bán vượt, không tin giá từ trình duyệt,
/// gửi lặp cùng <c>key</c> trả lại đơn cũ, thư xếp hàng trong cùng giao dịch.
/// </summary>
public sealed class BookingService(
    IDbContextFactory<TicketingDbContext> contexts,
    IBookingMailer mailer,
    Func<string>? codeSource = null) : IBookingService
{
    private readonly Func<string> _newCode = codeSource ?? BookingCode.Generate;

    private const int _maxAttempts = 5;
    private const string _codeIndex = "IX_Bookings_Code";
    private const string _keyIndex = "IX_Bookings_SubmissionKey";

    public async Task<BookingResult> CreateAsync(
        EventRef evt, BookingDraft draft, DateTimeOffset now, CancellationToken cancellationToken)
    {
        for (int attempt = 0; attempt < _maxAttempts; attempt++)
        {
            try
            {
                return await AttemptAsync(evt, draft, now, cancellationToken);
            }
            catch (DbUpdateException exception) when (IsUnique(exception, _codeIndex))
            {
                // Hai đơn ở hai sự kiện khác nhau sinh trùng mã: bỏ giao dịch, sinh mã khác.
            }
            catch (DbUpdateException exception) when (IsUnique(exception, _keyIndex))
            {
                // Hai lượt gửi cùng key gặp nhau: lượt sau trả lại đơn của lượt trước.
                await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
                var existing = await db.Bookings.AsNoTracking()
                    .Where(b => b.SubmissionKey == draft.Key)
                    .Select(b => new { b.Code, b.AccessToken })
                    .FirstOrDefaultAsync(cancellationToken);
                if (existing is not null)
                {
                    return BookingResult.Duplicate(existing.Code, existing.AccessToken);
                }
            }
        }

        return BookingResult.Rejected(RejectReason.Invalid);
    }

    private async Task<BookingResult> AttemptAsync(
        EventRef evt, BookingDraft draft, DateTimeOffset now, CancellationToken cancellationToken)
    {
        await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
        TicketEvent? ticketEvent = await db.TicketEvents.AsNoTracking()
            .FirstOrDefaultAsync(e => e.ContentKey == evt.ContentKey, cancellationToken);
        if (ticketEvent is null)
        {
            return BookingResult.Rejected(RejectReason.NotOpen);
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        // Khóa mọi hạng của sự kiện theo thứ tự Id: các đơn của cùng sự kiện xếp hàng, không deadlock.
        List<TicketTier> tiers = await db.TicketTiers
            .FromSql($"SELECT * FROM ticketing.TicketTiers WITH (UPDLOCK, ROWLOCK) WHERE TicketEventId = {ticketEvent.Id}")
            .OrderBy(t => t.Id)
            .ToListAsync(cancellationToken);

        var existing = await db.Bookings.AsNoTracking()
            .Where(b => b.SubmissionKey == draft.Key)
            .Select(b => new { b.Code, b.AccessToken, b.TicketEventId })
            .FirstOrDefaultAsync(cancellationToken);
        if (existing is not null)
        {
            return existing.TicketEventId == ticketEvent.Id
                ? BookingResult.Duplicate(existing.Code, existing.AccessToken)
                : BookingResult.Rejected(RejectReason.Invalid);
        }

        Dictionary<int, int> held = await HeldAsync(db, ticketEvent.Id, cancellationToken);
        List<TierStock> stock = [.. tiers.Select(t => new TierStock(t.Id, t.IsActive, t.Capacity, held.GetValueOrDefault(t.Id)))];
        SalesState state = SalesRules.Evaluate(
            new SalesConfig(ticketEvent.SalesEnabled, ticketEvent.OpenFromUtc, ticketEvent.CloseAtUtc),
            stock,
            evt.Start,
            evt.End,
            now);
        if (state != SalesState.Open)
        {
            return BookingResult.Rejected(state switch
            {
                SalesState.SoldOut => RejectReason.SoldOut,
                SalesState.Closed or SalesState.Ended => RejectReason.Closed,
                _ => RejectReason.NotOpen,
            });
        }

        long quantity = draft.Lines.Sum(l => (long)l.Quantity);
        if (draft.Lines.Count == 0 || quantity < 1 || quantity > ticketEvent.MaxPerBooking || draft.Lines.Any(l => l.Quantity < 1))
        {
            return BookingResult.Rejected(RejectReason.TooMany);
        }

        Dictionary<int, TicketTier> byId = tiers.ToDictionary(t => t.Id);
        List<BookingItem> items = [];
        foreach (BookingLine line in draft.Lines)
        {
            if (!byId.TryGetValue(line.TierId, out TicketTier? tier) || !tier.IsActive)
            {
                return BookingResult.Rejected(RejectReason.Invalid, line.TierId);
            }

            if (line.Quantity > Math.Max(0, tier.Capacity - held.GetValueOrDefault(tier.Id)))
            {
                return BookingResult.Rejected(RejectReason.SoldOut, tier.Id);
            }

            // Giá và tên lấy từ database; không dùng giá trị nào từ trình duyệt.
            items.Add(new BookingItem
            {
                TicketTierId = tier.Id,
                TierNameVi = tier.NameVi,
                TierNameEn = tier.NameEn,
                Quantity = line.Quantity,
                UnitPrice = tier.Price,
            });
        }

        DateTime nowUtc = now.UtcDateTime;
        string token = BookingCode.NewToken();
        Booking booking = new()
        {
            Code = _newCode(),
            TicketEventId = ticketEvent.Id,
            Name = draft.Name,
            Phone = draft.Phone,
            Email = draft.Email,
            Note = draft.Note,
            Total = BookingTotals.Sum(items.Select(i => (i.UnitPrice, i.Quantity))),
            Status = BookingStatus.New,
            Culture = draft.Culture,
            Source = "web",
            SubmissionKey = draft.Key,
            AccessToken = token,
            CreatedUtc = nowUtc,
            UpdatedUtc = nowUtc,
            Items = items,
            History = [new BookingEvent { FromStatus = null, ToStatus = BookingStatus.New, Actor = "khach", CreatedUtc = nowUtc }],
        };
        db.Bookings.Add(booking);
        await db.SaveChangesAsync(cancellationToken);

        BookingSnapshot snapshot = new(
            BookingCode.Reference(booking.Id),
            booking.Code,
            token,
            booking.Culture,
            booking.Name,
            booking.Phone,
            booking.Email,
            booking.Note,
            booking.Total,
            evt,
            [.. items.Select(i => new SnapshotLine(i.TierNameVi, i.TierNameEn, i.Quantity, i.UnitPrice))],
            ticketEvent.PaymentNoteVi,
            ticketEvent.PaymentNoteEn,
            nowUtc);
        foreach (OutboxMessage message in Compose(snapshot))
        {
            db.EmailOutbox.Add(ToRow(message, nowUtc));
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return BookingResult.Created(booking.Code, token);
    }

    // Soạn thư lỗi không được làm mất đơn: đơn vẫn lưu, khu quản lý thấy đơn chưa có thư.
    private IReadOnlyList<OutboxMessage> Compose(BookingSnapshot snapshot)
    {
        try
        {
            return mailer.Compose(snapshot);
        }
        catch (Exception)
        {
            return [];
        }
    }

    /// <summary>Số vé đang giữ theo hạng (đơn chưa hủy).</summary>
    internal static async Task<Dictionary<int, int>> HeldAsync(TicketingDbContext db, int ticketEventId, CancellationToken cancellationToken) =>
        await db.BookingItems
            .Where(i => i.Booking.TicketEventId == ticketEventId && i.Booking.Status != BookingStatus.Cancelled)
            .GroupBy(i => i.TicketTierId)
            .Select(g => new { TierId = g.Key, Quantity = g.Sum(i => i.Quantity) })
            .ToDictionaryAsync(x => x.TierId, x => x.Quantity, cancellationToken);

    internal static EmailOutboxRow ToRow(OutboxMessage message, DateTime nowUtc) => new()
    {
        Id = message.Id,
        Kind = message.Kind,
        Reference = message.Reference,
        Recipients = string.Join(';', message.To),
        ReplyTo = message.ReplyTo,
        Subject = message.Subject.Length > 300 ? message.Subject[..300] : message.Subject,
        Body = message.Body,
        Html = message.Html,
        Status = (int)EmailStatus.Pending,
        CreatedUtc = nowUtc,
        NextAttemptUtc = nowUtc,
    };

    private static bool IsUnique(DbUpdateException exception, string index) =>
        exception.InnerException is SqlException { Number: 2601 or 2627 } sql
        && sql.Message.Contains(index, StringComparison.Ordinal);
}
