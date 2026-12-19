using RedRiver.Entertainment.Core.Content;
using RedRiver.Entertainment.Core.Security;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Core.Security;
using Umbraco.Cms.Core.Services;

namespace RedRiver.Entertainment.Web.Content;

// Giữ một Trang chủ, một Cấu hình website (chỉ quản trị viên sửa) và không cho biên tập viên bỏ media.
// Không có người dùng Backoffice (migration, tác vụ nền) thì không chặn theo vai trò.
public sealed class ProtectionGuard(
    IBackOfficeSecurityAccessor security,
    IContentService contentService,
    IContentTypeService contentTypeService)
    : INotificationHandler<ContentSavingNotification>,
        INotificationHandler<ContentCopyingNotification>,
        INotificationHandler<ContentPublishingNotification>,
        INotificationHandler<ContentUnpublishingNotification>,
        INotificationHandler<ContentMovingNotification>,
        INotificationHandler<ContentMovingToRecycleBinNotification>,
        INotificationHandler<MediaMovingNotification>,
        INotificationHandler<MediaMovingToRecycleBinNotification>,
        INotificationHandler<MediaDeletingNotification>
{
    public void Handle(ContentSavingNotification notification)
    {
        foreach (IContent content in notification.SavedEntities)
        {
            Cancel(notification, SettingsLock(content) ?? (content.HasIdentity ? null : Duplicate(content)));
        }
    }

    public void Handle(ContentCopyingNotification notification) =>
        Cancel(notification, SettingsLock(notification.Original) ?? Duplicate(notification.Original));

    public void Handle(ContentPublishingNotification notification) =>
        Lock(notification, notification.PublishedEntities);

    public void Handle(ContentUnpublishingNotification notification) =>
        Lock(notification, notification.UnpublishedEntities);

    public void Handle(ContentMovingNotification notification) =>
        Lock(notification, notification.MoveInfoCollection.Select(move => move.Entity));

    public void Handle(ContentMovingToRecycleBinNotification notification) =>
        Lock(notification, notification.MoveInfoCollection.Select(move => move.Entity));

    public void Handle(MediaMovingNotification notification) => Media(notification);

    public void Handle(MediaMovingToRecycleBinNotification notification) => Media(notification);

    public void Handle(MediaDeletingNotification notification) => Media(notification);

    private void Lock<T>(CancelableObjectNotification<T> notification, IEnumerable<IContent> entities)
        where T : class
    {
        foreach (IContent content in entities)
        {
            Cancel(notification, SettingsLock(content));
        }
    }

    private void Media<T>(CancelableObjectNotification<T> notification)
        where T : class
    {
        if (Groups() is { } groups && !ProtectionRules.CanRemoveMedia(groups))
        {
            Cancel(notification, "Chỉ Người duyệt hoặc Quản trị viên được xóa, di chuyển media.");
        }
    }

    private string? SettingsLock(IContent content) =>
        content.ContentType.Alias == ContentAliases.SiteSettings
        && Groups() is { } groups
        && !ProtectionRules.CanChangeSettings(groups)
            ? "Chỉ Quản trị viên được sửa Cấu hình website."
            : null;

    private string? Duplicate(IContent content)
    {
        string alias = content.ContentType.Alias;
        IContentType? type = contentTypeService.Get(alias);
        bool anotherExists = type is not null
            && contentService
                .GetPagedOfType(type.Id, 0, 100, out _, null!)
                .Any(other => !other.Trashed && other.Key != content.Key);
        return ProtectionRules.Singleton(alias, anotherExists);
    }

    private string[]? Groups() =>
        security.BackOfficeSecurity?.CurrentUser?.Groups.Select(group => group.Alias).ToArray();

    private static void Cancel<T>(CancelableObjectNotification<T> notification, string? message)
        where T : class
    {
        if (message is not null)
        {
            notification.CancelOperation(new EventMessage("Không thực hiện được", message, EventMessageType.Error));
        }
    }
}

public sealed class ProtectionGuardComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder) =>
        builder
            .AddNotificationHandler<ContentSavingNotification, ProtectionGuard>()
            .AddNotificationHandler<ContentCopyingNotification, ProtectionGuard>()
            .AddNotificationHandler<ContentPublishingNotification, ProtectionGuard>()
            .AddNotificationHandler<ContentUnpublishingNotification, ProtectionGuard>()
            .AddNotificationHandler<ContentMovingNotification, ProtectionGuard>()
            .AddNotificationHandler<ContentMovingToRecycleBinNotification, ProtectionGuard>()
            .AddNotificationHandler<MediaMovingNotification, ProtectionGuard>()
            .AddNotificationHandler<MediaMovingToRecycleBinNotification, ProtectionGuard>()
            .AddNotificationHandler<MediaDeletingNotification, ProtectionGuard>();
}
