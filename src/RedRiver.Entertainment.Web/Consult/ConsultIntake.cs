using Microsoft.AspNetCore.Antiforgery;
using Microsoft.Extensions.Options;
using RedRiver.Entertainment.Core.Consult;
using Umbraco.Cms.Core.Configuration.Models;

namespace RedRiver.Entertainment.Web.Consult;

/// <summary>Kết quả một lượt gửi: mã trạng thái HTTP, mã kết quả và lỗi theo trường.</summary>
public sealed record IntakeResult(int Status, string Code, IReadOnlyDictionary<string, string> Errors)
{
    public const string Accepted = "ok";

    public bool Ok => Code == Accepted;
}

/// <summary>
/// Xử lý chung cho cả hai đường gửi, đúng thứ tự: công tắc, tần suất, kích thước, chống giả mạo, tệp, dịch vụ.
/// Log chỉ có id yêu cầu, mã kết quả và loại lỗi.
/// </summary>
public sealed class ConsultIntake(
    IOptionsMonitor<ConsultOptions> options,
    ConsultRateLimiter limiter,
    IAntiforgery antiforgery,
    ConsultSubmission submission,
    ConsultRecipientsProvider recipients,
    IOptionsMonitor<WebRoutingSettings> routing,
    ILogger<ConsultIntake> logger)
{
    public const int BodyLimit = 65536;

    private static readonly IReadOnlyDictionary<string, string> _none = new Dictionary<string, string>();

    public async Task<IntakeResult> ProcessAsync(HttpContext context)
    {
        HttpRequest request = context.Request;
        CancellationToken cancellationToken = context.RequestAborted;
        if (!options.CurrentValue.AcceptSubmissions)
        {
            return Refuse(StatusCodes.Status503ServiceUnavailable, "closed");
        }

        if (!limiter.TryAcquire(context.Connection.RemoteIpAddress))
        {
            return Refuse(StatusCodes.Status429TooManyRequests, "rate");
        }

        if (request.ContentLength > BodyLimit)
        {
            return Refuse(StatusCodes.Status413PayloadTooLarge, "request");
        }

        if (!request.HasFormContentType)
        {
            return Refuse(StatusCodes.Status400BadRequest, "request");
        }

        IFormCollection form;
        try
        {
            form = await request.ReadFormAsync(cancellationToken);
        }
        catch (BadHttpRequestException exception)
        {
            return Refuse(exception.StatusCode, "request");
        }
        catch (InvalidDataException)
        {
            return Refuse(StatusCodes.Status400BadRequest, "request");
        }

        try
        {
            await antiforgery.ValidateRequestAsync(context);
        }
        catch (AntiforgeryValidationException)
        {
            return Refuse(StatusCodes.Status400BadRequest, "token");
        }

        if (form.Files.Count > 0)
        {
            return Refuse(StatusCodes.Status400BadRequest, "request");
        }

        RecipientSettings settings = await recipients.GetAsync(cancellationToken);
        string? backoffice = ConsultMail.BackofficeUrl(routing.CurrentValue.UmbracoApplicationUrl);
        ConsultResult result = await submission.SubmitAsync(
            Read(form),
            created => ConsultMail.Compose(created, ConsultRecipients.For(settings, created.Draft.Need), backoffice),
            cancellationToken);
        switch (result.Outcome)
        {
            case ConsultOutcome.Invalid:
                return new IntakeResult(StatusCodes.Status400BadRequest, "invalid", result.Errors);
            case ConsultOutcome.SaveFailed:
                logger.LogError("Consult save failed {RequestId} {ErrorType}", result.Id, result.ErrorType);
                return new IntakeResult(StatusCodes.Status500InternalServerError, "save", _none);
            default:
                logger.LogInformation("Consult accepted {RequestId}", result.Id);
                return new IntakeResult(StatusCodes.Status201Created, IntakeResult.Accepted, _none);
        }
    }

    public static ConsultInput Read(IFormCollection form) => new(
        form["name"],
        form["organisation"],
        form["email"],
        form["phone"],
        form["need"],
        form["topic"],
        form["preferredDate"],
        form["guests"],
        form["message"],
        !string.IsNullOrEmpty(form["consent"]),
        form["culture"],
        form["source"],
        form["key"],
        form["rrExtra"]);

    private IntakeResult Refuse(int status, string code)
    {
        logger.LogInformation("Consult refused {Code}", code);
        return new IntakeResult(status, code, _none);
    }
}
