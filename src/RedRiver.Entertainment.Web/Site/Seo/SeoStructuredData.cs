using RedRiver.Entertainment.Core.Events;
using RedRiver.Entertainment.Core.Site.Seo;
using RedRiver.Entertainment.Ticketing.Rules;
using RedRiver.Entertainment.Ticketing.Services;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site.Seo;

/// <summary>Dựng JSON-LD cho trang sự kiện và bài viết từ dữ liệu view đã có; đặt kết quả vào <see cref="SeoExtras"/>.</summary>
public static class SeoStructuredData
{
    public static void ForEvent(HttpContext context, SeoHeadFactory seo, EventPage page, SiteContext site, EventPageView view)
    {
        if (view.Start is not { } start || seo.Absolute(page.Url(site.Culture)) is not { } url)
        {
            return;
        }

        SeoExtras extras = SeoExtras.Of(context);
        string? image = seo.Absolute(view.Banner?.Url);
        extras.OgType = "website";
        extras.Image ??= view.Banner?.Url;
        extras.JsonLd.Add(JsonLd.Event(new EventData(
            view.Title,
            url,
            site.LanguageCode,
            start,
            EventRules.Local(page.EndAt),
            view.Summary,
            image is null ? [] : [image],
            view.Venue?.Name,
            view.Venue?.Address,
            Cancelled: false,
            Offers(view.Tickets?.Booking?.Sales, url, site.LanguageCode))));
    }

    // Chỉ khi sự kiện đang nhận đặt chỗ trên website và có giá thật; liên kết ngoài hay không bán vé thì không có offers.
    private static IReadOnlyList<EventOffer> Offers(TicketCatalogView? sales, string url, string language)
    {
        if (sales is null || sales.State is not (SalesState.Open or SalesState.SoldOut or SalesState.Soon))
        {
            return [];
        }

        DateTimeOffset? validFrom = sales.OpenFromUtc is { } from
            ? new DateTimeOffset(DateTime.SpecifyKind(from, DateTimeKind.Utc)).ToOffset(TimeSpan.FromHours(7))
            : null;
        return [.. sales.Tiers.Select(tier => new EventOffer(
            language == "en" ? tier.NameEn : tier.NameVi,
            tier.Price,
            Availability(sales.State, tier),
            url,
            validFrom))];
    }

    private static string Availability(SalesState state, TierView tier) => state switch
    {
        SalesState.Soon => "https://schema.org/PreOrder",
        SalesState.SoldOut => "https://schema.org/SoldOut",
        _ => tier.Available ? "https://schema.org/InStock" : "https://schema.org/SoldOut",
    };

    public static void ForArticle(HttpContext context, SeoHeadFactory seo, ArticlePage page, SiteContext site, ArticlePageView view)
    {
        if (seo.Absolute(page.Url(site.Culture)) is not { } url)
        {
            return;
        }

        SeoExtras extras = SeoExtras.Of(context);
        extras.OgType = "article";
        extras.Image ??= view.Cover?.Url;
        DateTimeOffset published = view.Date == default
            ? new DateTimeOffset(page.CreateDate.Date, TimeSpan.FromHours(7))
            : new DateTimeOffset(view.Date.Date, TimeSpan.FromHours(7));
        extras.JsonLd.Add(JsonLd.Article(new ArticleData(
            view.Title,
            url,
            site.LanguageCode,
            published,
            new DateTimeOffset(page.UpdateDate).ToOffset(TimeSpan.FromHours(7)),
            view.Summary,
            seo.Absolute(view.Cover?.Url),
            site.Brand,
            seo.Absolute(ImageView.From(site.Settings?.Logo, 600)?.Url))));
    }
}
