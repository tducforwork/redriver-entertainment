namespace RedRiver.Entertainment.Core.Consult;

/// <summary>Dữ liệu thô của form tư vấn, chưa tin cậy.</summary>
public sealed record ConsultInput(
    string? Name,
    string? Organisation,
    string? Email,
    string? Phone,
    string? Need,
    string? Topic,
    string? PreferredDate,
    string? Guests,
    string? Message,
    bool Consent,
    string? Culture,
    string? Source,
    string? Key,
    string? Trap);

/// <summary>Yêu cầu đã chuẩn hóa và hợp lệ.</summary>
public sealed record ConsultDraft(
    Guid Key,
    string ContentHash,
    string Name,
    string? Organisation,
    string? Email,
    string? Phone,
    string Need,
    string? Topic,
    DateOnly? PreferredDate,
    int? Guests,
    string Message,
    string Culture,
    string? Source);

/// <summary>Kết quả kiểm tra: lỗi theo tên trường (required, long, short, format, range); Draft chỉ có khi không lỗi.</summary>
public sealed record ConsultCheck(IReadOnlyDictionary<string, string> Errors, ConsultDraft? Draft, bool IsTrapped);

public enum ConsultStatus
{
    New,
    InProgress,
    Done,
    Spam,
}

public sealed record ConsultRequest(Guid Id, DateTime ReceivedUtc, ConsultDraft Draft, ConsultStatus Status);
