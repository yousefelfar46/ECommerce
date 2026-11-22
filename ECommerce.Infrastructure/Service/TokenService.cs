using ECommerce.Application.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ECommerce.Infrastructure.Service
{
    internal class TokenService : ITokenService
    {
        private readonly JWTSettings _jwtSettings;

        public TokenService(IOptions<JWTSettings> jwtOptions)
        {
            _jwtSettings = jwtOptions.Value;
        }
        public string CreateToken(string userId, string email, string userName, IReadOnlyList<string> roles)
        {

            #region Claims
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier , userId),
                new Claim(ClaimTypes.Email , email),
                new Claim(ClaimTypes.Name , userName),
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));


            #endregion

            var secKey = _jwtSettings.SecretKey; if (string.IsNullOrWhiteSpace(secKey))
                throw new InvalidOperationException("Jwt Secret Key Is Missing");

            if (secKey.Length < 32)
                throw new InvalidOperationException("Jwt Secret Key Is Too Short");


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secKey));
            var credintials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                signingCredentials: credintials

                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class JWTSettings
    {
        public string SecretKey { get; set; } = default!;
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int ExpirationMinutes { get; set; }
    }
}
