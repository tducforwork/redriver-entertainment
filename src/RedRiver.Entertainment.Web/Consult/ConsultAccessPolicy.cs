using Microsoft.AspNetCore.Authorization;
using RedRiver.Entertainment.Core.Security;
using Umbraco.Cms.Core.Security;

namespace RedRiver.Entertainment.Web.Consult;

public static class ConsultPolicies
{
    public const string Access = "RrConsultAccess";
}

public sealed class ConsultAccessRequirement : IAuthorizationRequirement;

/// <summary>Chỉ người dùng Backoffice thuộc nhóm có khu vực "Tư vấn" được gọi API tư vấn.</summary>
// Chép có chọn lọc từ redriverco (RedRiver.Web/Consult/ConsultAccessPolicy.cs, commit 9a80ed4), đổi namespace.
public sealed class ConsultAccessHandler(IBackOfficeSecurityAccessor security)
    : AuthorizationHandler<ConsultAccessRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ConsultAccessRequirement requirement)
    {
        if (security.BackOfficeSecurity?.CurrentUser?.AllowedSections.Contains(EditorialRoles.ConsultSection) == true)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
