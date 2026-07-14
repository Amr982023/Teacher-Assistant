namespace Application.DTOs
{
    public record RegisterFirstAdminRequest(
        string FirstName,
        string LastName,
        string? MidName,
        string Phone,
        string Gender,
        string UserName,
        string Email,
        string Password);

    public record LoginRequest(string UserName, string Password);

    public record AuthUserDto(
        int Id,
        string FirstName,
        string LastName,
        string FullName,
        string UserName,
        string Email,
        bool IsActive,
        int? RoleId,
        string? RoleName,
        long PermissionsMask);

    public record AuthResponse(string Token, System.DateTime ExpiresAtUtc, AuthUserDto User);

    public record SystemStatusResponse(bool HasUsers, bool IsLicensed);
}
