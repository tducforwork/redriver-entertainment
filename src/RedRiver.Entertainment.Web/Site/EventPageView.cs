using RedRiver.Entertainment.Core.Events;
using RedRiver.Entertainment.Core.Site;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Strings;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site;

/// <summary>Địa điểm: trang không gian thì có liên kết; mục Địa điểm thì có địa chỉ và bản đồ.</summary>
public sealed record VenueView(string Name, string? Url, string? Address, string? MapUrl);

public sealed record ArtistView(string Name, string? Role, string? Bio, ImageView? Photo);

public sealed record FaqView(string Question, IHtmlEncodedString? Answer);

/// <summary>Khối vé. Chỉ dựng khi có gì để hiện.</summary>
public sealed record TicketPanelView(EventState State, string? ContactUrl, string? EventListUrl);

/// <summary>Toàn bộ dữ liệu trang Chi tiết sự kiện, đã lọc theo trạng thái xuất bản và thời điểm hiện tại.</summary>
public sealed record EventPageView(
    string Title,
    ImageView? Banner,
    EventState? State,
    DateTimeOffset? Start,
    DateTimeOffset? Doors,
    VenueView? Venue,
    string? AgeLimit,
    string? Summary,
    IHtmlEncodedString? Programme,
    IReadOnlyList<ArtistView> Artists,
    IHtmlEncodedString? Rules,
    IReadOnlyList<FaqView> Faq,
    IReadOnlyList<GalleryItemView> Album,
    string? AlbumUrl,
    TicketPanelView? Tickets,
    IReadOnlyList<EventCardView> Others);

/// <summary>Dựng <see cref="EventPageView"/> (thiết kế Phase 4 mục 6).</summary>
public static class EventPageViewFactory
{
    public static EventPageView Create(EventPage page, SiteContext site, DateTimeOffset now)
    {
        string culture = site.Culture;
        DateTimeOffset? start = EventRules.Local(page.StartAt);
        EventState? state = Evaluate(page, start, now);
        AlbumPage? album = state?.IsPast == true ? Published<AlbumPage>(page.Album, culture) : null;
        List<GalleryItemView> items = album is null ? [] : AlbumItems(album.Gallery);

        return new EventPageView(
            FirstText(page.HeroTitle) ?? page.Name(culture),
            ImageView.From(page.BannerImage ?? page.PosterImage, 1600),
            state,
            start,
            EventRules.Local(page.DoorsAt),
            ToVenue(page.Venue, culture),
            FirstText(page.AgeLimit),
            FirstText(page.Summary),
            NonEmpty(page.Program),
            [.. (page.Artists ?? []).Select(item => Published<Artist>(item, culture)).OfType<Artist>().Select(artist =>
                new ArtistView(
                    artist.Name(culture),
                    FirstText(artist.Role),
                    FirstText(artist.Bio),
                    ImageView.From(artist.Photo, 600, artist.Name(culture))))],
            NonEmpty(page.Rules),
            [.. (page.Faq ?? Enumerable.Empty<BlockListItem>()).Select(block => block.Content).OfType<BlockFaq>()
                .Where(faq => !string.IsNullOrWhiteSpace(faq.Question))
                .Select(faq => new FaqView(faq.Question!, NonEmpty(faq.Answer)))],
            items,
            items.Count > 0 && SiteContextFactory.IsRoutable(album!, culture) ? album!.Url(culture) : null,
            ToTickets(page, state, site),
            Others(page, culture, now));
    }

    /// <summary>Thẻ sự kiện; null khi trang chưa truy cập được hoặc chưa có giờ bắt đầu.</summary>
    public static EventCardView? ToCard(EventPage page, string culture, DateTimeOffset now)
    {
        DateTimeOffset? start = EventRules.Local(page.StartAt);
        EventState? state = Evaluate(page, start, now);
        if (start is null || state is null || !SiteContextFactory.IsRoutable(page, culture))
        {
            return null;
        }

        return new EventCardView(
            page.Name(culture),
            page.Url(culture),
            start.Value,
            ToVenue(page.Venue, culture)?.Name ?? string.Empty,
            state.Badge,
            ImageView.From(page.PosterImage, 768));
    }

    private static EventState? Evaluate(EventPage page, DateTimeOffset? start, DateTimeOffset now) =>
        start is null
            ? null
            : EventRules.Evaluate(
                new EventInput(
                    start.Value,
                    EventRules.Local(page.EndAt),
                    page.TicketMode,
                    page.NoTicketDisplay,
                    page.ExternalTicketUrl,
                    page.ShowCountdown),
                now);

    private static TicketPanelView? ToTickets(EventPage page, EventState? state, SiteContext site)
    {
        if (state is null || state.Block == TicketBlock.Hidden)
        {
            return null;
        }

        string? slug = page.Url(site.Culture).TrimEnd('/').Split('/').LastOrDefault();
        string? contact = site.Contact is null
            ? null
            : ContactLinks.Build(site.Contact.Url, "ticket-support", slug);
        EventListPage? list = page.AncestorOrSelf<EventListPage>();
        string? listUrl = list is not null && SiteContextFactory.IsRoutable(list, site.Culture)
            ? list.Url(site.Culture)
            : null;

        // Khối liên hệ mà chưa có trang Liên hệ thì không còn gì để hiện.
        return state.Block == TicketBlock.Contact && contact is null
            ? null
            : new TicketPanelView(state, contact, listUrl);
    }

    private static IReadOnlyList<EventCardView> Others(EventPage page, string culture, DateTimeOffset now)
    {
        IEnumerable<EventPage> siblings = page.AncestorOrSelf<EventListPage>()?.Children().OfType<EventPage>() ?? [];
        return [.. EventRules.Upcoming(
                siblings.Where(other => other.Id != page.Id && SiteContextFactory.IsRoutable(other, culture)),
                other => EventRules.Local(other.StartAt),
                other => EventRules.Local(other.EndAt),
                now)
            .Select(other => ToCard(other, culture, now))
            .OfType<EventCardView>()];
    }

    private static VenueView? ToVenue(IPublishedContent? venue, string culture)
    {
        if (venue is null || !venue.IsPublished(culture))
        {
            return null;
        }

        Location? location = venue as Location;
        return new VenueView(
            venue.Name(culture),
            SiteContextFactory.IsRoutable(venue, culture) ? venue.Url(culture) : null,
            FirstText(location?.Address),
            WebLinks.Http(location?.MapUrl));
    }

    private static List<GalleryItemView> AlbumItems(BlockListModel? gallery) =>
        [.. (gallery ?? Enumerable.Empty<BlockListItem>()).Select(block => block.Content).Select(ToGalleryItem)
            .OfType<GalleryItemView>()];

    private static GalleryItemView? ToGalleryItem(IPublishedElement block)
    {
        if (block is BlockGalleryItem photo)
        {
            string caption = photo.Caption ?? string.Empty;
            return ImageView.From(photo.Image, 1600, caption) is { } image
                ? new GalleryItemView(image, caption, null)
                : null;
        }

        return block is BlockVideo video && WebLinks.YouTubeId(video.YoutubeUrl) is not null
            ? new GalleryItemView(ImageView.From(video.Poster, 768), video.Title ?? string.Empty, video.YoutubeUrl)
            : null;
    }

    private static T? Published<T>(IPublishedContent? content, string culture)
        where T : class, IPublishedContent =>
        content is T typed && typed.IsPublished(culture) ? typed : null;

    private static string? FirstText(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static IHtmlEncodedString? NonEmpty(IHtmlEncodedString? value) =>
        string.IsNullOrWhiteSpace(value?.ToHtmlString()) ? null : value;
}
