using System.Threading.Tasks;
using Application.DTOs;
using Domain.Common;

namespace Application.ServicesInterfaces
{
    public interface IAuthService
    {
        Task<bool> AnyUsersExistAsync();
        Task<Result<AuthResponse>> RegisterFirstAdminAsync(RegisterFirstAdminRequest request);
        Task<Result<AuthResponse>> LoginAsync(LoginRequest request);
        Task<Result<AuthUserDto>> GetCurrentUserAsync(int userId);
    }
}
