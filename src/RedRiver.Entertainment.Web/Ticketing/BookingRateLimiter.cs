using System.Net;
using System.Threading.RateLimiting;
using Microsoft.Extensions.Options;

namespace RedRiver.Entertainment.Web.Ticketing;

/// <summary>Cửa sổ cố định theo địa chỉ IP, bộ đếm riêng của đặt vé (không chung với form tư vấn). Địa chỉ chỉ giữ trong bộ nhớ.</summary>
public sealed class BookingRateLimiter(IOptions<TicketingOptions> options) : IDisposable
{
    private readonly PartitionedRateLimiter<string> _limiter = PartitionedRateLimiter.Create<string, string>(
        address => RateLimitPartition.GetFixedWindowLimiter(
            address,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = Math.Max(1, options.Value.PermitLimit),
                Window = TimeSpan.FromMinutes(Math.Max(1, options.Value.WindowMinutes)),
                QueueLimit = 0,
            }));

    public bool TryAcquire(IPAddress? address)
    {
        using RateLimitLease lease = _limiter.AttemptAcquire(address?.ToString() ?? string.Empty);
        return lease.IsAcquired;
    }

    public void Dispose() => _limiter.Dispose();
}
