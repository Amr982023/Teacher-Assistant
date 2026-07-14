using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using Application.ServicesInterfaces;
using Domain.Common;
using Domain.Common.Roles;
using Domain.Interfaces.UOW;
using Domain.Models;

namespace Application.Services
{
    public class RoleService : IRoleService
    {
        private readonly IUnitOfWork _uow;

        public RoleService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public IReadOnlyList<PermissionCatalogItemDto> GetPermissionCatalog()
            => Permissions.All.Select(p => new PermissionCatalogItemDto(p.Value, p.Key, p.DisplayName, p.Group)).ToList();

        public async Task<Result<IEnumerable<RoleDto>>> GetAllAsync()
        {
            var roles = await _uow.Roles.GetAllAsync();
            return Result<IEnumerable<RoleDto>>.Success(roles.Select(ToDto));
        }

        public async Task<Result<RoleDto>> GetByIdAsync(int id)
        {
            var role = await _uow.Roles.GetByIdAsync(id);
            return role is null
                ? Result<RoleDto>.Failure("Role not found.")
                : Result<RoleDto>.Success(ToDto(role));
        }

        public async Task<Result<RoleDto>> CreateAsync(CreateRoleRequest request)
        {
            if (await _uow.Roles.IsNameTakenAsync(request.Name))
                return Result<RoleDto>.Failure("A role with this name already exists.");

            var mask = CombineMask(request.Permissions);
            var created = Role.Create(request.Name, request.Description, mask);
            if (!created.IsSuccess)
                return Result<RoleDto>.Failure(created.ErrorMessage!);

            await _uow.Roles.AddAsync(created.Value!);
            await _uow.SaveChangesAsync();
            return Result<RoleDto>.Success(ToDto(created.Value!));
        }

        public async Task<Result<RoleDto>> UpdateAsync(int id, UpdateRoleRequest request)
        {
            var role = await _uow.Roles.GetByIdAsync(id);
            if (role is null)
                return Result<RoleDto>.Failure("Role not found.");

            if (await _uow.Roles.IsNameTakenAsync(request.Name, id))
                return Result<RoleDto>.Failure("A role with this name already exists.");

            var mask = CombineMask(request.Permissions);
            var updated = role.Update(request.Name, request.Description, mask);
            if (!updated.IsSuccess)
                return Result<RoleDto>.Failure(updated.ErrorMessage!);

            _uow.Roles.Update(role);
            await _uow.SaveChangesAsync();
            return Result<RoleDto>.Success(ToDto(role));
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            var role = await _uow.Roles.GetByIdAsync(id);
            if (role is null)
                return Result<bool>.Failure("Role not found.");

            if (role.IsSystemRole)
                return Result<bool>.Failure("The built-in Administrator role cannot be deleted.");

            if (role.Users.Count > 0 || await _uow.Users.AnyAsync(u => u.RoleId == id))
                return Result<bool>.Failure("Cannot delete a role that is still assigned to users.");

            await _uow.Roles.DeleteAsync(role);
            await _uow.SaveChangesAsync();
            return Result<bool>.Success(true);
        }

        /// <summary>
        /// Guarantees a full-access "Administrator" system role exists — used on
        /// first run so the very first registered account has somewhere to attach.
        /// </summary>
        public async Task<Result<Role>> EnsureAdminRoleExistsAsync()
        {
            var existing = await _uow.Roles.GetAdminRoleAsync();
            if (existing is not null)
                return Result<Role>.Success(existing);

            var created = Role.Create("Administrator", "Full system access. Built-in and cannot be modified.",
                Permissions.FullAccess, isSystemRole: true);
            if (!created.IsSuccess)
                return Result<Role>.Failure(created.ErrorMessage!);

            await _uow.Roles.AddAsync(created.Value!);
            await _uow.SaveChangesAsync();
            return Result<Role>.Success(created.Value!);
        }

        private static long CombineMask(IReadOnlyList<long> permissions)
            => permissions is null ? 0L : permissions.Aggregate(0L, (acc, p) => acc | p);

        private static RoleDto ToDto(Role role) => new(
            role.Id,
            role.Name,
            role.Description,
            role.PermissionsMask,
            role.IsSystemRole,
            role.Users.Count,
            Permissions.All.Where(p => role.HasPermission(p.Value)).Select(p => p.Key).ToList());
    }
}
