using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Transversal.Utilities
{
    public class JwtAuthenticationManager : IJwtAuthenticationManager
    {
        private readonly string key = "`~!@#$%^&*()_+[{L30p0ld0Pr351d3n73]}|;:',<.>/?";
        private readonly JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
        private readonly byte[] tokenKey;

        public JwtAuthenticationManager()
        {
            tokenKey = Encoding.ASCII.GetBytes(key);
        }

        public string Authenticate(string userName, string password)
        {
            if (!Utilidades.Utilidades.ValidateUserAgaintsDomain(userName, password))
                return null;

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name, userName)
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(tokenKey),
                    SecurityAlgorithms.HmacSha256Signature)
            };
            
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public string ValidateToken(string token)
        {
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(tokenKey),
                ValidateIssuer = false,
                ValidateAudience = false
            };

            try
            {
                var claimsPrincipal = tokenHandler.ValidateToken(token, validationParameters, out var tokenSecure);
                return claimsPrincipal.Identity.Name;
            }
            catch
            {
                
            }

            return null;
        }
    }

    public interface IJwtAuthenticationManager
    {
        string Authenticate(string userName, string password);
    }
}
