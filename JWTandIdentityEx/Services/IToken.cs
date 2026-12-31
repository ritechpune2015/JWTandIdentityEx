using JWTandIdentityEx.Models;

namespace JWTandIdentityEx.Services
{
    public interface IToken
    {
        string GenerateToken(AppUser rec);
    }
}
