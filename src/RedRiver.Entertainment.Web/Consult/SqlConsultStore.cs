using Microsoft.Data.SqlClient;
using NPoco;
using RedRiver.Entertainment.Core.Consult;
using RedRiver.Entertainment.Core.Mail;
using Umbraco.Cms.Infrastructure.Scoping;

namespace RedRiver.Entertainment.Web.Consult;

public sealed partial class SqlConsultStore(IScopeProvider scopes) : IConsultStore
{
    // Cùng nội dung gửi lại trong khoảng này được coi là một yêu cầu (người dùng mở hai tab, gửi lại sau lỗi mạng).
    private static readonly TimeSpan _sameContentWindow = TimeSpan.FromMinutes(10);

    public async Task<bool> TryAddAsync(ConsultRequest request, OutboxMessage? mail, CancellationToken cancellationToken)
    {
        try
        {
            using IScope scope = scopes.CreateScope();
            // Khóa khoảng đến hết transaction: hai request cùng lúc xếp hàng thay vì một cái gặp lỗi.
            int existing = await scope.Database.ExecuteScalarAsync<int>(
                new Sql(
                    $"SELECT COUNT(*) FROM {ConsultRequestRow.Name} WITH (UPDLOCK, HOLDLOCK) WHERE submissionKey = @0 OR (contentHash = @1 AND receivedUtc > @2)",
                    request.Draft.Key,
                    request.Draft.ContentHash,
                    request.ReceivedUtc - _sameContentWindow),
                cancellationToken);
            if (existing > 0)
            {
                scope.Complete();
                return false;
            }

            await scope.Database.InsertAsync(ConsultRequestRow.From(request), cancellationToken);
            if (mail is not null)
            {
                await scope.Database.InsertAsync(EmailOutboxRow.Pending(mail, request.ReceivedUtc), cancellationToken);
            }

            scope.Complete();
            return true;
        }
        catch (SqlException exception) when (exception.Number is 2601 or 2627)
        {
            // Cùng mã gửi đã được lưu bởi một lượt chạy song song.
            return false;
        }
    }
}
