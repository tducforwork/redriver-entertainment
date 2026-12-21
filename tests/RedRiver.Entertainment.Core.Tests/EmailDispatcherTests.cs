using RedRiver.Entertainment.Core.Mail;

namespace RedRiver.Entertainment.Core.Tests;

public class EmailDispatcherTests
{
    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private sealed class FakeOutbox(OutboxJob? job) : IEmailOutbox
    {
        public bool Sent { get; private set; }
        public EmailStatus? FailedStatus { get; private set; }
        public DateTime? Next { get; private set; }
        public string? Code { get; private set; }

        public Task<OutboxJob?> ClaimAsync(DateTime nowUtc, TimeSpan lease, CancellationToken cancellationToken) =>
            Task.FromResult(job);

        public Task MarkSentAsync(Guid id, DateTime nowUtc, CancellationToken cancellationToken)
        {
            Sent = true;
            return Task.CompletedTask;
        }

        public Task MarkFailureAsync(Guid id, EmailStatus status, DateTime? nextUtc, string errorCode, CancellationToken cancellationToken)
        {
            FailedStatus = status;
            Next = nextUtc;
            Code = errorCode;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeSender(Exception? failure = null, bool configured = true) : IMailSender
    {
        public bool IsConfigured { get; } = configured;
        public int Calls { get; private set; }

        public Task SendAsync(OutboxMessage message, CancellationToken cancellationToken)
        {
            Calls++;
            return failure is null ? Task.CompletedTask : Task.FromException(failure);
        }
    }

    private static readonly DateTimeOffset _now = new(2026, 12, 21, 10, 0, 0, TimeSpan.Zero);

    private static OutboxJob Job(int attempts) => new(
        new OutboxMessage(Guid.NewGuid(), "consult", Guid.NewGuid(), ["a@example.com"], null, "s", "b", null), attempts);

    [Fact]
    public async Task Sends_marks_sent_and_returns_true()
    {
        FakeOutbox outbox = new(Job(1));
        FakeSender sender = new();
        Assert.True(await new EmailDispatcher(outbox, sender, new FixedClock(_now)).RunOnceAsync(CancellationToken.None));
        Assert.True(outbox.Sent);
        Assert.Equal(1, sender.Calls);
    }

    [Fact]
    public async Task Returns_false_when_queue_is_empty()
    {
        FakeOutbox outbox = new(null);
        Assert.False(await new EmailDispatcher(outbox, new FakeSender(), new FixedClock(_now)).RunOnceAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Does_nothing_when_mail_is_not_configured()
    {
        FakeSender sender = new(configured: false);
        FakeOutbox outbox = new(Job(1));
        Assert.False(await new EmailDispatcher(outbox, sender, new FixedClock(_now)).RunOnceAsync(CancellationToken.None));
        Assert.Equal(0, sender.Calls);
        Assert.False(outbox.Sent);
        Assert.Null(outbox.FailedStatus);
    }

    [Fact]
    public async Task Failure_schedules_retry_and_records_only_the_error_type()
    {
        FakeOutbox outbox = new(Job(1));
        Exception failure = new InvalidOperationException("secret@example.com noi dung khach");
        Assert.True(await new EmailDispatcher(outbox, new FakeSender(failure), new FixedClock(_now)).RunOnceAsync(CancellationToken.None));
        Assert.Equal(EmailStatus.Pending, outbox.FailedStatus);
        Assert.Equal(_now.UtcDateTime.AddMinutes(1), outbox.Next);
        Assert.Equal("InvalidOperationException", outbox.Code);
        Assert.DoesNotContain("secret", outbox.Code);
    }

    [Fact]
    public async Task Fourth_failure_marks_failed()
    {
        FakeOutbox outbox = new(Job(4));
        await new EmailDispatcher(outbox, new FakeSender(new InvalidOperationException()), new FixedClock(_now)).RunOnceAsync(CancellationToken.None);
        Assert.Equal(EmailStatus.Failed, outbox.FailedStatus);
        Assert.Null(outbox.Next);
    }

    [Fact]
    public async Task Expired_leases_beyond_max_attempts_fail_without_sending()
    {
        FakeOutbox outbox = new(Job(5));
        FakeSender sender = new();
        await new EmailDispatcher(outbox, sender, new FixedClock(_now)).RunOnceAsync(CancellationToken.None);
        Assert.Equal(EmailStatus.Failed, outbox.FailedStatus);
        Assert.Equal("LeaseExpired", outbox.Code);
        Assert.Equal(0, sender.Calls);
    }

    [Fact]
    public async Task Cancellation_is_not_swallowed()
    {
        using CancellationTokenSource source = new();
        await source.CancelAsync();
        FakeSender sender = new(new OperationCanceledException(source.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => new EmailDispatcher(new FakeOutbox(Job(1)), sender, new FixedClock(_now)).RunOnceAsync(source.Token));
    }
}
