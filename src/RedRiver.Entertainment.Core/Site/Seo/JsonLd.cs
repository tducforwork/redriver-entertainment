using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace RedRiver.Entertainment.Core.Site.Seo;

public sealed record BreadcrumbItem(string Name, string Url);

public sealed record EventOffer(string? Name, long Price, string Availability, string Url, DateTimeOffset? ValidFrom);

/// <summary>Dữ liệu một sự kiện cho JSON-LD. <see cref="Offers"/> rỗng khi sự kiện không bán vé hoặc chưa có giá thật.</summary>
public sealed record EventData(
    string Name,
    string Url,
    string Language,
    DateTimeOffset Start,
    DateTimeOffset? End,
    string? Description,
    IReadOnlyList<string> Images,
    string? VenueName,
    string? VenueAddress,
    bool Cancelled,
    IReadOnlyList<EventOffer> Offers);

public sealed record ArticleData(
    string Headline,
    string Url,
    string Language,
    DateTimeOffset Published,
    DateTimeOffset? Modified,
    string? Description,
    string? Image,
    string PublisherName,
    string? PublisherLogo);

/// <summary>
/// Dựng JSON-LD bằng System.Text.Json (không nối chuỗi tay). Chuỗi "&lt;", "&gt;", "&amp;", "'" luôn bị escape nên đưa vào
/// thẻ script an toàn; chữ có dấu giữ nguyên.
/// </summary>
public static class JsonLd
{
    public const string Vnd = "VND";

    private static readonly JsonSerializerOptions _options = new()
    {
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        WriteIndented = false,
    };

    public static string Serialize(Dictionary<string, object?> graph) => JsonSerializer.Serialize(graph, _options);

    public static string Organization(string name, string? legalName, string url, string? logoUrl, IEnumerable<string?> sameAs)
    {
        Dictionary<string, object?> data = Root("Organization");
        data["name"] = name;
        data["url"] = url;
        Put(data, "legalName", legalName);
        Put(data, "logo", logoUrl);
        string[] links = [.. sameAs.Where(value => !string.IsNullOrWhiteSpace(value)).Select(value => value!)];
        if (links.Length > 0)
        {
            data["sameAs"] = links;
        }

        return Serialize(data);
    }

    public static string BreadcrumbList(IReadOnlyList<BreadcrumbItem> items)
    {
        Dictionary<string, object?> data = Root("BreadcrumbList");
        data["itemListElement"] = items.Select((item, index) => new Dictionary<string, object?>
        {
            ["@type"] = "ListItem",
            ["position"] = index + 1,
            ["name"] = item.Name,
            ["item"] = item.Url,
        }).ToArray();
        return Serialize(data);
    }

    public static string Article(ArticleData article)
    {
        Dictionary<string, object?> data = Root("Article");
        data["headline"] = article.Headline;
        data["mainEntityOfPage"] = article.Url;
        data["inLanguage"] = article.Language;
        data["datePublished"] = Date(article.Published);
        data["dateModified"] = Date(article.Modified ?? article.Published);
        Put(data, "description", article.Description);
        Put(data, "image", article.Image);
        Dictionary<string, object?> publisher = new() { ["@type"] = "Organization", ["name"] = article.PublisherName };
        Put(publisher, "logo", article.PublisherLogo);
        data["author"] = new Dictionary<string, object?> { ["@type"] = "Organization", ["name"] = article.PublisherName };
        data["publisher"] = publisher;
        return Serialize(data);
    }

    public static string Event(EventData evt)
    {
        Dictionary<string, object?> data = Root("Event");
        data["name"] = evt.Name;
        data["url"] = evt.Url;
        data["inLanguage"] = evt.Language;
        data["startDate"] = Stamp(evt.Start);
        if (evt.End is { } end)
        {
            data["endDate"] = Stamp(end);
        }

        data["eventStatus"] = evt.Cancelled ? "https://schema.org/EventCancelled" : "https://schema.org/EventScheduled";
        data["eventAttendanceMode"] = "https://schema.org/OfflineEventAttendanceMode";
        Put(data, "description", evt.Description);
        if (evt.Images.Count > 0)
        {
            data["image"] = evt.Images.ToArray();
        }

        if (!string.IsNullOrWhiteSpace(evt.VenueName))
        {
            Dictionary<string, object?> place = new() { ["@type"] = "Place", ["name"] = evt.VenueName };
            Put(place, "address", evt.VenueAddress);
            data["location"] = place;
        }

        if (evt.Offers.Count > 0)
        {
            data["offers"] = evt.Offers.Select(offer =>
            {
                Dictionary<string, object?> item = new()
                {
                    ["@type"] = "Offer",
                    ["url"] = offer.Url,
                    ["price"] = offer.Price.ToString(CultureInfo.InvariantCulture),
                    ["priceCurrency"] = Vnd,
                    ["availability"] = offer.Availability,
                };
                Put(item, "name", offer.Name);
                if (offer.ValidFrom is { } from)
                {
                    item["validFrom"] = Stamp(from);
                }

                return item;
            }).ToArray();
        }

        return Serialize(data);
    }

    /// <summary>Ngày giờ ISO 8601 kèm múi giờ gốc (ví dụ <c>2027-01-16T20:00:00+07:00</c>).</summary>
    public static string Stamp(DateTimeOffset value) =>
        value.ToString("yyyy-MM-dd'T'HH:mm:sszzz", CultureInfo.InvariantCulture);

    private static string Date(DateTimeOffset value) => value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static Dictionary<string, object?> Root(string type) => new()
    {
        ["@context"] = "https://schema.org",
        ["@type"] = type,
    };

    private static void Put(Dictionary<string, object?> data, string key, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            data[key] = value;
        }
    }
}
