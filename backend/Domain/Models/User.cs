using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Common;

namespace Domain.Models
{
    public class User : Person
    {
        public string UserName { get; private set; }
        public string Email { get; private set; }

        /// <summary>
        /// Legacy free-text permission column, retained for backward
        /// compatibility with the original WinForms Presentation layer.
        /// New code should rely on <see cref="RoleId"/> / <see cref="Role"/>
        /// and its bitwise <c>PermissionsMask</c> instead.
        /// </summary>
        public string Permission { get; private set; }

        public string HashedPassword { get; private set; }

        public int? RoleId { get; private set; }
        public Role? Role { get; private set; }

        public bool IsActive { get; private set; } = true;

        private User() { }

        private User(string first, string last, string phone, string gender, string? mid,
                     string userName, string email, string permission, string hashedPassword)
            : base(first, last, phone, gender, mid)
        {
            UserName = userName;
            Email = email;
            Permission = permission;
            HashedPassword = hashedPassword;
        }

        public static Result<User> Create(
            string firstName, string lastName, string phone, string gender,
            string userName, string email, string permission, string hashedPassword,
            string? midName = null)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                return Result<User>.Failure("First name required.");
            if (string.IsNullOrWhiteSpace(userName))
                return Result<User>.Failure("Username required.");

            return Result<User>.Success(
                new User(firstName, lastName, phone, gender, midName,
                         userName, email, permission, hashedPassword));
        }

        /// <summary>Assigns / re-assigns the role for this user (post-creation).</summary>
        public void AssignRole(Role role)
        {
            Role = role;
            RoleId = role.Id;
            // Keep the legacy string column in sync so any remaining WinForms
            // code path that still reads Permission continues to work.
            Permission = role.PermissionsMask.ToString();
        }

        public void SetActive(bool isActive) => IsActive = isActive;

        public void SetPassword(string hashedPassword) => HashedPassword = hashedPassword;

        public void UpdateProfile(string firstName, string lastName, string phone, string gender,
            string email, string? midName = null)
        {
            FirstName = firstName;
            LastName = lastName;
            PersonalPhone = phone;
            Gender = gender;
            Email = email;
            MidName = midName;
        }
    }


}
