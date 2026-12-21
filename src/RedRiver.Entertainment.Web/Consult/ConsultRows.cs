using NPoco;
using RedRiver.Entertainment.Core.Consult;
using RedRiver.Entertainment.Core.Mail;
using Umbraco.Cms.Infrastructure.Persistence.DatabaseAnnotations;

namespace RedRiver.Entertainment.Web.Consult;

// Ba bảng riêng của website, không đụng bảng Umbraco. Đổi cột sau khi đã chạy trên một database
// phải thêm bước migration mới, không sửa bước cũ.
[TableName(Name)]
[PrimaryKey("id", AutoIncrement = false)]
[ExplicitColumns]
public sealed class ConsultRequestRow
{
    public const string Name = "rrConsultRequest";

    public const int NoteLimit = 2000;

    [Column("id")]
    [PrimaryKeyColumn(AutoIncrement = false, Name = "PK_rrConsultRequest")]
    public Guid Id { get; set; }

    [Column("receivedUtc")]
    [Index(IndexTypes.NonClustered, Name = "IX_rrConsultRequest_received")]
    public DateTime ReceivedUtc { get; set; }

    [Column("submissionKey")]
    [Index(IndexTypes.UniqueNonClustered, Name = "UX_rrConsultRequest_key")]
    public Guid SubmissionKey { get; set; }

    [Column("contentHash")]
    [Length(64)]
    [Index(IndexTypes.NonClustered, Name = "IX_rrConsultRequest_hash", ForColumns = "contentHash,receivedUtc")]
    public string ContentHash { get; set; } = string.Empty;

    [Column("name")]
    [Length(ConsultForm.LineLimit)]
    public string PersonName { get; set; } = string.Empty;

    [Column("organisation")]
    [Length(ConsultForm.LineLimit)]
    [NullSetting(NullSetting = NullSettings.Null)]
    public string? Organisation { get; set; }

    [Column("email")]
    [Length(ConsultForm.EmailLimit)]
    [NullSetting(NullSetting = NullSettings.Null)]
    public string? Email { get; set; }

    [Column("phone")]
    [Length(ConsultForm.PhoneLimit)]
    [NullSetting(NullSetting = NullSettings.Null)]
    public string? Phone { get; set; }

    [Column("need")]
    [Length(32)]
    public string Need { get; set; } = string.Empty;

    [Column("topic")]
    [Length(ConsultForm.LineLimit)]
    [NullSetting(NullSetting = NullSettings.Null)]
    public string? Topic { get; set; }

    [Column("preferredDate")]
    [NullSetting(NullSetting = NullSettings.Null)]
    public DateTime? PreferredDate { get; set; }

    [Column("guests")]
    [NullSetting(NullSetting = NullSettings.Null)]
    public int? Guests { get; set; }

    [Column("message")]
    [Length(ConsultForm.MessageLimit)]
    public string Message { get; set; } = string.Empty;

    [Column("culture")]
    [Length(10)]
    public string Culture { get; set; } = string.Empty;

    [Column("source")]
    [Length(ConsultForm.SourceLimit)]
    [NullSetting(NullSetting = NullSettings.Null)]
    public string? Source { get; set; }

    [Column("consentUtc")]
    public DateTime ConsentUtc { get; set; }

    [Column("status")]
    [Index(IndexTypes.NonClustered, Name = "IX_rrConsultRequest_status")]
    public int Status { get; set; }

    [Column("note")]
    [Length(NoteLimit)]
    [NullSetting(NullSetting = NullSettings.Null)]
    public string? Note { get; set; }

    [Column("updatedUtc")]
    [NullSetting(NullSetting = NullSettings.Null)]
    public DateTime? UpdatedUtc { get; set; }

    [Column("updatedBy")]
    [Length(255)]
    [NullSetting(NullSetting = NullSettings.Null)]
    public string? UpdatedBy { get; set; }

    public static ConsultRequestRow From(ConsultRequest request)
    {
        ConsultDraft draft = request.Draft;
        return new ConsultRequestRow
        {
            Id = request.Id,
            ReceivedUtc = request.ReceivedUtc,
            SubmissionKey = draft.Key,
            ContentHash = draft.ContentHash,
            PersonName = draft.Name,
            Organisation = draft.Organisation,
            Email = draft.Email,
            Phone = draft.Phone,
            Need = draft.Need,
            Topic = draft.Topic,
            PreferredDate = draft.PreferredDate?.ToDateTime(TimeOnly.MinValue),
            Guests = draft.Guests,
            Message = draft.Message,
            Culture = draft.Culture,
            Source = draft.Source,
            // Không đồng ý thì không qua được kiểm tra, nên thời điểm đồng ý là lúc gửi.
            ConsentUtc = request.ReceivedUtc,
            Status = (int)request.Status,
        };
    }

