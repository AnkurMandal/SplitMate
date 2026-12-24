using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using SplitMate.Api.Dtos;
using SplitMate.Api.Entities;
using SplitMate.Api.Exceptions;
using SplitMate.Api.Services;
using SplitMate.Tests.Fakes;

namespace SplitMate.Tests.Services;

public class AuthServiceTests
{
    private const string Password = "correct-password";

    private readonly FakeUserRepository _users = new();
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        var settings = new JwtSettings
        {
            Key = "a-key-that-is-only-used-in-these-tests",
            Issuer = "SplitMate",
            Audience = "SplitMate.Web",
            ExpiryMinutes = 60
        };
        _authService = new AuthService(_users, new PasswordHasher<User>(), new TokenService(settings));
    }

    [Fact]
    public async Task Register_StoresHashInsteadOfPassword()
    {
        await Register("asha@example.com");

        var user = Assert.Single(_users.Items);
        Assert.NotEmpty(user.PasswordHash);
        Assert.DoesNotContain(Password, user.PasswordHash);
    }

    [Fact]
    public async Task Register_SameEmailInOtherCase_IsRefused()
    {
        await Register("asha@example.com");

        await Assert.ThrowsAsync<ConflictException>(() => Register("ASHA@Example.com"));
    }

    [Fact]
    public async Task Login_CorrectPassword_ReturnsTokenForThatUser()
    {
        await Register("asha@example.com");
        await Register("ravi@example.com");

        var response = await Login("Ravi@example.com", Password);

        var token = new JsonWebToken(response.Token);
        Assert.Equal("2", token.Subject);
        Assert.True(token.ValidTo > DateTime.UtcNow);
    }

    [Fact]
    public async Task Login_WrongPasswordAndUnknownEmail_GiveTheSameError()
    {
        await Register("asha@example.com");

        var wrongPassword = await Assert.ThrowsAsync<UnauthorizedException>(() => Login("asha@example.com", "wrong-password"));
        var unknownEmail = await Assert.ThrowsAsync<UnauthorizedException>(() => Login("nobody@example.com", Password));

        Assert.Equal(wrongPassword.Message, unknownEmail.Message);
    }

    private Task<AuthResponse> Register(string email) =>
        _authService.RegisterAsync(new RegisterRequest { Name = "Test", Email = email, Password = Password });

    private Task<AuthResponse> Login(string email, string password) =>
        _authService.LoginAsync(new LoginRequest { Email = email, Password = password });
}
