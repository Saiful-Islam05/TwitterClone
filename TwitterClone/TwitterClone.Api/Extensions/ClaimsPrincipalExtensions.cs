using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
namespace TwitterClone.Api.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        // Only call this inside [Authorize] actions - the token is guaranteed there.
        public static Guid GetUserId(this ClaimsPrincipal user)
        {
            var sub = user.FindFirstValue(JwtRegisteredClaimNames.Sub);
            return Guid.Parse(sub!);
        }
    }

}
