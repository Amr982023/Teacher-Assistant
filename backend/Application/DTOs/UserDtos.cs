namespace Application.DTOs
{
    public record CreateUserRequest(
        string FirstName, string LastName, string? MidName, string Phone, string Gender,
        string UserName, string Email, string Password, int RoleId);

    public record UpdateUserRequest(
        string FirstName, string LastName, string? MidName, string Phone, string Gender, string Email);

    public record UserListItemDto(
        int Id, string FullName, string UserName, string Email, string Phone,
        bool IsActive, int? RoleId, string? RoleName);
}
