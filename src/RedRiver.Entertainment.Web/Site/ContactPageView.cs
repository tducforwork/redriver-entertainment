using System.Globalization;
using System.Text.Json;
using RedRiver.Entertainment.Core.Consult;
using RedRiver.Entertainment.Core.Site;
using RedRiver.Entertainment.Web.Consult;
using RedRiver.Entertainment.Web.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

namespace RedRiver.Entertainment.Web.Site;

/// <summary>Giá trị lấy từ yêu cầu HTTP; mọi trường đều chưa tin cậy.</summary>
public sealed record ContactQuery(string? Need, string? Topic, string? Referrer, string Host);

/// <summary>Lượt gửi vừa xong (đường không script): đã nhận, hoặc kết quả lỗi kèm dữ liệu khách đã nhập.</summary>
public sealed record ContactAttempt(bool Sent, IntakeResult? Result, ConsultInput? Posted);

public sealed record ContactPlace(string Name, string? Address, string? MapLink);

public sealed record ContactOption(string Code, string Label, bool Selected);

public sealed record ContactSummaryLine(string FieldId, string Message);

public sealed class ContactPageView
{
    private static readonly string[] _fields =
        ["name", "organisation", "email", "phone", "need", "topic", "preferredDate", "guests", "message", "consent"];

    private static readonly string[] _codes = ["required", "long", "short", "format", "range"];

    public ContactPageView(
        ContactPage page,
        SiteContext site,
        Func<string, string?> dictionary,
        ContactQuery query,
        IEnumerable<IPublishedContent> topicPages,
        bool open,
        ContactAttempt attempt,
        DateOnly today)
    {
        string Label(string key) => dictionary(key) ?? string.Empty;
        string culture = site.Culture;
        Site = site;
        Title = ContentViews.FirstText((page as ICompHero)?.HeroTitle) ?? page.Name(culture);
        Intro = ContentViews.FirstText(page.Invitation);
        Hotline = ContentViews.FirstText(site.Settings?.Hotline);
        HotlineUrl = WebLinks.Phone(Hotline);
        Email = ContentViews.FirstText(site.Settings?.Email);
        Address = ContentViews.FirstText(site.Settings?.Address);
        Places =
        [
            .. (page.Locations ?? [])
                .OfType<Location>()
                .Where(place => SiteContextFactory.IsRoutable(place, culture) || place.IsPublished(culture))
                .Select(place => new ContactPlace(
                    place.Name(culture), ContentViews.FirstText(place.Address), WebLinks.Http(place.MapUrl))),
        ];
        MapEmbed = Places.Select(place => Embeddable(place.MapLink)).FirstOrDefault(url => url is not null);
        MapLabel = Label("Button.ShowMap");

        if (open)
        {
            ConsultInput input = attempt.Posted ?? new ConsultInput(
                null,
                null,
                null,
                null,
                ConsultNeeds.IsValid(query.Need) ? query.Need : null,
                TopicName(query.Topic, topicPages, culture),
                null,
                null,
                null,
                false,
                culture,
                WebLinks.LocalPath(query.Referrer, query.Host),
                null,
                null);
            Form = new ContactFormView(culture, input, PrivacyUrl(site), attempt, Label, today);
        }

        // Công tắc tắt thì không có form: luôn nói rõ lý do và để lại hotline, email ở khối thông tin.
        ClosedNotice = Form is null ? Label("Contact.Status.closed") : null;
    }

    public SiteContext Site { get; }

    public string Title { get; }

    public string? Intro { get; }

    public string? Hotline { get; }

    public string? HotlineUrl { get; }

    public string? Email { get; }

    public string? Address { get; }

    public bool HasInfo => Hotline is not null || Email is not null || Address is not null;

    public IReadOnlyList<ContactPlace> Places { get; }

    /// <summary>Địa chỉ nhúng bản đồ của địa điểm đầu tiên có bản đồ nhúng được; null thì chỉ có liên kết mở bản đồ.</summary>
    public string? MapEmbed { get; }

    public string MapLabel { get; }

    /// <summary>Null khi website không nhận yêu cầu: không dựng form.</summary>
    public ContactFormView? Form { get; }

