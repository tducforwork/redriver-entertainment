namespace RedRiver.Entertainment.Core.Consult;

/// <summary>Mã nhu cầu của form tư vấn; trùng mã ở <c>ContactLinks.NeedCode</c> trên các nút Liên hệ.</summary>
public static class ConsultNeeds
{
    public const string General = "general";

    public static IReadOnlyList<string> Codes { get; } =
        ["hall", "vip", "full-service", "artist", "ticket-support", General];

    public static bool IsValid(string? code) => code is not null && Codes.Contains(code);
}
