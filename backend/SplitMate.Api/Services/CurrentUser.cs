using SplitMate.Api.Exceptions;

namespace SplitMate.Api.Services;

public interface ICurrentUser
{
    int Id { get; }
}

// TEMPORARY (Phase 2 only): trusts the X-User-Id header, so anyone can pretend to be any user.
// Phase 3 replaces this with the user id from a signed JWT. Nothing else needs to change.
public class HeaderCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public const string HeaderName = "X-User-Id";

    public int Id
    {
        get
        {
            var header = httpContextAccessor.HttpContext?.Request.Headers[HeaderName].ToString();
            return int.TryParse(header, out var id)
                ? id
                : throw new UnauthorizedException($"Send your user id in the {HeaderName} header.");
        }
    }
}
