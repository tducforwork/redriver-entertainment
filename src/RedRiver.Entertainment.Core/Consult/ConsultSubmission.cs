using RedRiver.Entertainment.Core.Mail;

namespace RedRiver.Entertainment.Core.Consult;

public enum ConsultOutcome
{
    Accepted,
    Invalid,
    SaveFailed,
}

/// <summary><see cref="ErrorType"/> chỉ là tên loại ngoại lệ để ghi log; không bao giờ mang nội dung.</summary>
public sealed record ConsultResult(
    ConsultOutcome Outcome,
    IReadOnlyDictionary<string, string> Errors,
    Guid? Id,
    string? ErrorType);

/// <summary>Nhận một yêu cầu tư vấn: kiểm tra rồi ghi. Chỉ báo nhận được khi đã ghi xong.</summary>
public sealed class ConsultSubmission(IConsultStore store, TimeProvider clock)
{
    private static readonly TimeSpan _bangkok = TimeSpan.FromHours(7);

    /// <param name="mailFor">Soạn thư báo cho yêu cầu đã hợp lệ; trả null khi không có người nhận.</param>
    public async Task<ConsultResult> SubmitAsync(
        ConsultInput input, Func<ConsultRequest, OutboxMessage?> mailFor, CancellationToken cancellationToken)
    {
        DateTime nowUtc = clock.GetUtcNow().UtcDateTime;
        DateOnly today = DateOnly.FromDateTime(nowUtc + _bangkok);
        ConsultCheck check = ConsultForm.Check(input, today);
        if (check.Draft is null)
        {
            return new ConsultResult(ConsultOutcome.Invalid, check.Errors, null, null);
        }

        // Trường bẫy bị điền: vẫn lưu dạng Spam, không gửi thư, để không mất yêu cầu thật do trình duyệt tự điền.
        ConsultRequest request = new(
            Guid.NewGuid(), nowUtc, check.Draft, check.IsTrapped ? ConsultStatus.Spam : ConsultStatus.New);
        try
        {
            await store.TryAddAsync(request, check.IsTrapped ? null : mailFor(request), cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return new ConsultResult(ConsultOutcome.SaveFailed, check.Errors, request.Id, exception.GetType().Name);
        }

        // Trùng mã gửi hoặc nội dung cũng là thành công: yêu cầu đã có.
        return new ConsultResult(ConsultOutcome.Accepted, check.Errors, request.Id, null);
    }
}
