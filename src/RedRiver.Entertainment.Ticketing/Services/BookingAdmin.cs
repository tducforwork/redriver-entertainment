using Microsoft.EntityFrameworkCore;
using RedRiver.Entertainment.Ticketing.Model;
using RedRiver.Entertainment.Ticketing.Rules;

namespace RedRiver.Entertainment.Ticketing.Services;

public sealed record EventSummary(int Id, Guid ContentKey, bool SalesEnabled, int Tiers, int Orders, int Tickets);

public sealed record TierDetail(
    int Id, string NameVi, string NameEn, string? DescriptionVi, string? DescriptionEn,
    long Price, int Capacity, int Held, int SortOrder, bool IsActive, bool HasBookings);

public sealed record EventDetail(
    int Id, Guid ContentKey, bool SalesEnabled, DateTime? OpenFromUtc, DateTime? CloseAtUtc, int MaxPerBooking,
    string? PaymentNoteVi, string? PaymentNoteEn, IReadOnlyList<TierDetail> Tiers);

public sealed record ConfigEdit(
    bool SalesEnabled, DateTime? OpenFromUtc, DateTime? CloseAtUtc, int MaxPerBooking,
    string? PaymentNoteVi, string? PaymentNoteEn);

public sealed record TierEdit(
    int? Id, string? NameVi, string? NameEn, string? DescriptionVi, string? DescriptionEn,
    long Price, int Capacity, int SortOrder, bool IsActive);

/// <summary>Kết quả thao tác quản lý: mã lỗi ổn định cho giao diện ánh xạ thành thông báo.</summary>
public sealed record AdminResult(bool Ok, string? Error = null, int? Id = null)
{
    public static AdminResult Success(int? id = null) => new(true, null, id);

    public static AdminResult Fail(string error) => new(false, error);
}

public static class AdminError
{
    public const string NotFound = "not-found";
    public const string Invalid = "invalid";
    public const string Capacity = "capacity-below-held";
    public const string HasBookings = "has-bookings";
    public const string Transition = "transition";
    public const string NoteRequired = "note-required";
    public const string Stale = "stale";
}

public sealed record EmailState(string Kind, int Status, int Attempts, string? ErrorCode, DateTime? SentUtc);

public sealed record HistoryLine(BookingStatus? From, BookingStatus To, string Actor, string? Note, DateTime CreatedUtc);

public sealed record BookingDetail(
    int Id, string Code, int EventId, Guid EventContentKey, string Name, string Phone, string Email, string? Note,
    long Total, BookingStatus Status, string Culture, DateTime CreatedUtc, DateTime UpdatedUtc,
    IReadOnlyList<SnapshotLine> Lines, IReadOnlyList<HistoryLine> History, IReadOnlyList<EmailState> Emails);

public sealed record BookingPage(IReadOnlyList<BookingRow> Rows, int Total, int Page, int Pages);

public sealed record StatusStat(BookingStatus Status, int Orders, int Tickets, long Revenue);

public interface IBookingAdmin
{
    Task<IReadOnlyList<EventSummary>> ListEventsAsync(CancellationToken cancellationToken);

    /// <summary>Tạo cấu hình tắt cho sự kiện chưa có (nếu đã có thì trả cấu hình đó).</summary>
    Task<int> EnsureEventAsync(Guid contentKey, DateTime nowUtc, CancellationToken cancellationToken);

    Task<EventDetail?> GetEventAsync(int id, CancellationToken cancellationToken);

    Task<AdminResult> SaveConfigAsync(int id, ConfigEdit edit, DateTime nowUtc, CancellationToken cancellationToken);

    Task<AdminResult> SaveTierAsync(int eventId, TierEdit edit, DateTime nowUtc, CancellationToken cancellationToken);

    Task<AdminResult> DeleteTierAsync(int eventId, int tierId, CancellationToken cancellationToken);

    Task<BookingPage> ListAsync(BookingFilter filter, CancellationToken cancellationToken);

    Task<IReadOnlyList<BookingRow>> ListAllAsync(BookingFilter filter, int limit, CancellationToken cancellationToken);

    Task<BookingDetail?> GetAsync(int id, CancellationToken cancellationToken);

    Task<AdminResult> ChangeStatusAsync(
        int id, BookingStatus expected, BookingStatus to, string? note, string actor, DateTime nowUtc,
        CancellationToken cancellationToken);