    public ConsultRequest ToRequest() => new(
        Id,
        DateTime.SpecifyKind(ReceivedUtc, DateTimeKind.Utc),
        new ConsultDraft(
            SubmissionKey,
            ContentHash,
            PersonName,
            Organisation,
            Email,
            Phone,
            Need,
            Topic,
            PreferredDate is { } day ? DateOnly.FromDateTime(day) : null,
            Guests,
            Message,
            Culture,
            Source),
        (ConsultStatus)Status);
}

/// <summary>Hàng đợi thư dùng chung cho tư vấn và (Phase 8) đặt vé; không biết gì về nghiệp vụ của từng loại.</summary>
[TableName(Name)]
[PrimaryKey("id", AutoIncrement = false)]
[ExplicitColumns]
public sealed class EmailOutboxRow
{
    public const string Name = "rrEmailOutbox";

    public const int ErrorCodeLimit = 100;
    public const int SubjectLimit = 300;
    public const int RecipientsLimit = 2000;

    [Column("id")]
    [PrimaryKeyColumn(AutoIncrement = false, Name = "PK_rrEmailOutbox")]
    public Guid Id { get; set; }

    [Column("kind")]
    [Length(32)]
    [Index(IndexTypes.NonClustered, Name = "IX_rrEmailOutbox_reference", ForColumns = "kind,reference")]
    public string Kind { get; set; } = string.Empty;

    [Column("reference")]
    public Guid Reference { get; set; }

    [Column("recipients")]
    [Length(RecipientsLimit)]
    public string Recipients { get; set; } = string.Empty;

    [Column("replyTo")]
    [Length(ConsultForm.EmailLimit)]
    [NullSetting(NullSetting = NullSettings.Null)]
    public string? ReplyTo { get; set; }

    [Column("subject")]
    [Length(SubjectLimit)]
    public string Subject { get; set; } = string.Empty;

    [Column("body")]
    [SpecialDbType(SpecialDbTypes.NVARCHARMAX)]
    public string Body { get; set; } = string.Empty;

    [Column("html")]
    [SpecialDbType(SpecialDbTypes.NVARCHARMAX)]
    [NullSetting(NullSetting = NullSettings.Null)]
    public string? Html { get; set; }

    [Column("status")]
    [Index(IndexTypes.NonClustered, Name = "IX_rrEmailOutbox_due", ForColumns = "status,nextAttemptUtc")]
    public int Status { get; set; }

    [Column("createdUtc")]
    public DateTime CreatedUtc { get; set; }

    [Column("attempts")]
    public int Attempts { get; set; }

    [Column("nextAttemptUtc")]
    [NullSetting(NullSetting = NullSettings.Null)]
    public DateTime? NextAttemptUtc { get; set; }

    [Column("lockedUntilUtc")]
    [NullSetting(NullSetting = NullSettings.Null)]
    public DateTime? LockedUntilUtc { get; set; }

    [Column("errorCode")]
    [Length(ErrorCodeLimit)]
    [NullSetting(NullSetting = NullSettings.Null)]
    public string? ErrorCode { get; set; }

    [Column("sentUtc")]
    [NullSetting(NullSetting = NullSettings.Null)]
    public DateTime? SentUtc { get; set; }

    public static EmailOutboxRow Pending(OutboxMessage message, DateTime nowUtc) => new()
    {
        Id = message.Id,
        Kind = message.Kind,
        Reference = message.Reference,
        Recipients = string.Join(';', message.To),
        ReplyTo = message.ReplyTo,
        Subject = message.Subject.Length > SubjectLimit ? message.Subject[..SubjectLimit] : message.Subject,
        Body = message.Body,
        Html = message.Html,
        Status = (int)EmailStatus.Pending,
        CreatedUtc = nowUtc,
        NextAttemptUtc = nowUtc,
    };

    public OutboxMessage ToMessage() => new(
        Id,
        Kind,
        Reference,
        Recipients.Split(';', StringSplitOptions.RemoveEmptyEntries),
        ReplyTo,
        Subject,
        Body,
        Html);
}

// Một dòng duy nhất (id = 1): người nhận theo nhu cầu, sửa trong Backoffice. Nội dung là JSON để thêm trường
// không cần migration.
[TableName(Name)]
[PrimaryKey("id", AutoIncrement = false)]
[ExplicitColumns]
public sealed class ConsultSettingsRow
{
    public const string Name = "rrConsultSettings";
    public const int SingleId = 1;

    [Column("id")]
    [PrimaryKeyColumn(AutoIncrement = false, Name = "PK_rrConsultSettings")]
    public int Id { get; set; } = SingleId;

    [Column("settings")]
    [SpecialDbType(SpecialDbTypes.NVARCHARMAX)]
    public string Settings { get; set; } = "{}";

    [Column("updatedUtc")]
    public DateTime UpdatedUtc { get; set; }

    [Column("updatedBy")]
    [Length(255)]
    public string UpdatedBy { get; set; } = string.Empty;
}
