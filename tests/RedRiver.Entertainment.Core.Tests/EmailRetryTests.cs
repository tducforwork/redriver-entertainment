using RedRiver.Entertainment.Core.Mail;

namespace RedRiver.Entertainment.Core.Tests;

public class EmailRetryTests
{
    private static readonly DateTime _now = new(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 5)]
    [InlineData(3, 30)]
    public void Failures_one_to_three_retry_after_1_5_30_minutes(int attempts, int minutes)
    {
        (EmailStatus status, DateTime? next) = EmailRetry.AfterFailure(attempts, _now);
        Assert.Equal(EmailStatus.Pending, status);
        Assert.Equal(_now.AddMinutes(minutes), next);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    public void Fourth_failure_is_final(int attempts)
    {
        (EmailStatus status, DateTime? next) = EmailRetry.AfterFailure(attempts, _now);
        Assert.Equal(EmailStatus.Failed, status);
        Assert.Null(next);
    }

    [Fact]
    public void Max_attempts_is_first_send_plus_three_retries() => Assert.Equal(4, EmailRetry.MaxAttempts);
}
