using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.ServicesInterfaces.Security;
using Application.Settings;
using Domain.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services.Security
{
    public class JwtService : IJwtService
    {
        public const string PermissionsClaimType = "permissions";
        public const string RoleNameClaimType = "roleName";

        private readonly JwtSettings _settings;

        public JwtService(IOptions<JwtSettings> settings)
        {
            _settings = settings.Value;
        }

        public JwtToken GenerateToken(User user)
        {
            if (string.IsNullOrWhiteSpace(_settings.Secret) || _settings.Secret.Length < 32)
                throw new InvalidOperationException(
                    "Jwt:Secret must be configured in appsettings.json with at least 32 characters.");

            var expires = DateTime.UtcNow.AddMinutes(_settings.ExpiryMinutes);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName),
                new(ClaimTypes.Email, user.Email),
                new(PermissionsClaimType, (user.Role?.PermissionsMask ?? 0L).ToString()),
            };

            if (user.Role is not null)
                claims.Add(new Claim(RoleNameClaimType, user.Role.Name));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: expires,
                signingCredentials: creds);

            var value = new JwtSecurityTokenHandler().WriteToken(token);
            return new JwtToken(value, expires);
        }
    }
}
