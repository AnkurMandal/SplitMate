using Microsoft.IdentityModel.JsonWebTokens;
using SplitMate.Api.Exceptions;

namespace SplitMate.Api.Services;

public interface ICurrentUser
{
    int Id { get; }
}

// Reads the user id from the JWT, after ASP.NET Core has already checked the token's signature and expiry.
public class JwtCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public int Id
    {
        get
        {
            var subject = httpContextAccessor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            return int.TryParse(subject, out var id)
                ? id
                : throw new UnauthorizedException("Please log in.");
        }
    }
}
