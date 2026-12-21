namespace RedRiver.Entertainment.Ticketing.Rules;

/// <summary>Trạng thái bán hiệu lực của một sự kiện tại một thời điểm (thiết kế Phase 8 mục 4).</summary>
public enum SalesState
{
    /// <summary>Chưa cấu hình, tắt bán, hoặc không có hạng vé đang dùng: trang giữ hành vi Phase 5 (nút Liên hệ).</summary>
    NotConfigured,
    Soon,
    Open,
    SoldOut,
    Closed,
    Ended,
}

public sealed record SalesConfig(bool Enabled, DateTime? OpenFromUtc, DateTime? CloseAtUtc);

/// <summary>Tồn của một hạng: <paramref name="Held"/> là số vé trong đơn chưa hủy.</summary>
public sealed record TierStock(int TierId, bool IsActive, int Capacity, int Held)
{
    public int Remaining => Math.Max(0, Capacity - Held);
}

public static class SalesRules
{
    /// <param name="eventEnd">Null thì sự kiện coi là kết thúc lúc bắt đầu (cùng quy tắc <c>EventRules</c> ở Core).</param>
    public static SalesState Evaluate(
        SalesConfig? config,
        IReadOnlyList<TierStock> tiers,
        DateTimeOffset eventStart,
        DateTimeOffset? eventEnd,
        DateTimeOffset now)
    {
        if (now >= (eventEnd ?? eventStart))
        {
            return SalesState.Ended;
        }

        if (config is not { Enabled: true } || !tiers.Any(tier => tier.IsActive))
        {
            return SalesState.NotConfigured;
        }

        if (now >= eventStart)
        {
            return SalesState.Closed;
        }

        DateTime nowUtc = now.UtcDateTime;
        if (config.OpenFromUtc is { } open && nowUtc < open)
        {
            return SalesState.Soon;
        }

        if (config.CloseAtUtc is { } close && nowUtc >= close)
        {
            return SalesState.Closed;
        }

        return tiers.Where(tier => tier.IsActive).Sum(tier => tier.Remaining) == 0 ? SalesState.SoldOut : SalesState.Open;
    }
}
