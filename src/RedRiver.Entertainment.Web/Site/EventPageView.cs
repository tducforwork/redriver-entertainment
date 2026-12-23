using RedRiver.Entertainment.Core.Events;
using RedRiver.Entertainment.Core.Site;
using RedRiver.Entertainment.Ticketing.Rules;
using RedRiver.Entertainment.Ticketing.Services;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Strings;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site;

/// <summary>Địa điểm: trang không gian thì có liên kết; mục Địa điểm thì có địa chỉ và bản đồ.</summary>
public sealed record VenueView(string Name, string? Url, string? Address, string? MapUrl);

public sealed record ArtistView(string Name, string? Role, string? Bio, ImageView? Photo);

public sealed record FaqView(string Question, IHtmlEncodedString? Answer);

/// <summary>Dữ liệu form đặt vé của một sự kiện: bảng hạng vé, địa chỉ gửi và mã kết quả của lượt gửi không script.</summary>
public sealed record BookingPanelView(
    TicketCatalogView Sales,
    string PostUrl,
    string LanguageCode,
    string? ResultCode);

/// <summary>
/// Khối vé. Chỉ dựng khi có gì để hiện. <see cref="Booking"/> khác null khi khối là Đặt vé; <see cref="Enquiry"/> là form
/// liên hệ thay chỗ bảng giá khi website không bán vé cho sự kiện này.
/// </summary>
public sealed record TicketPanelView(
    EventState State,
    string? ContactUrl,
    string? EventListUrl,
    BookingPanelView? Booking = null,
    ContactFormView? Enquiry = null);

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
    /// <summary>Mã neo của khối bên phải (đặt vé hoặc form liên hệ).</summary>
    public const string PanelId = "dat-ve";

    /// <param name="sales">Cấu hình bán vé (null khi tắt nhận đơn hoặc sự kiện chưa cấu hình): khi đó giữ hành vi Phase 5.</param>
    /// <param name="resultCode">Mã kết quả của lượt gửi không script, từ chuỗi truy vấn.</param>
    /// <param name="enquiry">Dựng form liên hệ; null khi website không nhận yêu cầu tư vấn, khi đó chỉ có nút sang trang Liên hệ.</param>
    public static EventPageView Create(
        EventPage page,
        SiteContext site,
        DateTimeOffset now,
        TicketCatalogView? sales = null,
        string? resultCode = null,
        IReadOnlyDictionary<int, BookingPhase>? cardPhases = null,
        Func<ContactFormView>? enquiry = null)
    {
        string culture = site.Culture;
        DateTimeOffset? start = EventRules.Local(page.StartAt);
        EventState? state = Evaluate(page, start, now);
        BookingPhase? phase = Phase(sales);
        if (state is not null)
        {
            state = EventRules.WithBooking(state, page.TicketMode, phase);
        }

        AlbumPage? album = state?.IsPast == true ? Published<AlbumPage>(page.Album, culture) : null;
        IReadOnlyList<GalleryItemView> items = album is null ? [] : ContentViews.Gallery(album.Gallery);

        return new EventPageView(
            ContentViews.FirstText(page.HeroTitle) ?? page.Name(culture),
            ImageView.From(page.BannerImage ?? page.PosterImage, 1600),
            state,
            start,
            EventRules.Local(page.DoorsAt),
            ToVenue(page.Venue, culture),
            ContentViews.FirstText(page.AgeLimit),
            ContentViews.FirstText(page.Summary),
            ContentViews.NonEmpty(page.Program),
            [.. (page.Artists ?? []).Select(item => Published<Artist>(item, culture)).OfType<Artist>().Select(artist =>
                new ArtistView(
                    artist.Name(culture),
                    ContentViews.FirstText(artist.Role),
                    ContentViews.FirstText(artist.Bio),
                    ImageView.From(artist.Photo, 600, artist.Name(culture))))],
            ContentViews.NonEmpty(page.Rules),
            ContentViews.Faq(page.Faq),
            items,
            items.Count > 0 && SiteContextFactory.IsRoutable(album!, culture) ? album!.Url(culture) : null,
            ToTickets(page, state, site, state?.Block == TicketBlock.Booking ? sales : null, resultCode, enquiry),
            Others(page, culture, now, cardPhases));
    }

    /// <summary>Thẻ sự kiện; null khi trang chưa truy cập được hoặc chưa có giờ bắt đầu.</summary>
    public static EventCardView? ToCard(
        EventPage page, string culture, DateTimeOffset now, IReadOnlyDictionary<int, BookingPhase>? phases = null)
    {
        DateTimeOffset? start = EventRules.Local(page.StartAt);
        EventState? state = Evaluate(page, start, now);
        if (state is not null && phases is not null && phases.TryGetValue(page.Id, out BookingPhase phase))
        {
            state = EventRules.WithBooking(state, page.TicketMode, phase);
        }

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
            ImageView.From(page.PosterImage, 768),
            culture);
    }

    public static EventState? Evaluate(EventPage page, DateTimeOffset? start, DateTimeOffset now) =>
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

    private static BookingPhase? Phase(TicketCatalogView? sales) => PhaseOf(sales?.State);

    /// <summary>Trạng thái bán của Ticketing sang giai đoạn đặt chỗ; null khi chưa cấu hình, tắt bán hoặc đã kết thúc.</summary>
    public static BookingPhase? PhaseOf(SalesState? state) => state switch
    {
        SalesState.Soon => BookingPhase.Soon,
        SalesState.Open => BookingPhase.Open,
        SalesState.SoldOut => BookingPhase.SoldOut,
        SalesState.Closed => BookingPhase.Closed,
        _ => null,
    };

    private static TicketPanelView? ToTickets(
        EventPage page,
        EventState? state,
        SiteContext site,
        TicketCatalogView? sales,
        string? resultCode,
        Func<ContactFormView>? enquiry)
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

        if (state.Block == TicketBlock.Booking && sales is not null)
        {
            string language = site.LanguageCode;
            return new TicketPanelView(
                state,
                contact,
                listUrl,
                new BookingPanelView(sales, $"/{language}/events/{slug}/booking", language, resultCode));
        }

        if (enquiry is not null && state.Block is TicketBlock.Contact or TicketBlock.FreeEntry)
        {
            return new TicketPanelView(state, contact, listUrl, Enquiry: enquiry());
        }

        // Khối liên hệ mà chưa có trang Liên hệ thì không còn gì để hiện.
        return state.Block == TicketBlock.Contact && contact is null
            ? null
            : new TicketPanelView(state, contact, listUrl);
    }

    /// <summary>Các sự kiện anh em cùng danh sách (nguồn của mục "sự kiện khác" và của tra cứu trạng thái bán).</summary>
    public static IEnumerable<EventPage> Siblings(EventPage page) =>
        page.AncestorOrSelf<EventListPage>()?.Children().OfType<EventPage>() ?? [];

    private static IReadOnlyList<EventCardView> Others(
        EventPage page, string culture, DateTimeOffset now, IReadOnlyDictionary<int, BookingPhase>? phases)
    {
        return [.. EventRules.Upcoming(
                Siblings(page).Where(other => other.Id != page.Id && SiteContextFactory.IsRoutable(other, culture)),
                other => EventRules.Local(other.StartAt),
                other => EventRules.Local(other.EndAt),
                now)
            .Select(other => ToCard(other, culture, now, phases))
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
            ContentViews.FirstText(location?.Address),
            WebLinks.Http(location?.MapUrl));
    }

    private static T? Published<T>(IPublishedContent? content, string culture)
        where T : class, IPublishedContent =>
        content is T typed && typed.IsPublished(culture) ? typed : null;

}
