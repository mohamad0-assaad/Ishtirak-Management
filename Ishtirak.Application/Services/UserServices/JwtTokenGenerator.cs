
using Ishtirak.Application.Configurations;
using Ishtirak.Application.Models;
using Ishtirak.Domains.Entities;
using Ishtirak.Utils.Constants;

using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Ishtirak.Application.Services.UserServices
{
    public class JwtTokenGenerator : ITokenGenerator
    {
        private readonly JWTConfigurations _jwtConfigurations;

        public JwtTokenGenerator(
            JWTConfigurations jwtConfigurations)
        {
            _jwtConfigurations = jwtConfigurations;
        }

        public TokenGeneratorModel GenerateToken(User user)
        {
            ArgumentNullException.ThrowIfNull(user);

            if (string.IsNullOrWhiteSpace(
                _jwtConfigurations.TokenSecret))
                throw new InvalidOperationException(
                    "JWT TokenSecret is not configured.");

            if (Encoding.UTF8.GetByteCount(
                _jwtConfigurations.TokenSecret) < 32)
                throw new InvalidOperationException(
                    "JWT TokenSecret must be at least 32 bytes long.");

            if (string.IsNullOrWhiteSpace(
                _jwtConfigurations.TokenIssuer))
                throw new InvalidOperationException(
                    "JWT TokenIssuer is not configured.");

            if (string.IsNullOrWhiteSpace(
                _jwtConfigurations.TokenAudience))
                throw new InvalidOperationException(
                    "JWT TokenAudience is not configured.");

            if (_jwtConfigurations.DurationInDays <= 0)
                throw new InvalidOperationException(
                    "JWT DurationInDays must be greater than zero.");

            var now = DateTime.UtcNow;

            var expiration = now.AddDays(
                _jwtConfigurations.DurationInDays);

            var authClaims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub,
                    user.ID.ToString()),

                new(JwtRegisteredClaimNames.Jti,
                    Guid.CreateVersion7().ToString()),

                new(JwtRegisteredClaimNames.Iat,
                    EpochTime.GetIntDate(now).ToString(),
                    ClaimValueTypes.Integer64),

                new(Claims.UserID, user.ID.ToString()),

                new(Claims.UserEmail, user.Email)
            };

            foreach (var roleName in user.UserRoles
                .Select(x => x.Role?.Name)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase))
            {
                authClaims.Add(
                    new Claim(ClaimTypes.Role, roleName!));
            }

            var authSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _jwtConfigurations.TokenSecret));

            var token = new JwtSecurityToken(
                issuer: _jwtConfigurations.TokenIssuer,
                audience: _jwtConfigurations.TokenAudience,
                notBefore: now,
                expires: expiration,
                claims: authClaims,
                signingCredentials: new SigningCredentials(
                    authSigningKey,
                    SecurityAlgorithms.HmacSha256)
            );

            var stringToken =
                new JwtSecurityTokenHandler()
                    .WriteToken(token);

            return new TokenGeneratorModel
            {
                Token = stringToken,
                Expiration = token.ValidTo
            };
        }
    }
}