    /// <summary>Đặt lại các thư lỗi của đơn về chờ gửi; trả số thư được đặt lại.</summary>
    Task<int> ResendEmailAsync(int bookingId, DateTime nowUtc, CancellationToken cancellationToken);

    Task<int> FailedEmailCountAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<StatusStat>> StatsAsync(int eventId, CancellationToken cancellationToken);
}

public sealed class BookingAdmin(IDbContextFactory<TicketingDbContext> contexts) : IBookingAdmin
{
    private const int _maxPerBookingLimit = 100;
    private const int _capacityLimit = 1_000_000;
    private const long _priceLimit = 1_000_000_000;

    public async Task<IReadOnlyList<EventSummary>> ListEventsAsync(CancellationToken cancellationToken)
    {
        await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
        var events = await db.TicketEvents.AsNoTracking().OrderBy(e => e.Id)
            .Select(e => new { e.Id, e.ContentKey, e.SalesEnabled, Tiers = e.Tiers.Count })
            .ToListAsync(cancellationToken);
        var orders = await db.Bookings.AsNoTracking().Where(b => b.Status != BookingStatus.Cancelled)
            .GroupBy(b => b.TicketEventId)
            .Select(g => new { Id = g.Key, Orders = g.Count(), Tickets = g.Sum(b => b.Items.Sum(i => i.Quantity)) })
            .ToDictionaryAsync(x => x.Id, cancellationToken);
        return [.. events.Select(e => new EventSummary(
            e.Id, e.ContentKey, e.SalesEnabled, e.Tiers,
            orders.TryGetValue(e.Id, out var o) ? o.Orders : 0,
            orders.TryGetValue(e.Id, out var t) ? t.Tickets : 0))];
    }

    public async Task<int> EnsureEventAsync(Guid contentKey, DateTime nowUtc, CancellationToken cancellationToken)
    {
        await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
        int? existing = await db.TicketEvents.Where(e => e.ContentKey == contentKey).Select(e => (int?)e.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (existing is { } id)
        {
            return id;
        }

        TicketEvent created = new() { ContentKey = contentKey, SalesEnabled = false, CreatedUtc = nowUtc, UpdatedUtc = nowUtc };
        db.TicketEvents.Add(created);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return created.Id;
        }
        catch (DbUpdateException)
        {
            // Hai người cùng tạo: lấy bản của người đến trước.
            return await db.TicketEvents.AsNoTracking().Where(e => e.ContentKey == contentKey).Select(e => e.Id)
                .FirstAsync(cancellationToken);
        }
    }

    public async Task<EventDetail?> GetEventAsync(int id, CancellationToken cancellationToken)
    {
        await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
        TicketEvent? ticketEvent = await db.TicketEvents.AsNoTracking().Include(e => e.Tiers)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (ticketEvent is null)
        {
            return null;
        }

        Dictionary<int, int> held = await BookingService.HeldAsync(db, id, cancellationToken);
        HashSet<int> used = [.. await db.BookingItems.Where(i => i.Booking.TicketEventId == id)
            .Select(i => i.TicketTierId).Distinct().ToListAsync(cancellationToken)];
        return new EventDetail(
            ticketEvent.Id, ticketEvent.ContentKey, ticketEvent.SalesEnabled, ticketEvent.OpenFromUtc, ticketEvent.CloseAtUtc,
            ticketEvent.MaxPerBooking, ticketEvent.PaymentNoteVi, ticketEvent.PaymentNoteEn,
            [.. ticketEvent.Tiers.OrderBy(t => t.SortOrder).ThenBy(t => t.Id).Select(t => new TierDetail(
                t.Id, t.NameVi, t.NameEn, t.DescriptionVi, t.DescriptionEn, t.Price, t.Capacity,
                held.GetValueOrDefault(t.Id), t.SortOrder, t.IsActive, used.Contains(t.Id)))]);
    }

