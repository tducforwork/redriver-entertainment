namespace RedRiver.Entertainment.Core.Security;

// Mã quyền tài liệu của Umbraco 17 (fallbackPermissions của nhóm người dùng).
public static class DocumentPermissions
{
    public const string Read = "Umb.Document.Read";
    public const string Create = "Umb.Document.Create";
    public const string Update = "Umb.Document.Update";
    public const string Delete = "Umb.Document.Delete";
    public const string Move = "Umb.Document.Move";
    public const string Duplicate = "Umb.Document.Duplicate";
    public const string Sort = "Umb.Document.Sort";
    public const string Rollback = "Umb.Document.Rollback";
    public const string Publish = "Umb.Document.Publish";
    public const string Unpublish = "Umb.Document.Unpublish";
    public const string Notifications = "Umb.Document.Notifications";
    public const string Permissions = "Umb.Document.Permissions";
    public const string CultureAndHostnames = "Umb.Document.CultureAndHostnames";
    public const string PublicAccess = "Umb.Document.PublicAccess";
    public const string PropertyValueRead = "Umb.Document.PropertyValue.Read";
    public const string PropertyValueWrite = "Umb.Document.PropertyValue.Write";
}

public sealed record EditorialRole(
    string Alias,
    string Name,
    string Icon,
    IReadOnlyList<string> Sections,
    IReadOnlyList<string> Permissions);

// Vai trò theo kế hoạch website mục 4.6. Quản trị viên dùng nhóm admin có sẵn của Umbraco.
// Nhóm “Tiếp nhận tư vấn” thêm ở Phase 7 cùng mục “Tư vấn”.
public static class EditorialRoles
{
    /// <summary>Alias khu vực “Tư vấn” trong Backoffice; trùng alias section trong umbraco-package.json.</summary>
    public const string ConsultSection = "RedRiver.Entertainment.Section.Consult";

    private static readonly string[] _sections = ["content", "media"];

    private static readonly string[] _draft =
    [
        DocumentPermissions.Read,
        DocumentPermissions.Create,
        DocumentPermissions.Update,
        DocumentPermissions.Rollback,
        DocumentPermissions.PropertyValueRead,
        DocumentPermissions.PropertyValueWrite,
    ];

    // Tạo, sửa bản nháp, khôi phục phiên bản (chỉ đổi bản nháp). Không xuất bản, xóa, di chuyển.
    public static readonly EditorialRole Editor = new("rrEditor", "Biên tập viên", "icon-edit", _sections, _draft);

    // Thêm xuất bản, gỡ xuất bản, xóa, sắp xếp và đăng ký thông báo. Không phân quyền, không đổi tên miền.
    public static readonly EditorialRole Reviewer = new(
        "rrReviewer",
        "Người duyệt",
        "icon-check",
        _sections,
        [
            .. _draft,
            DocumentPermissions.Publish,
            DocumentPermissions.Unpublish,
            DocumentPermissions.Delete,
            DocumentPermissions.Move,
            DocumentPermissions.Duplicate,
            DocumentPermissions.Sort,
            DocumentPermissions.Notifications,
        ]);

    // Hai nhóm vé chỉ dùng cho /quan-ly-ve (Phase 8): không có khu vực hay quyền tài liệu trong Backoffice.
    public static readonly EditorialRole TicketManager =
        new("rrTicketManager", "Quản lý vé", "icon-tickets", [], []);

    public static readonly EditorialRole TicketViewer = new("rrTicketViewer", "Xem đơn vé", "icon-eye", [], []);

    // Chỉ xem và xử lý yêu cầu tư vấn: không có khu vực nội dung, media, không quyền tài liệu.
    public static readonly EditorialRole Consult =
        new("rrConsult", "Tiếp nhận tư vấn", "icon-message", [ConsultSection], []);

    public static IReadOnlyList<EditorialRole> All { get; } = [Editor, Reviewer, TicketManager, TicketViewer, Consult];
}
