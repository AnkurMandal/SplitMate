using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace SplitMate.Api.Services;

// Filled from the "Jwt" section of the configuration. Key is secret, so it comes from user-secrets, not appsettings.
public class JwtSettings
{
    public string Key { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public int ExpiryMinutes { get; init; }

    public SymmetricSecurityKey GetSigningKey() => new(Encoding.UTF8.GetBytes(Key));
}
