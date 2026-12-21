using NPoco;
using RedRiver.Entertainment.Core.Consult;
using RedRiver.Entertainment.Core.Mail;
using Umbraco.Cms.Infrastructure.Scoping;

namespace RedRiver.Entertainment.Web.Consult;

/// <summary>Phần đọc và xử lý yêu cầu cho Backoffice.</summary>
public sealed partial class SqlConsultStore : IConsultAdmin
{
    // Tình trạng thư của một yêu cầu là tình trạng của thư mới nhất: gửi lại thành công thì hết lỗi.
    private const string _latestMail = $"""
        FROM {ConsultRequestRow.Name} r
        OUTER APPLY (SELECT TOP (1) status FROM {EmailOutboxRow.Name}
            WHERE kind = '{ConsultMail.Kind}' AND reference = r.id ORDER BY createdUtc DESC) e
        WHERE 1 = 1
        """;

    public async Task<ConsultPage> ListAsync(ConsultFilter filter, CancellationToken cancellationToken)
    {
        using IScope scope = scopes.CreateScope();
        int total = await scope.Database.ExecuteScalarAsync<int>(Filtered("SELECT COUNT(*)", filter), cancellationToken);
        Sql page = Filtered(
            "SELECT r.id AS Id, r.receivedUtc AS ReceivedUtc, r.name AS PersonName, r.organisation AS Organisation, r.email AS Email, r.phone AS Phone, r.need AS Need, r.preferredDate AS PreferredDate, r.guests AS Guests, r.status AS Status, e.status AS MailStatus",
            filter);
        page.Append(
            "ORDER BY r.receivedUtc DESC, r.id OFFSET @0 ROWS FETCH NEXT @1 ROWS ONLY",
            (filter.Page - 1) * ConsultFilter.PageSize,
            ConsultFilter.PageSize);
        List<ListRow> rows = await scope.Database.FetchAsync<ListRow>(page, cancellationToken);
        int failed = await scope.Database.ExecuteScalarAsync<int>(
            Filtered("SELECT COUNT(*)", filter with { EmailFailed = true, Page = 1 }), cancellationToken);
        scope.Complete();
        return new ConsultPage(
            [.. rows.Select(row => new ConsultListItem(
                row.Id,
                AsUtc(row.ReceivedUtc),
                row.PersonName,
                row.Organisation,
                row.Email,
                row.Phone,
                row.Need,
                row.PreferredDate is { } day ? DateOnly.FromDateTime(day) : null,
                row.Guests,
                (ConsultStatus)row.Status,
                (EmailStatus?)row.MailStatus))],
            total,
            filter.Page,
            ConsultFilter.PageSize,
            failed);
    }

    public async Task<ConsultDetail?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        using IScope scope = scopes.CreateScope();
        ConsultRequestRow? row = await scope.Database.SingleOrDefaultByIdAsync<ConsultRequestRow>(id, cancellationToken);
        EmailOutboxRow? mail = row is null
            ? null
            : (await scope.Database.FetchAsync<EmailOutboxRow>(
                new Sql(
                    $"SELECT TOP (1) * FROM {EmailOutboxRow.Name} WHERE kind = @0 AND reference = @1 ORDER BY createdUtc DESC",
                    ConsultMail.Kind,
                    id),
                cancellationToken)).FirstOrDefault();
        scope.Complete();
        return row is null
            ? null
            : new ConsultDetail(
                row.ToRequest(),
                row.Note,
                AsUtc(row.UpdatedUtc),
                row.UpdatedBy,
                mail is null ? null : (EmailStatus)mail.Status,
                mail?.Attempts ?? 0,
                mail?.ErrorCode,
                AsUtc(mail?.SentUtc));
    }

    public async Task<bool> SetStatusAsync(
        Guid id, ConsultStatus status, string? note, string actor, DateTime nowUtc, CancellationToken cancellationToken)
    {
        string? trimmed = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        if (trimmed is { Length: > ConsultRequestRow.NoteLimit })
        {
            trimmed = trimmed[..ConsultRequestRow.NoteLimit];
        }

        using IScope scope = scopes.CreateScope();
        int changed = await scope.Database.ExecuteAsync(
            $"UPDATE {ConsultRequestRow.Name} SET status = @1, note = @2, updatedUtc = @3, updatedBy = @4 WHERE id = @0",
            [id, (int)status, trimmed!, nowUtc, actor.Length > 255 ? actor[..255] : actor],
            cancellationToken);
        scope.Complete();
        return changed > 0;
    }

    public async Task<bool> ResendAsync(Guid id, DateTime nowUtc, CancellationToken cancellationToken)
    {
        using IScope scope = scopes.CreateScope();
        // Chỉ thư đã xong (lỗi hoặc đã gửi) mới đặt lại; thư đang chờ hay đang gửi thì để nguyên, tránh gửi đôi.
        int reset = await scope.Database.ExecuteAsync(
            $"UPDATE {EmailOutboxRow.Name} SET status = @2, attempts = 0, nextAttemptUtc = @3, lockedUntilUtc = NULL, errorCode = NULL, sentUtc = NULL WHERE kind = @0 AND reference = @1 AND status IN (@4, @5)",
            [ConsultMail.Kind, id, (int)EmailStatus.Pending, nowUtc, (int)EmailStatus.Failed, (int)EmailStatus.Sent],
            cancellationToken);
        scope.Complete();
        return reset > 0;
    }

    private static Sql Filtered(string select, ConsultFilter filter)
    {
        Sql sql = new($"{select} {_latestMail}");
        if (filter.FromUtc is DateTime from)
        {
            sql.Append("AND r.receivedUtc >= @0", from);
        }

        if (filter.ToUtcExclusive is DateTime to)
        {
            sql.Append("AND r.receivedUtc < @0", to);
        }

        if (filter.Need is not null)
        {
            sql.Append("AND r.need = @0", filter.Need);
        }

        if (filter.Status is ConsultStatus status)
        {
            sql.Append("AND r.status = @0", (int)status);
        }

        if (filter.EmailFailed)
        {
            sql.Append("AND e.status = @0", (int)EmailStatus.Failed);
        }

        if (filter.Search is not null)
        {
            string like = "%" + EscapeLike(filter.Search) + "%";
            sql.Append("AND (r.name LIKE @0 ESCAPE '\\' OR r.email LIKE @0 ESCAPE '\\' OR r.phone LIKE @0 ESCAPE '\\')", like);
        }

        return sql;
    }

    private static string EscapeLike(string value) =>
        value.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("%", "\\%", StringComparison.Ordinal)
            .Replace("_", "\\_", StringComparison.Ordinal)
            .Replace("[", "\\[", StringComparison.Ordinal);

    private static DateTime AsUtc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);

    private static DateTime? AsUtc(DateTime? value) => value is DateTime known ? AsUtc(known) : null;

    private sealed class ListRow
    {
        public Guid Id { get; set; }

        public DateTime ReceivedUtc { get; set; }

        public string PersonName { get; set; } = string.Empty;

        public string? Organisation { get; set; }

        public string? Email { get; set; }

        public string? Phone { get; set; }

        public string Need { get; set; } = string.Empty;

        public DateTime? PreferredDate { get; set; }

        public int? Guests { get; set; }

        public int Status { get; set; }

        public int? MailStatus { get; set; }
    }
}
