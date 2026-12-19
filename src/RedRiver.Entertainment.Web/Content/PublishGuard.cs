using RedRiver.Entertainment.Core.Content;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Core.Services;

namespace RedRiver.Entertainment.Web.Content;

// Chặn xuất bản khi vi phạm PublishRules. Lưu bản nháp vẫn được.
public sealed class PublishGuard(IContentService contentService) :
    INotificationHandler<ContentPublishingNotification>
{
    public void Handle(ContentPublishingNotification notification)
    {
        foreach (IContent content in notification.PublishedEntities)
        {
            if (Check(content) is { } reason)
            {
                notification.CancelOperation(
                    new EventMessage($"Chưa xuất bản “{content.Name}”", reason, EventMessageType.Error));
                return;
            }
        }
    }

    private string? Check(IContent content) => content.ContentType.Alias switch
    {
        ContentAliases.EventPage => CheckEvent(content),
        ContentAliases.HomePage or ContentAliases.AboutPage => CheckPartners(content),
        _ => null,
    };

    private static string? CheckEvent(IContent content) =>
        PublishRules.EventTimes(
            content.GetValue<DateTime?>(ContentAliases.EventStartAt),
            content.GetValue<DateTime?>(ContentAliases.EventEndAt),
            content.GetValue<DateTime?>(ContentAliases.EventDoorsAt))
        ?? PublishRules.ExternalTicket(
            PickerValues.DropdownSingle(content.GetValue<string>(ContentAliases.EventTicketMode)),
            content.GetValue<string>(ContentAliases.EventExternalTicketUrl));

    private string? CheckPartners(IContent content) =>
        PublishRules.PartnersNotAllowed(PickerValues
            .Documents(content.GetValue<string>(ContentAliases.Partners))
            .Select(contentService.GetById)
            .OfType<IContent>()
            .Select(partner => (
                partner.Name ?? partner.Key.ToString(),
                partner.GetValue<bool>(ContentAliases.PartnerPublishAllowed))));
}

public sealed class PublishGuardComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder) =>
        builder.AddNotificationHandler<ContentPublishingNotification, PublishGuard>();
}
