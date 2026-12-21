using RedRiver.Entertainment.Core.Consult;
using RedRiver.Entertainment.Core.Mail;

namespace RedRiver.Entertainment.Core.Tests;

public class ConsultSubmissionTests
{
    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private sealed class FakeStore(bool added = true, Exception? failure = null) : IConsultStore
    {
        public ConsultRequest? Saved { get; private set; }
        public OutboxMessage? Mail { get; private set; }
        public int Calls { get; private set; }

        public Task<bool> TryAddAsync(ConsultRequest request, OutboxMessage? mail, CancellationToken cancellationToken)
        {
            Calls++;
            if (failure is not null)
            {
                return Task.FromException<bool>(failure);
            }

            Saved = request;
            Mail = mail;
            return Task.FromResult(added);
        }
    }

    // 21/12/2026 18:00 UTC là 22/12/2026 01:00 giờ Việt Nam.
    private static readonly DateTimeOffset _now = new(2026, 12, 21, 18, 0, 0, TimeSpan.Zero);

    private static ConsultInput Input(string? trap = null, string? date = null, string? message = "Can thue hoi truong.") =>
        new("Nguyen Van A", null, "a@example.com", null, "hall", null, date, null, message, true, "vi", "/vi/contact", Guid.NewGuid().ToString(), trap);

    private static OutboxMessage? Mail(ConsultRequest request) =>
        new(Guid.NewGuid(), "consult", request.Id, ["o@example.com"], null, "s", "b", null);

    [Fact]
    public async Task Valid_request_is_saved_with_its_mail()
    {
        FakeStore store = new();
        ConsultResult result = await new ConsultSubmission(store, new FixedClock(_now)).SubmitAsync(Input(), Mail, CancellationToken.None);
        Assert.Equal(ConsultOutcome.Accepted, result.Outcome);
        Assert.Equal(ConsultStatus.New, store.Saved!.Status);
        Assert.NotNull(store.Mail);
        Assert.Equal(store.Saved.Id, store.Mail.Reference);
    }

    [Fact]
    public async Task Invalid_request_never_reaches_the_store()
    {
        FakeStore store = new();
        ConsultResult result = await new ConsultSubmission(store, new FixedClock(_now)).SubmitAsync(Input(message: "x"), Mail, CancellationToken.None);
        Assert.Equal(ConsultOutcome.Invalid, result.Outcome);
        Assert.Equal(0, store.Calls);
    }

    [Fact]
    public async Task Trapped_request_is_saved_as_spam_without_mail()
    {
        FakeStore store = new();
        ConsultResult result = await new ConsultSubmission(store, new FixedClock(_now)).SubmitAsync(Input(trap: "x"), Mail, CancellationToken.None);
        Assert.Equal(ConsultOutcome.Accepted, result.Outcome);
        Assert.Equal(ConsultStatus.Spam, store.Saved!.Status);
        Assert.Null(store.Mail);
    }

    [Fact]
    public async Task Duplicate_is_still_a_success()
    {
        ConsultResult result = await new ConsultSubmission(new FakeStore(added: false), new FixedClock(_now)).SubmitAsync(Input(), Mail, CancellationToken.None);
        Assert.Equal(ConsultOutcome.Accepted, result.Outcome);
    }

    [Fact]
    public async Task Store_failure_reports_only_the_exception_type()
    {
        FakeStore store = new(failure: new InvalidOperationException("a@example.com"));
        ConsultResult result = await new ConsultSubmission(store, new FixedClock(_now)).SubmitAsync(Input(), Mail, CancellationToken.None);
        Assert.Equal(ConsultOutcome.SaveFailed, result.Outcome);
        Assert.Equal("InvalidOperationException", result.ErrorType);
    }

    [Fact]
    public async Task Today_is_the_vietnam_date_not_the_utc_date()
    {
        FakeStore store = new();
        ConsultSubmission submission = new(store, new FixedClock(_now));
        Assert.Equal(ConsultOutcome.Invalid, (await submission.SubmitAsync(Input(date: "2026-12-21"), Mail, CancellationToken.None)).Outcome);
        Assert.Equal(ConsultOutcome.Accepted, (await submission.SubmitAsync(Input(date: "2026-12-22"), Mail, CancellationToken.None)).Outcome);
    }
}
