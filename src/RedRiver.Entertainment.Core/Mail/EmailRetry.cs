namespace RedRiver.Entertainment.Core.Mail;

/// <summary>Lần gửi đầu và tối đa ba lần thử lại, cách 1, 5, 30 phút.</summary>
public static class EmailRetry
{
    private static readonly int[] _minutes = [1, 5, 30];

    public static int MaxAttempts => _minutes.Length + 1;

    public static (EmailStatus Status, DateTime? NextUtc) AfterFailure(int attempts, DateTime nowUtc) =>
        attempts >= 1 && attempts <= _minutes.Length
            ? (EmailStatus.Pending, nowUtc.AddMinutes(_minutes[attempts - 1]))
            : (EmailStatus.Failed, null);
}
