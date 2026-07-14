using System.Threading.Tasks;
using Infrastructure.Services.Security;
using Microsoft.AspNetCore.Authorization;

namespace Api.Security
{
    public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            var claim = context.User.FindFirst(JwtService.PermissionsClaimType);
            if (claim is not null && long.TryParse(claim.Value, out var mask))
            {
                if ((mask & requirement.Permission) == requirement.Permission)
                    context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
