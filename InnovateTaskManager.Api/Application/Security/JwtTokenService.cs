using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Api.Domain.Entities;
using Microsoft.IdentityModel.Tokens;

namespace Api.Application.Security
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly IConfiguration _config;

        public JwtTokenService(IConfiguration config)
        {
            _config = config;
        }

        public string CreateToken(User user)
        {
            IConfigurationSection jwtSection = _config.GetSection("Jwt");

            string issuer = jwtSection["Issuer"] ?? string.Empty;
            string audience = jwtSection["Audience"] ?? string.Empty;
            string key = jwtSection["Key"] ?? string.Empty;

            string expiresMinutesRaw = jwtSection["ExpiresMinutes"] ?? "60";
            int expiresMinutes = int.Parse(expiresMinutesRaw);

            if (string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience) ||
                string.IsNullOrWhiteSpace(key))
            {
                throw new InvalidOperationException("Jwt settings are not configured (Issuer/Audience/Key).");
            }

            List<Claim> claims = new List<Claim>();

            Claim subClaim = new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString());
            claims.Add(subClaim);

            Claim uniqueNameClaim = new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName);
            claims.Add(uniqueNameClaim);

            Claim userNameClaim = new Claim("username", user.UserName);
            claims.Add(userNameClaim);

            if (!string.IsNullOrWhiteSpace(user.Role))
            {
                Claim roleClaim = new Claim(ClaimTypes.Role, user.Role);
                claims.Add(roleClaim);
            }

            Claim jtiClaim = new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString());
            claims.Add(jtiClaim);

            SymmetricSecurityKey signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            SigningCredentials credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
                signingCredentials: credentials
            );

            string jwt = new JwtSecurityTokenHandler().WriteToken(token);
            return jwt;
        }
    }
}