    public async Task<AdminResult> SaveConfigAsync(int id, ConfigEdit edit, DateTime nowUtc, CancellationToken cancellationToken)
    {
        if (edit.MaxPerBooking is < 1 or > _maxPerBookingLimit
            || (edit.OpenFromUtc is { } open && edit.CloseAtUtc is { } close && close <= open)
            || Length(edit.PaymentNoteVi) > TicketEvent.PaymentNoteLimit
            || Length(edit.PaymentNoteEn) > TicketEvent.PaymentNoteLimit)
        {
            return AdminResult.Fail(AdminError.Invalid);
        }

        await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
        TicketEvent? ticketEvent = await db.TicketEvents.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (ticketEvent is null)
        {
            return AdminResult.Fail(AdminError.NotFound);
        }

        ticketEvent.SalesEnabled = edit.SalesEnabled;
        ticketEvent.OpenFromUtc = edit.OpenFromUtc;
        ticketEvent.CloseAtUtc = edit.CloseAtUtc;
        ticketEvent.MaxPerBooking = edit.MaxPerBooking;
        ticketEvent.PaymentNoteVi = Clean(edit.PaymentNoteVi);
        ticketEvent.PaymentNoteEn = Clean(edit.PaymentNoteEn);
        ticketEvent.UpdatedUtc = nowUtc;
        await db.SaveChangesAsync(cancellationToken);
        return AdminResult.Success(id);
    }

