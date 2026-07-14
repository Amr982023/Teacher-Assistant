using System;
using System.Collections.Generic;
using Domain.Common;
using Domain.Common.Roles;

namespace Domain.Models
{
    /// <summary>
    /// A named, database-backed role. Permissions are stored as a single 64-bit
    /// bitmask (<see cref="PermissionsMask"/>) so a role can be an arbitrary
    /// combination of the flags defined in <see cref="Permissions"/>.
    /// </summary>
    public class Role : BaseEntity<int>
    {
        public string Name { get; private set; } = default!;
        public string? Description { get; private set; }
        public long PermissionsMask { get; private set; }

        /// <summary>
        /// System roles (Admin) cannot be deleted and cannot be renamed away
        /// from full access, to guarantee there is always at least one account
        /// that can manage the rest of the system.
        /// </summary>
        public bool IsSystemRole { get; private set; }

        private readonly List<User> _users = new();
        public IReadOnlyCollection<User> Users => _users;

        private Role() { } // ORM

        private Role(string name, string? description, long permissionsMask, bool isSystemRole)
        {
            Name = name;
            Description = description;
            PermissionsMask = permissionsMask;
            IsSystemRole = isSystemRole;
        }

        public static Result<Role> Create(string name, string? description, long permissionsMask, bool isSystemRole = false)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Result<Role>.Failure("Role name is required.");

            return Result<Role>.Success(new Role(name.Trim(), description, permissionsMask, isSystemRole));
        }

        public Result<bool> Update(string name, string? description, long permissionsMask)
        {
            if (IsSystemRole)
                return Result<bool>.Failure("The built-in Administrator role cannot be modified.");

            if (string.IsNullOrWhiteSpace(name))
                return Result<bool>.Failure("Role name is required.");

            Name = name.Trim();
            Description = description;
            PermissionsMask = permissionsMask;
            return Result<bool>.Success(true);
        }

        public bool HasPermission(long permission) => Permissions.Has(PermissionsMask, permission);
    }
}
