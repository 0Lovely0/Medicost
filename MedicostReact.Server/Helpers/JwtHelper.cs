using MedicostReact.Server.Helpers;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MedicostReact.Server.Helpers
{
    public class JwtHelper
    {
        private readonly IConfiguration _configuration;
        private readonly string _jwtKey;
        private readonly string _issuer;
        private readonly string _audience;

        public JwtHelper(IConfiguration configuration)
        {
            _configuration = configuration;

            // ✅ Startup mein hi validate karo — baad mein crash nahi hoga
            _jwtKey = configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key missing.");
            _issuer = configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer missing.");
            _audience = configuration["Jwt:Audience"] ?? throw new InvalidOperationException("Jwt:Audience missing.");
        }

        // ✅ Client token — duplicates hataaye, constants use kiye
        public string GenerateClientToken(
            int clientId,
            string email,
            string role,
            int? hospitalId = null)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub,   clientId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString()), // unique token ID

                // ✅ ClaimsHelper constants se match
                new Claim(ClaimsHelper.ClientIdClaim,    clientId.ToString()),
                new Claim(ClaimsHelper.ClientEmailClaim, email),
                new Claim(ClaimsHelper.ClientRoleClaim,  role),
                new Claim(ClaimTypes.Role,               role), // [Authorize(Roles="...")] ke liye
            };

            if (hospitalId.HasValue)
                claims.Add(new Claim(ClaimsHelper.HospitalIdClaim, hospitalId.Value.ToString()));

            // ✅ Access token — short lived
            return BuildToken(claims, expireMinutes: 60);
        }

        // ✅ Admin token
        public string GenerateAdminToken(string username, string adminType)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
               // new Claim(ClaimTypes.Role,             adminType),
                new Claim("role", adminType),
                new Claim("admin_username",            username),
                new Claim("admin_type",                adminType),
            };

            return BuildToken(claims, expireMinutes: 30); // Admin token aur bhi short
        }

        // ✅ Refresh Token — simple secure random string
        public string GenerateRefreshToken()
        {
            var bytes = new byte[64];
            System.Security.Cryptography.RandomNumberGenerator.Fill(bytes);
            return Convert.ToBase64String(bytes);
        }

        // ✅ Private builder — expiry flexible
        private string BuildToken(List<Claim> claims, int expireMinutes)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(expireMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}