using JWTandIdentityEx.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Text;

namespace JWTandIdentityEx.Services
{
    public class TokenService : IToken
    {
        IConfiguration configuration;
        public TokenService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public string GenerateToken(AppUser rec)
        {
            var claims = new List<Claim>() {
             new Claim(JwtRegisteredClaimNames.Name,rec.FirstName),
             new Claim("UserID",rec.Id),
             new Claim(JwtRegisteredClaimNames.Email,rec.Email)
            };

            var issuer = configuration["JWT:issuer"];
            var auidence =configuration["JWT:audience"];
            var key =configuration["JWT:key"];
            var keybytes = Encoding.UTF8.GetBytes(key);
            var issuerkey = new SymmetricSecurityKey(keybytes);

            var cred = new SigningCredentials(issuerkey,SecurityAlgorithms.HmacSha512);

            var token= new JwtSecurityToken(
                issuer:issuer,
                audience:auidence,
                claims:claims,
                expires:DateTime.Now.AddMinutes(10),
                signingCredentials:cred
                );

            var jsth = new JwtSecurityTokenHandler();
            var tokenstr = jsth.WriteToken(token);

            return tokenstr;
        }
    }
}
