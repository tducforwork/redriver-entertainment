namespace RedRiver.Entertainment.Core.Mail;

/// <summary>Một thư chờ gửi. <see cref="Kind"/> và <see cref="Reference"/> cho biết thư thuộc nghiệp vụ nào (tư vấn, đơn vé…).</summary>
public sealed record OutboxMessage(
    Guid Id,
    string Kind,
    Guid Reference,
    IReadOnlyList<string> To,
    string? ReplyTo,
    string Subject,
    string Body,
    string? Html);

/// <summary>Một thư đã nhận để gửi; <see cref="Attempts"/> gồm cả lượt vừa nhận.</summary>
public sealed record OutboxJob(OutboxMessage Message, int Attempts);
