using Microsoft.AspNetCore.Authorization;

namespace Api.Security
{
    /// <summary>
    /// Usage: [RequirePermission(Permissions.ManageStudents)]
    /// Requires the caller's JWT "permissions" bitmask claim to contain this bit.
    /// The matching policy is auto-registered for every flag in Permissions.All
    /// at startup (see Program.cs).
    /// </summary>
    public class RequirePermissionAttribute : AuthorizeAttribute
    {
        public RequirePermissionAttribute(long permission)
        {
            Policy = PolicyName(permission);
        }

        public static string PolicyName(long permission) => $"perm:{permission}";
    }
}
