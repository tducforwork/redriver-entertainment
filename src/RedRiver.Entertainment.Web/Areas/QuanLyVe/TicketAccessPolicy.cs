using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using RedRiver.Entertainment.Core.Security;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Models.Membership;
using Umbraco.Cms.Core.Security;
using Umbraco.Cms.Core.Services;

namespace RedRiver.Entertainment.Web.Areas.QuanLyVe;

public static class TicketPolicies
{
    public const string View = "RrTicketView";
    public const string Manage = "RrTicketManage";
}

public sealed class TicketAccessRequirement(TicketAccessLevel minimum) : IAuthorizationRequirement
{
    public TicketAccessLevel Minimum { get; } = minimum;
}

/// <summary>
/// Tra mức quyền vé của người dùng Backoffice đang đăng nhập (cookie Backoffice). Nhóm được đọc lại từ database mỗi lượt,
/// không tin claim trong cookie: gỡ nhóm, khóa hoặc vô hiệu hóa tài khoản có hiệu lực ngay.
/// </summary>
public sealed class TicketAccessResolver(IServiceScopeFactory scopes)
{
    public async Task<TicketAccessLevel> LevelAsync(ClaimsPrincipal principal)
    {
        string? id = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (id is null)
        {
            return TicketAccessLevel.None;
        }

        using IServiceScope scope = scopes.CreateScope();
        BackOfficeIdentityUser? identity =
            await scope.ServiceProvider.GetRequiredService<IBackOfficeUserManager>().FindByIdAsync(id);
        if (identity is null)
        {
            return TicketAccessLevel.None;
        }

        IUser? user = await scope.ServiceProvider.GetRequiredService<IUserService>().GetAsync(identity.Key);
        return user is null || !user.IsApproved || user.IsLockedOut
            ? TicketAccessLevel.None
            : TicketAccess.For(user.Groups.Select(group => group.Alias));
    }
}

/// <summary>Cho vào khu quản lý vé khi người dùng đủ mức quyền của chính sách.</summary>
public sealed class TicketAccessHandler(TicketAccessResolver resolver) : AuthorizationHandler<TicketAccessRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        TicketAccessRequirement requirement)
    {
        if (await resolver.LevelAsync(context.User) >= requirement.Minimum)
        {
            context.Succeed(requirement);
        }
    }
}

/// <summary>
/// Người đã đăng nhập nhưng thiếu quyền vào khu quản lý vé nhận 403, không bị đưa về trang đăng nhập (mặc định của
/// cookie Backoffice, dễ gây vòng lặp đăng nhập). Chưa đăng nhập vẫn được chuyển tới đăng nhập Backoffice.
/// </summary>
public sealed class TicketAuthorizationResultHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _inner = new();

    public Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        if (authorizeResult.Forbidden && policy.Requirements.OfType<TicketAccessRequirement>().Any())
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.Headers.CacheControl = "no-store";
            context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
            context.Response.ContentType = "text/html; charset=utf-8";
            return context.Response.WriteAsync(
                "<!doctype html><meta charset=utf-8><meta name=robots content=noindex><title>403</title>"
                + "<h1>403</h1><p>Tài khoản này không có quyền dùng chức năng này.</p>");
        }

        return _inner.HandleAsync(next, context, policy, authorizeResult);
    }
}

public sealed class TicketAccessComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        // Phải là singleton: các authorizer singleton của Umbraco dùng IAuthorizationService.
        builder.Services.AddSingleton<TicketAccessResolver>();
        builder.Services.AddSingleton<IAuthorizationHandler, TicketAccessHandler>();
        builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, TicketAuthorizationResultHandler>();
        builder.Services.AddAuthorization(options =>
        {
            AddPolicy(options, TicketPolicies.View, TicketAccessLevel.View);
            AddPolicy(options, TicketPolicies.Manage, TicketAccessLevel.Manage);
        });
    }

    private static void AddPolicy(AuthorizationOptions options, string name, TicketAccessLevel level) =>
        options.AddPolicy(name, policy => policy
            .AddAuthenticationSchemes(Constants.Security.BackOfficeAuthenticationType)
            .RequireAuthenticatedUser()
            .AddRequirements(new TicketAccessRequirement(level)));
}
