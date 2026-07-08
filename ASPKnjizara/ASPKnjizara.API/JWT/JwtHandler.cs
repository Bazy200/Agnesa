using ASPKnjizara.DataAccess;
using Domain;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ASPKnjizara.API.JWT
{
    public class JwtHandler
    {
        private readonly ASPContext _context;
        private readonly AppSettings appSettings;

        public JwtHandler(ASPContext context, AppSettings _appSettings)
        {
           _context = context;
           appSettings = _appSettings; 
        }

        public JwtTokenResponse MakeToken(User user)
        {
            Guid tokenGuid = Guid.NewGuid();

            var tokenId = tokenGuid.ToString();

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Iss, appSettings.JwtSettings.Issuer),
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
                new Claim("FirstName",user.FirstName),
                new Claim("LastName", user.LastName),
                new Claim("Id", user.Id.ToString()),
                new Claim("Email", user.Email),
                new Claim("TokenId", tokenId),
                new Claim("RoleId", user.RoleId.ToString()),
                new Claim("Role", user.Role.Name)

            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(appSettings.JwtSettings.SecretKey));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var now = DateTime.UtcNow;

            var token = new JwtSecurityToken(
                issuer: appSettings.JwtSettings.Issuer,
                audience: "Any",
                claims: claims,
                expires:now.AddSeconds(appSettings.JwtSettings.DurationSeconds),
                notBefore:now,
                signingCredentials:credentials
            );

            var refreshToken = Guid.NewGuid().ToString();

            var JwtToken = new AuthToken
            {
                TokenId = tokenId,
                Created_at = now,
                Expires_at = now.AddSeconds(appSettings.JwtSettings.DurationSeconds),
                
                UserId = user.Id,
            };

            var RefreshTokenEntity = new AuthToken
            {
                TokenId = refreshToken,
                Created_at = now,
                Expires_at = now.AddHours(appSettings.JwtSettings.RefreshTokenHours),
                UserId=user.Id,  
                JwtToken = JwtToken

            };

            _context.AuthTokens.Add(JwtToken);
            _context.AuthTokens.Add(RefreshTokenEntity);

            _context.SaveChanges();
            return new JwtTokenResponse
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                refreshToken = refreshToken,
            };

        }
    }
}
