namespace RedRiver.Entertainment.Core.Security;

public enum TicketAccessLevel
{
    None,
    View,
    Manage,
}

/// <summary>Quyền vào khu quản lý vé theo nhóm người dùng Backoffice (kế hoạch website mục 4.6).</summary>
public static class TicketAccess
{
    /// <summary>Alias nhóm quản trị có sẵn của Umbraco.</summary>
    public const string AdministratorAlias = "admin";

    /// <summary>So khớp đúng alias (phân biệt hoa thường): alias nhóm do hệ thống tạo, không nhập tay.</summary>
    public static TicketAccessLevel For(IEnumerable<string> groupAliases)
    {
        TicketAccessLevel level = TicketAccessLevel.None;
        foreach (string alias in groupAliases)
        {
            if (alias == AdministratorAlias || alias == EditorialRoles.TicketManager.Alias)
            {
                return TicketAccessLevel.Manage;
            }

            if (alias == EditorialRoles.TicketViewer.Alias)
            {
                level = TicketAccessLevel.View;
            }
        }

        return level;
    }
}