    public string? ClosedNotice { get; }

    // Chỉ nhận địa chỉ nhúng của Google Maps; địa chỉ khác không được đặt vào iframe.
    private static string? Embeddable(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out Uri? uri)
        && uri.Scheme == Uri.UriSchemeHttps
        && uri.Host is "www.google.com" or "maps.google.com"
        && uri.AbsolutePath.StartsWith("/maps/embed", StringComparison.Ordinal)
            ? uri.AbsoluteUri
            : null;

    // Mã chủ đề là đoạn cuối đường dẫn của một trang sự kiện hoặc không gian công khai; không có trang thì bỏ qua.
    private static string? TopicName(string? topic, IEnumerable<IPublishedContent> pages, string culture)
    {
        if (!ContactLinks.IsTopicCode(topic))
        {
            return null;
        }

        return pages
            .Where(page => SiteContextFactory.IsRoutable(page, culture))
            .Where(page => string.Equals(
                page.Url(culture).TrimEnd('/').Split('/').LastOrDefault(), topic, StringComparison.Ordinal))
            .Select(page => page.Name(culture))
            .FirstOrDefault();
    }

    private static string? PrivacyUrl(SiteContext site) =>
        (site.Policies.FirstOrDefault(link =>
            link.Url.Contains("privacy", StringComparison.OrdinalIgnoreCase)
            || link.Url.Contains("bao-mat", StringComparison.OrdinalIgnoreCase)) ?? site.Policies.FirstOrDefault())?.Url;

    /// <summary>Trang sự kiện và không gian, nơi mã chủ đề trên liên kết trỏ tới.</summary>
    public static IEnumerable<IPublishedContent> TopicPages(HomePage home, string culture) =>
        home.Descendants<EventPage>(culture).Cast<IPublishedContent>().Concat(home.Descendants<SpacePage>(culture));

    public static IReadOnlyList<string> FieldNames => _fields;

    public static IReadOnlyList<string> ErrorCodes => _codes;
}

public sealed class ContactFormView
{
    private readonly Dictionary<string, string> _messages = [];

    public ContactFormView(
        string culture,
        ConsultInput input,
        string? privacyUrl,
        ContactAttempt attempt,
        Func<string, string> label,
        DateOnly today)
    {
        Culture = culture;
        Input = input;
        PrivacyUrl = privacyUrl;
        Today = today;
        Source = input.Source;
        Key = Guid.NewGuid().ToString();
        Errors = attempt.Result?.Errors ?? new Dictionary<string, string>();
        Needs =
        [
            .. ConsultNeeds.Codes.Select(code => new ContactOption(code, label($"Contact.Need.{code}"), input.Need == code)),
        ];

        // Chữ lỗi theo từng cặp (trường, mã) để script dùng cùng bảng với máy chủ.
        Dictionary<string, string> messages = _messages;
        foreach (string field in ContactPageView.FieldNames)
        {
            foreach (string code in ContactPageView.ErrorCodes)
            {
                messages[$"{field}.{code}"] = label(ErrorKey(field, code));
            }
        }

        foreach (string status in new[] { "success", "invalid", "rate", "closed", "token", "save", "network", "request", "sending" })
        {
            messages[status] = label(status == "success" ? "Contact.Sent" : $"Contact.Status.{status}");
        }

        Messages = JsonSerializer.Serialize(messages);
        Count = label("Contact.Count");
        Summary =
        [
            .. Errors.Where(pair => ContactPageView.FieldNames.Contains(pair.Key) && messages.ContainsKey($"{pair.Key}.{pair.Value}"))
                .Select(pair => new ContactSummaryLine(
                    $"contact-{pair.Key}",
                    Prefixed(label, pair.Key) + messages[$"{pair.Key}.{pair.Value}"])),
        ];

        if (attempt.Sent)
        {
            StatusClass = "contact-status--ok";
            StatusText = label("Contact.Sent");
        }
        else if (attempt.Result is { } result)
        {
            StatusClass = "contact-status--error";
            StatusText = label($"Contact.Status.{result.Code}");
        }
        else
        {
            StatusClass = string.Empty;
            StatusText = null;
        }

        ShowHotline = attempt.Result?.Code is "save" or "closed";

        ContactFieldView Line(string name, string caption, string? value, string type, int max, string? auto, bool required) =>
            new(name, caption, value, type, max, auto, required, false, null, null, null, Error(name));
        string Mark(string key) => label(key) + " *";
        Name = Line("name", Mark("Contact.Name"), input.Name, "text", ConsultForm.NameLimit, "name", true);
        Organisation = Line(
            "organisation", label("Contact.Company"), input.Organisation, "text", ConsultForm.LineLimit, "organization", false);
        Email = Line("email", label("Contact.Email"), input.Email, "email", ConsultForm.EmailLimit, "email", false);
        Phone = Line("phone", label("Contact.Phone"), input.Phone, "tel", ConsultForm.PhoneLimit, "tel", false);
        Topic = Line("topic", label("Contact.Subject"), input.Topic, "text", ConsultForm.LineLimit, null, false) with { Wide = true };
        PreferredDate = Line("preferredDate", label("Contact.PreferredDate"), input.PreferredDate, "date", 10, null, false) with
        {
            Min = today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            Max = today.AddYears(ConsultForm.DateYears).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        };
        Guests = Line("guests", label("Contact.Guests"), input.Guests, "number", 6, null, false) with
        {
            Min = "1",
            Max = ConsultForm.GuestsMax.ToString(CultureInfo.InvariantCulture),
            InputMode = "numeric",
        };
    }

