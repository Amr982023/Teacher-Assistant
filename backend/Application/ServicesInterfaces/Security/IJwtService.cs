using System;
using Domain.Models;

namespace Application.ServicesInterfaces.Security
{
    public record JwtToken(string Value, DateTime ExpiresAtUtc);

    /// <summary>
    /// Issues signed JWT access tokens carrying the user's identity plus their
    /// resolved bitwise permission mask, so the API can authorize requests
    /// without a database round-trip on every call.
    /// </summary>
    public interface IJwtService
    {
        JwtToken GenerateToken(User user);
    }
}
