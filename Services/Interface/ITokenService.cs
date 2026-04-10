using Microsoft.AspNetCore.Identity;

namespace FitStyle.Services.Interface
{
    public interface ITokenService
    {
        string CreateToken(IdentityUser user, IList<string> roles);
    }
}
