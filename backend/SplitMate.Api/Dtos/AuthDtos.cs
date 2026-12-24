using System.ComponentModel.DataAnnotations;

namespace SplitMate.Api.Dtos;

public class RegisterRequest
{
    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 8)]
    public string Password { get; init; } = string.Empty;
}

public class LoginRequest
{
    [Required, StringLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Password { get; init; } = string.Empty;
}

public record AuthResponse(string Token, DateTime ExpiresAt, int UserId, string Name, string Email);