    public async Task<AdminResult> SaveTierAsync(int eventId, TierEdit edit, DateTime nowUtc, CancellationToken cancellationToken)
    {
        string? nameVi = Clean(edit.NameVi);
        string? nameEn = Clean(edit.NameEn);
        if (nameVi is null || nameEn is null || nameVi.Length > TicketTier.NameLimit || nameEn.Length > TicketTier.NameLimit
            || Length(edit.DescriptionVi) > TicketTier.DescriptionLimit || Length(edit.DescriptionEn) > TicketTier.DescriptionLimit
            || edit.Price is < 0 or > _priceLimit || edit.Capacity is < 0 or > _capacityLimit)
        {
            return AdminResult.Fail(AdminError.Invalid);
        }

        await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        // Cùng khóa với lúc tạo đơn: đổi sức chứa và đặt vé không chen nhau.
        List<TicketTier> tiers = await db.TicketTiers
            .FromSql($"SELECT * FROM ticketing.TicketTiers WITH (UPDLOCK, ROWLOCK) WHERE TicketEventId = {eventId}")
            .OrderBy(t => t.Id).ToListAsync(cancellationToken);
        if (!await db.TicketEvents.AnyAsync(e => e.Id == eventId, cancellationToken))
        {
            return AdminResult.Fail(AdminError.NotFound);
        }

        TicketTier tier;
        if (edit.Id is { } tierId)
        {
            TicketTier? found = tiers.FirstOrDefault(t => t.Id == tierId);
            if (found is null)
            {
                return AdminResult.Fail(AdminError.NotFound);
            }

            Dictionary<int, int> held = await BookingService.HeldAsync(db, eventId, cancellationToken);
            if (edit.Capacity < held.GetValueOrDefault(tierId))
            {
                return AdminResult.Fail(AdminError.Capacity);
            }

            tier = found;
        }
        else
        {
            tier = new TicketTier { TicketEventId = eventId };
            db.TicketTiers.Add(tier);
        }

        // Đổi giá chỉ áp cho đơn mới: các dòng đơn đã lưu giữ giá và tên lúc đặt.
        tier.NameVi = nameVi;
        tier.NameEn = nameEn;
        tier.DescriptionVi = Clean(edit.DescriptionVi);
        tier.DescriptionEn = Clean(edit.DescriptionEn);
        tier.Price = edit.Price;
        tier.Capacity = edit.Capacity;
        tier.SortOrder = edit.SortOrder;
        tier.IsActive = edit.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        await db.TicketEvents.Where(e => e.Id == eventId)
            .ExecuteUpdateAsync(set => set.SetProperty(e => e.UpdatedUtc, nowUtc), cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return AdminResult.Success(tier.Id);
    }

    public async Task<AdminResult> DeleteTierAsync(int eventId, int tierId, CancellationToken cancellationToken)
    {
        await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        TicketTier? tier = await db.TicketTiers
            .FromSql($"SELECT * FROM ticketing.TicketTiers WITH (UPDLOCK, ROWLOCK) WHERE Id = {tierId} AND TicketEventId = {eventId}")
            .FirstOrDefaultAsync(cancellationToken);
        if (tier is null)
        {
            return AdminResult.Fail(AdminError.NotFound);
        }

        // Hạng đã có đơn (kể cả đơn đã hủy) chỉ được ngừng dùng để lịch sử đơn còn nguyên.
        if (await db.BookingItems.AnyAsync(i => i.TicketTierId == tierId, cancellationToken))
        {
            return AdminResult.Fail(AdminError.HasBookings);
        }

        db.TicketTiers.Remove(tier);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return AdminResult.Success();
    }

    public async Task<BookingPage> ListAsync(BookingFilter filter, CancellationToken cancellationToken)
    {
        await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
        IQueryable<Booking> query = Filtered(db, filter);
        int total = await query.CountAsync(cancellationToken);
        int pages = Math.Max(1, (total + BookingFilter.PageSize - 1) / BookingFilter.PageSize);
        int page = Math.Min(filter.Page, pages);
        List<Booking> rows = await query.OrderByDescending(b => b.CreatedUtc).ThenByDescending(b => b.Id)
            .Skip((page - 1) * BookingFilter.PageSize).Take(BookingFilter.PageSize)
            .Include(b => b.Items).Include(b => b.TicketEvent).AsNoTracking().ToListAsync(cancellationToken);
        return new BookingPage([.. rows.Select(ToRow)], total, page, pages);
    }

    public async Task<IReadOnlyList<BookingRow>> ListAllAsync(BookingFilter filter, int limit, CancellationToken cancellationToken)
    {
        await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
        List<Booking> rows = await Filtered(db, filter).OrderByDescending(b => b.CreatedUtc).ThenByDescending(b => b.Id)
            .Take(limit).Include(b => b.Items).Include(b => b.TicketEvent).AsNoTracking().ToListAsync(cancellationToken);
        return [.. rows.Select(ToRow)];
    }

    public async Task<BookingDetail?> GetAsync(int id, CancellationToken cancellationToken)
    {
        await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
        Booking? booking = await db.Bookings.AsNoTracking().Include(b => b.Items).Include(b => b.History)
            .Include(b => b.TicketEvent).FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        if (booking is null)
        {
            return null;
        }

        Guid reference = BookingCode.Reference(booking.Id);
        List<EmailState> emails = await db.EmailOutbox.AsNoTracking().Where(m => m.Reference == reference)
            .OrderBy(m => m.CreatedUtc).Select(m => new EmailState(m.Kind, m.Status, m.Attempts, m.ErrorCode, m.SentUtc))
            .ToListAsync(cancellationToken);
        return new BookingDetail(
            booking.Id, booking.Code, booking.TicketEventId, booking.TicketEvent.ContentKey, booking.Name, booking.Phone,
            booking.Email, booking.Note, booking.Total, booking.Status, booking.Culture, booking.CreatedUtc, booking.UpdatedUtc,
            [.. booking.Items.OrderBy(i => i.Id).Select(i => new SnapshotLine(i.TierNameVi, i.TierNameEn, i.Quantity, i.UnitPrice))],
            [.. booking.History.OrderBy(h => h.Id).Select(h => new HistoryLine(h.FromStatus, h.ToStatus, h.Actor, h.Note, h.CreatedUtc))],
            emails);
    }

    public async Task<AdminResult> ChangeStatusAsync(
        int id, BookingStatus expected, BookingStatus to, string? note, string actor, DateTime nowUtc,
        CancellationToken cancellationToken)
    {
        string? text = Clean(note);
        if (text?.Length > Booking.NoteLimit)
        {
            return AdminResult.Fail(AdminError.Invalid);
        }

        await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        Booking? booking = await db.Bookings
            .FromSql($"SELECT * FROM ticketing.Bookings WITH (UPDLOCK, ROWLOCK) WHERE Id = {id}")
            .FirstOrDefaultAsync(cancellationToken);
        if (booking is null)
        {
            return AdminResult.Fail(AdminError.NotFound);
        }

        // Người khác đã đổi trạng thái trong lúc màn hình đang mở: không ghi đè.
        if (booking.Status != expected)
        {
            return AdminResult.Fail(AdminError.Stale);
        }

        if (!BookingStatusRules.CanMove(booking.Status, to, text))
        {
            return AdminResult.Fail(
                booking.Status == BookingStatus.Paid && to == BookingStatus.Cancelled
                    ? AdminError.NoteRequired
                    : AdminError.Transition);
        }

        db.BookingEvents.Add(new BookingEvent
        {
            BookingId = booking.Id,
            FromStatus = booking.Status,
            ToStatus = to,
            Actor = actor.Length > BookingEvent.ActorLimit ? actor[..BookingEvent.ActorLimit] : actor,
            Note = text,
            CreatedUtc = nowUtc,
        });
        booking.Status = to;
        booking.UpdatedUtc = nowUtc;
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return AdminResult.Success(id);
    }

    public async Task<int> ResendEmailAsync(int bookingId, DateTime nowUtc, CancellationToken cancellationToken)
    {
        await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
        Guid reference = BookingCode.Reference(bookingId);
        return await db.EmailOutbox.Where(m => m.Reference == reference && m.Status == (int)Core.Mail.EmailStatus.Failed)
            .ExecuteUpdateAsync(
                set => set.SetProperty(m => m.Status, (int)Core.Mail.EmailStatus.Pending)
                    .SetProperty(m => m.Attempts, 0)
                    .SetProperty(m => m.NextAttemptUtc, nowUtc)
                    .SetProperty(m => m.LockedUntilUtc, (DateTime?)null)
                    .SetProperty(m => m.ErrorCode, (string?)null),
                cancellationToken);
    }

    public async Task<int> FailedEmailCountAsync(CancellationToken cancellationToken)
    {
        await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
        return await db.EmailOutbox.CountAsync(
            m => m.Kind.StartsWith("booking-") && m.Status == (int)Core.Mail.EmailStatus.Failed, cancellationToken);
    }

    public async Task<IReadOnlyList<StatusStat>> StatsAsync(int eventId, CancellationToken cancellationToken)
    {
        await using TicketingDbContext db = await contexts.CreateDbContextAsync(cancellationToken);
        var rows = await db.Bookings.AsNoTracking().Where(b => b.TicketEventId == eventId)
            .GroupBy(b => b.Status)
            .Select(g => new { Status = g.Key, Orders = g.Count(), Tickets = g.Sum(b => b.Items.Sum(i => i.Quantity)), Revenue = g.Sum(b => b.Total) })
            .ToListAsync(cancellationToken);
        return [.. Enum.GetValues<BookingStatus>().Select(status =>
            rows.FirstOrDefault(r => r.Status == status) is { } r
                ? new StatusStat(status, r.Orders, r.Tickets, r.Revenue)
                : new StatusStat(status, 0, 0, 0))];
    }

    private static IQueryable<Booking> Filtered(TicketingDbContext db, BookingFilter filter)
    {
        IQueryable<Booking> query = db.Bookings.AsQueryable();
        if (filter.EventId is { } eventId)
        {
            query = query.Where(b => b.TicketEventId == eventId);
        }

        if (filter.Status is { } status)
        {
            query = query.Where(b => b.Status == status);
        }

        if (filter.From is { } from)
        {
            DateTime start = from.ToDateTime(TimeOnly.MinValue).AddHours(-7);
            query = query.Where(b => b.CreatedUtc >= start);
        }

        if (filter.To is { } to)
        {
            DateTime end = to.AddDays(1).ToDateTime(TimeOnly.MinValue).AddHours(-7);
            query = query.Where(b => b.CreatedUtc < end);
        }

        if (filter.Search is { } search)
        {
            string like = "%" + EscapeLike(search) + "%";
            query = query.Where(b => EF.Functions.Like(b.Code, like, "\\")
                || EF.Functions.Like(b.Phone, like, "\\")
                || EF.Functions.Like(b.Email, like, "\\")
                || EF.Functions.Like(b.Name, like, "\\"));
        }

        return query;
    }

    private static string EscapeLike(string value) =>
        value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");

    private static BookingRow ToRow(Booking b) => new(
        b.Id, b.Code, b.TicketEvent.ContentKey, b.CreatedUtc, b.Status.ToString(), b.Name, b.Phone, b.Email, b.Culture,
        b.Items.Sum(i => i.Quantity), b.Total,
        string.Join("; ", b.Items.OrderBy(i => i.Id).Select(i => $"{i.TierNameVi} × {i.Quantity}")), b.Note);

    private static int Length(string? value) => value?.Length ?? 0;

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
