using Microsoft.AspNetCore.Authorization;

namespace Api.Security
{
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public long Permission { get; }
        public PermissionRequirement(long permission) => Permission = permission;
    }
}