    public ContactFieldView Name { get; }

    public ContactFieldView Organisation { get; }

    public ContactFieldView Email { get; }

    public ContactFieldView Phone { get; }

    public ContactFieldView Topic { get; }

    public ContactFieldView PreferredDate { get; }

    public ContactFieldView Guests { get; }

    public string Culture { get; }

    public ConsultInput Input { get; }

    public string? PrivacyUrl { get; }

    public DateOnly Today { get; }

    public string? Source { get; }

    public string Key { get; }

    public IReadOnlyDictionary<string, string> Errors { get; }

    public IReadOnlyList<ContactOption> Needs { get; }

    public string Messages { get; }

    public string Count { get; }

    public IReadOnlyList<ContactSummaryLine> Summary { get; }

    public string StatusClass { get; }

    public string? StatusText { get; }

    public bool ShowHotline { get; }

    // Tên trường đứng trước thông báo lỗi trong danh sách tóm tắt; đồng ý thì câu lỗi đã tự đủ nghĩa.
    private static string Prefixed(Func<string, string> label, string field)
    {
        string? key = field switch
        {
            "name" => "Contact.Name",
            "organisation" => "Contact.Company",
            "email" => "Contact.Email",
            "phone" => "Contact.Phone",
            "need" => "Contact.Need",
            "topic" => "Contact.Subject",
            "preferredDate" => "Contact.PreferredDate",
            "guests" => "Contact.Guests",
            "message" => "Contact.Message",
            _ => null,
        };
        return key is null ? string.Empty : $"{label(key)}: ";
    }

    public string? Error(string field) =>
        Errors.TryGetValue(field, out string? code) && _messages.TryGetValue($"{field}.{code}", out string? text) ? text : null;

    public bool Invalid(string field) => Errors.ContainsKey(field);

    // Cặp (trường, mã) → khóa Dictionary; email và điện thoại "required" chung một câu vì chỉ cần một trong hai.
    public static string ErrorKey(string field, string code) => (field, code) switch
    {
        ("email" or "phone", "required") => "Contact.Error.contact",
        ("need", "required") => "Contact.Error.need",
        ("consent", _) => "Contact.Error.consent",
        (_, "required") => "Contact.Error.required",
        _ => $"Contact.Error.{code}",
    };
}

/// <summary>Một ô nhập một dòng của form; Error là chữ lỗi đã dịch hoặc null.</summary>
public sealed record ContactFieldView(
    string Name,
    string Caption,
    string? Value,
    string Type,
    int MaxLength,
    string? Autocomplete,
    bool Required,
    bool Wide,
    string? Min,
    string? Max,
    string? InputMode,
    string? Error);
