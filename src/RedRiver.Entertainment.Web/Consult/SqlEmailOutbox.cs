using NPoco;
using RedRiver.Entertainment.Core.Mail;
using Umbraco.Cms.Infrastructure.Scoping;

namespace RedRiver.Entertainment.Web.Consult;

public sealed class SqlEmailOutbox(IScopeProvider scopes) : IEmailOutbox
{
    public async Task<OutboxJob?> ClaimAsync(DateTime nowUtc, TimeSpan lease, CancellationToken cancellationToken)
    {
        // Một câu lệnh duy nhất nên hai tiến trình không nhận trùng một thư.
        const string claim = $"""
            ;WITH due AS (
                SELECT TOP (1) * FROM {EmailOutboxRow.Name} WITH (UPDLOCK, READPAST, ROWLOCK)
                WHERE (status = @0 AND nextAttemptUtc <= @2) OR (status = @1 AND lockedUntilUtc <= @2)
                ORDER BY createdUtc)
            UPDATE due SET status = @1, attempts = attempts + 1, lockedUntilUtc = @3
            OUTPUT inserted.*
            """;

        using IScope scope = scopes.CreateScope();
        List<EmailOutboxRow> claimed = await scope.Database.FetchAsync<EmailOutboxRow>(
            new Sql(claim, (int)EmailStatus.Pending, (int)EmailStatus.Sending, nowUtc, nowUtc + lease),
            cancellationToken);
        scope.Complete();
        return claimed.Count == 0 ? null : new OutboxJob(claimed[0].ToMessage(), claimed[0].Attempts);
    }

    public Task MarkSentAsync(Guid id, DateTime nowUtc, CancellationToken cancellationToken) =>
        ExecuteAsync(
            $"UPDATE {EmailOutboxRow.Name} SET status = @1, sentUtc = @2, nextAttemptUtc = NULL, lockedUntilUtc = NULL, errorCode = NULL WHERE id = @0",
            cancellationToken,
            id,
            (int)EmailStatus.Sent,
            nowUtc);

    public Task MarkFailureAsync(
        Guid id, EmailStatus status, DateTime? nextUtc, string errorCode, CancellationToken cancellationToken) =>
        ExecuteAsync(
            $"UPDATE {EmailOutboxRow.Name} SET status = @1, nextAttemptUtc = @2, lockedUntilUtc = NULL, errorCode = @3 WHERE id = @0",
            cancellationToken,
            id,
            (int)status,
            nextUtc!,
            errorCode.Length > EmailOutboxRow.ErrorCodeLimit ? errorCode[..EmailOutboxRow.ErrorCodeLimit] : errorCode);

    private async Task ExecuteAsync(string sql, CancellationToken cancellationToken, params object[] args)
    {
        using IScope scope = scopes.CreateScope();
        await scope.Database.ExecuteAsync(sql, args, cancellationToken);
        scope.Complete();
    }
}
