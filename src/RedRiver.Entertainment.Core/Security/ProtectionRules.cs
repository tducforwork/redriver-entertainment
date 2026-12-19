using RedRiver.Entertainment.Core.Content;

namespace RedRiver.Entertainment.Core.Security;

// Luật mà quyền theo nhóm của Umbraco không diễn đạt được (thiết kế Phase 3 mục 6).
public static class ProtectionRules
{
    private const string _administrator = "admin";

    private static readonly string[] _singletons = [ContentAliases.HomePage, ContentAliases.SiteSettings];

    public static string? Singleton(string alias, bool anotherExists) =>
        anotherExists && _singletons.Contains(alias)
            ? "Chỉ được có một Trang chủ và một Cấu hình website."
            : null;

    public static bool CanChangeSettings(IEnumerable<string> groups) => groups.Contains(_administrator);

    // Umbraco không có quyền chi tiết cho media: ai vào được mục Media đều xóa được.
    public static bool CanRemoveMedia(IEnumerable<string> groups) =>
        groups.Any(group => group == _administrator || group == EditorialRoles.Reviewer.Alias);
}
