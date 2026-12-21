namespace RedRiver.Entertainment.Web.Consult;

public sealed class RecipientsOptions
{
    public string? General { get; set; }

    public Dictionary<string, string?> Needs { get; set; } = [];
}

/// <summary>Mục cấu hình <c>Consult</c> của máy chủ. SMTP không nằm ở đây mà ở <c>Umbraco:CMS:Global:Smtp</c>.</summary>
public sealed class ConsultOptions
{
    public const string Section = "Consult";

    /// <summary>Mặc định tắt: máy chủ chỉ nhận yêu cầu khi được bật rõ ràng.</summary>
    public bool AcceptSubmissions { get; set; }

    /// <summary>Người nhận khi Backoffice chưa lưu cấu hình riêng.</summary>
    public RecipientsOptions Recipients { get; set; } = new();

    public int WorkerSeconds { get; set; } = 15;

    public int PermitLimit { get; set; } = 10;

    public int WindowMinutes { get; set; } = 10;
}
