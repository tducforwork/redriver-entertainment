using System.Text.Json;
using RedRiver.Entertainment.Core.Consult;
using Umbraco.Cms.Infrastructure.Scoping;

namespace RedRiver.Entertainment.Web.Consult;

/// <summary>Người nhận thư theo nhu cầu, sửa trong Backoffice. Chưa có dòng thì dùng cấu hình máy chủ.</summary>
public sealed class ConsultSettingsStore(IScopeProvider scopes)
{
    private sealed record Stored(string? General, Dictionary<string, string?>? Needs);

    public async Task<RecipientSettings?> GetAsync(CancellationToken cancellationToken)
    {
        using IScope scope = scopes.CreateScope();
        ConsultSettingsRow? row = await scope.Database.SingleOrDefaultByIdAsync<ConsultSettingsRow>(
            ConsultSettingsRow.SingleId, cancellationToken);
        scope.Complete();
        if (row is null)
        {
            return null;
        }

        Stored? stored = JsonSerializer.Deserialize<Stored>(row.Settings);
        return new RecipientSettings(stored?.General, stored?.Needs ?? []);
    }

    public async Task SaveAsync(RecipientSettings settings, string actor, DateTime nowUtc, CancellationToken cancellationToken)
    {
        // Chỉ lưu mã nhu cầu hợp lệ, để dữ liệu lạ từ API không vào bảng.
        Stored stored = new(
            settings.General?.Trim(),
            settings.Needs.Where(pair => ConsultNeeds.IsValid(pair.Key))
                .ToDictionary(pair => pair.Key, pair => pair.Value?.Trim()));
        string json = JsonSerializer.Serialize(stored);
        string by = actor.Length > 255 ? actor[..255] : actor;

        using IScope scope = scopes.CreateScope();
        int changed = await scope.Database.ExecuteAsync(
            $"UPDATE {ConsultSettingsRow.Name} SET settings = @1, updatedUtc = @2, updatedBy = @3 WHERE id = @0",
            [ConsultSettingsRow.SingleId, json, nowUtc, by],
            cancellationToken);
        if (changed == 0)
        {
            await scope.Database.InsertAsync(
                new ConsultSettingsRow { Settings = json, UpdatedUtc = nowUtc, UpdatedBy = by },
                cancellationToken);
        }

        scope.Complete();
    }
}
