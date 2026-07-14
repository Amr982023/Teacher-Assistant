using System;
using System.Threading.Tasks;
using Application.DTOs;
using Application.ServicesInterfaces;
using Application.ServicesInterfaces.Security;
using Domain.Common;
using Domain.Interfaces.UOW;
using Domain.Models;

namespace Application.Services
{
    /// <summary>
    /// Handles the "is this a brand-new install?" bootstrap flow plus regular
    /// username/password login. The very first account ever created on a
    /// fresh database is automatically granted the built-in Administrator
    /// role — after that, registration always requires an authenticated
    /// admin (see UsersController.Create), never this endpoint.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _uow;
        private readonly IPasswordHasher _hasher;
        private readonly IJwtService _jwt;
        private readonly IRoleService _roleService;

        public AuthService(IUnitOfWork uow, IPasswordHasher hasher, IJwtService jwt, IRoleService roleService)
        {
            _uow = uow;
            _hasher = hasher;
            _jwt = jwt;
            _roleService = roleService;
        }

        public async Task<bool> AnyUsersExistAsync()
            => await _uow.Users.AnyAsync(u => true);

        public async Task<Result<AuthResponse>> RegisterFirstAdminAsync(RegisterFirstAdminRequest request)
        {
            if (await AnyUsersExistAsync())
                return Result<AuthResponse>.Failure(
                    "Setup already completed — an account already exists. Please sign in instead.");

            if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
                return Result<AuthResponse>.Failure("Username and password are required.");

            if (request.Password.Length < 6)
                return Result<AuthResponse>.Failure("Password must be at least 6 characters long.");

            if (await _uow.Users.IsUserNameTakenAsync(request.UserName))
                return Result<AuthResponse>.Failure("Username is already taken.");

            if (await _uow.Users.IsEmailTakenAsync(request.Email))
                return Result<AuthResponse>.Failure("Email is already in use.");

            var adminRoleResult = await _roleService.EnsureAdminRoleExistsAsync();
            if (!adminRoleResult.IsSuccess)
                return Result<AuthResponse>.Failure(adminRoleResult.ErrorMessage!);

            var hashed = _hasher.Hash(request.Password);
            var created = User.Create(
                request.FirstName, request.LastName, request.Phone, request.Gender,
                request.UserName, request.Email, adminRoleResult.Value!.PermissionsMask.ToString(),
                hashed, request.MidName);

            if (!created.IsSuccess)
                return Result<AuthResponse>.Failure(created.ErrorMessage!);

            var user = created.Value!;
            user.AssignRole(adminRoleResult.Value!);

            await _uow.Users.AddAsync(user);
            await _uow.SaveChangesAsync();

            return Result<AuthResponse>.Success(BuildAuthResponse(user));
        }

        public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request)
        {
            var user = await _uow.Users.GetByUserNameAsync(request.UserName);
            if (user is null || !_hasher.Verify(request.Password, user.HashedPassword))
                return Result<AuthResponse>.Failure("Invalid username or password.");

            if (!user.IsActive)
                return Result<AuthResponse>.Failure("This account has been deactivated. Contact an administrator.");

            return Result<AuthResponse>.Success(BuildAuthResponse(user));
        }

        public async Task<Result<AuthUserDto>> GetCurrentUserAsync(int userId)
        {
            var user = await _uow.Users.GetWithPersonAsync(userId);
            return user is null
                ? Result<AuthUserDto>.Failure("User not found.")
                : Result<AuthUserDto>.Success(ToDto(user));
        }

        private AuthResponse BuildAuthResponse(User user)
        {
            var token = _jwt.GenerateToken(user);
            return new AuthResponse(token.Value, token.ExpiresAtUtc, ToDto(user));
        }

        private static AuthUserDto ToDto(User user) => new(
            user.Id, user.FirstName, user.LastName, user.FullName,
            user.UserName, user.Email, user.IsActive,
            user.RoleId, user.Role?.Name, user.Role?.PermissionsMask ?? 0L);
    }
}
