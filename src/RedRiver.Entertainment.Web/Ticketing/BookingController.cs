using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using RedRiver.Entertainment.Ticketing.Rules;
using RedRiver.Entertainment.Ticketing.Services;

namespace RedRiver.Entertainment.Web.Ticketing;

/// <summary>
/// Nhận đơn đặt vé từ form (script gửi JSON, không script gửi form thường). Thứ tự: công tắc, tần suất, kích thước,
/// chống giả mạo, sự kiện, kiểm tra form, trường mồi, dịch vụ. Log chỉ có mã đơn hoặc mã kết quả.
/// </summary>
[Route("{culture:regex(^(vi|en)$)}/events/{slug}/booking")]
// Mã chống giả mạo được kiểm tay sau công tắc và giới hạn tần suất để trả đúng mã trạng thái.
[IgnoreAntiforgeryToken]
public sealed partial class BookingController(
    IOptionsMonitor<TicketingOptions> options,
    BookingRateLimiter limiter,
    IAntiforgery antiforgery,
    EventResolver events,
    ITicketCatalog catalog,
    IBookingService bookings,
    TimeProvider clock,
    ILogger<BookingController> logger) : Controller
{
    public const string ResultParameter = "booking";
    public const string TicketPrefix = "qty_";

    [HttpPost]
    public async Task<IActionResult> Post(string culture, string slug)
    {
        CancellationToken cancellationToken = HttpContext.RequestAborted;
        bool json = Request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase);
        TicketingOptions settings = options.CurrentValue;
        if (!settings.AcceptBookings)
        {
            return Refuse(json, culture, slug, StatusCodes.Status503ServiceUnavailable, "closed");
        }

        if (!limiter.TryAcquire(HttpContext.Connection.RemoteIpAddress))
        {
            return Refuse(json, culture, slug, StatusCodes.Status429TooManyRequests, "rate");
        }

        if (Request.ContentLength > settings.MaxBodyBytes)
        {
            return Refuse(json, culture, slug, StatusCodes.Status413PayloadTooLarge, "request");
        }

        if (!Request.HasFormContentType)
        {
            return Refuse(json, culture, slug, StatusCodes.Status400BadRequest, "request");
        }

        IFormCollection form;
        try
        {
            form = await Request.ReadFormAsync(cancellationToken);
        }
        catch (BadHttpRequestException exception)
        {
            return Refuse(json, culture, slug, exception.StatusCode, "request");
        }
        catch (InvalidDataException)
        {
            return Refuse(json, culture, slug, StatusCodes.Status400BadRequest, "request");
        }

        try
        {
            await antiforgery.ValidateRequestAsync(HttpContext);
        }
        catch (AntiforgeryValidationException)
        {
            return Refuse(json, culture, slug, StatusCodes.Status400BadRequest, "token");
        }

        if (form.Files.Count > 0)
        {
            return Refuse(json, culture, slug, StatusCodes.Status400BadRequest, "request");
        }

        EventRef? evt = events.Resolve(culture, slug);
        DateTimeOffset now = clock.GetUtcNow();
        TicketCatalogView? sales = evt is null ? null : await catalog.GetAsync(evt, now, cancellationToken);
        if (evt is null || sales is null)
        {
            return Refuse(json, culture, slug, StatusCodes.Status410Gone, "not-open");
        }

        BookingCheck check = BookingForm.Check(Read(form, culture), sales.MaxPerBooking);
        if (check.IsTrapped)
        {
            // Bot nhận kết quả như thành công nhưng không có đơn nào được lưu.
            logger.LogInformation("Booking trapped");
            return json
                ? StatusCode(StatusCodes.Status201Created, new { ok = true })
                : SeeOther(culture, slug, "ok");
        }

        if (check.Draft is null)
        {
            logger.LogInformation("Booking refused invalid");
            return json
                ? StatusCode(StatusCodes.Status400BadRequest, new { ok = false, code = "invalid", errors = check.Errors })
                : SeeOther(culture, slug, "invalid");
        }

        BookingResult result;
        try
        {
            result = await bookings.CreateAsync(evt, check.Draft, now, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError("Booking save failed {ErrorType}", exception.GetType().Name);
            return Refuse(json, culture, slug, StatusCodes.Status500InternalServerError, "save");
        }

        if (!result.Ok)
        {
            (int status, string code) = result.Reason switch
            {
                RejectReason.SoldOut => (StatusCodes.Status409Conflict, "sold-out"),
                RejectReason.Closed => (StatusCodes.Status410Gone, "closed"),
                RejectReason.NotOpen => (StatusCodes.Status410Gone, "not-open"),
                RejectReason.TooMany => (StatusCodes.Status400BadRequest, "too-many"),
                _ => (StatusCodes.Status400BadRequest, "invalid"),
            };
            logger.LogInformation("Booking refused {Code}", code);
            return json
                ? StatusCode(status, new { ok = false, code, tierId = result.TierId })
                : SeeOther(culture, slug, code);
        }

        logger.LogInformation("Booking {Outcome} {BookingCode}", result.Outcome, result.Code);
        string address = $"/{culture}/booking/{Uri.EscapeDataString(result.Code!)}?t={Uri.EscapeDataString(result.Token!)}";
        Response.Headers.CacheControl = "no-store";
        return json
            ? StatusCode(StatusCodes.Status201Created, new { ok = true, redirect = address })
            : See(address);
    }

    public static BookingInput Read(IFormCollection form, string culture) => new(
        form["key"],
        culture == "en" ? "en" : "vi",
        form["name"],
        form["phone"],
        form["email"],
        form["note"],
        !string.IsNullOrEmpty(form["consent"]),
        [.. form.Keys
            .Select(key => TicketField().Match(key))
            .Where(match => match.Success)
            .Select(match => (Id: match.Groups[1].Value, Quantity: form[TicketPrefix + match.Groups[1].Value].ToString()))
            .Select(pair => new BookingLine(
                int.TryParse(pair.Id, NumberStyles.None, CultureInfo.InvariantCulture, out int id) ? id : 0,
                int.TryParse(pair.Quantity, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, CultureInfo.InvariantCulture, out int quantity)
                    ? quantity
                    : -1))],
        form["rrExtra"]);

    private IActionResult Refuse(bool json, string culture, string slug, int status, string code)
    {
        logger.LogInformation("Booking refused {Code}", code);
        return json ? StatusCode(status, new { ok = false, code }) : SeeOther(culture, slug, code);
    }

    // Không có script: quay về trang sự kiện, nơi khối vé hiện thông báo theo mã kết quả.
    private IActionResult SeeOther(string culture, string slug, string code)
    {
        string? url = events.Resolve(culture, slug) is { } evt ? events.EventUrl(evt.ContentKey, culture) : null;
        string target = $"{url ?? $"/{culture}/"}?{ResultParameter}={code}#dat-ve";
        return See(target);
    }

    private IActionResult See(string location)
    {
        Response.Headers.Location = location;
        return StatusCode(StatusCodes.Status303SeeOther);
    }

    [GeneratedRegex("^" + TicketPrefix + "([0-9]{1,9})$")]
    private static partial Regex TicketField();
}
