using System.Collections.Generic;

namespace Application.DTOs
{
    public record RoleDto(
        int Id, string Name, string? Description, long PermissionsMask,
        bool IsSystemRole, int UserCount, IReadOnlyList<string> PermissionKeys);

    public record PermissionCatalogItemDto(long Value, string Key, string DisplayName, string Group);

    public record CreateRoleRequest(string Name, string? Description, IReadOnlyList<long> Permissions);

    public record UpdateRoleRequest(string Name, string? Description, IReadOnlyList<long> Permissions);
}
