using System.Collections.Generic;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Common;

namespace Application.ServicesInterfaces
{
    public interface IRoleService
    {
        IReadOnlyList<PermissionCatalogItemDto> GetPermissionCatalog();
        Task<Result<IEnumerable<RoleDto>>> GetAllAsync();
        Task<Result<RoleDto>> GetByIdAsync(int id);
        Task<Result<RoleDto>> CreateAsync(CreateRoleRequest request);
        Task<Result<RoleDto>> UpdateAsync(int id, UpdateRoleRequest request);
        Task<Result<bool>> DeleteAsync(int id);
        Task<Result<Domain.Models.Role>> EnsureAdminRoleExistsAsync();
    }
}
