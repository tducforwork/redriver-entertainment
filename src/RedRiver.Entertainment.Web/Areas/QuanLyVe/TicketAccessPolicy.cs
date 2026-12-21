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
/// Cho vào khu quản lý vé khi người dùng Backoffice đang đăng nhập (cookie Backoffice) còn hoạt động và thuộc nhóm đủ quyền.
/// Nhóm được đọc lại từ database mỗi lượt, không tin claim trong cookie: gỡ nhóm có hiệu lực ngay.
/// </summary>
public sealed class TicketAccessHandler(IServiceScopeFactory scopes) : AuthorizationHandler<TicketAccessRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        TicketAccessRequirement requirement)
    {
        string? id = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (id is null)
        {
            return;
        }

        using IServiceScope scope = scopes.CreateScope();
        BackOfficeIdentityUser? identity =
            await scope.ServiceProvider.GetRequiredService<IBackOfficeUserManager>().FindByIdAsync(id);
        if (identity is null)
        {
            return;
        }

        IUser? user = await scope.ServiceProvider.GetRequiredService<IUserService>().GetAsync(identity.Key);
        if (user is null || !user.IsApproved || user.IsLockedOut)
        {
            return;
        }

        if (TicketAccess.For(user.Groups.Select(group => group.Alias)) >= requirement.Minimum)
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
            return Task.CompletedTask;
        }

        return _inner.HandleAsync(next, context, policy, authorizeResult);
    }
}

public sealed class TicketAccessComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        // Phải là singleton: các authorizer singleton của Umbraco dùng IAuthorizationService.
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
