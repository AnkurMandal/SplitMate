using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SplitMate.Api.Entities;
using SplitMate.Api.Services;

namespace SplitMate.Tests.Api;

// IClassFixture starts the API once and shares it between the tests in this class.
public class ApiSecurityTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Theory]
    [InlineData("/api/groups")]
    [InlineData("/api/groups/1")]
    [InlineData("/api/groups/1/expenses")]
    [InlineData("/api/groups/1/balances")]
    [InlineData("/api/groups/1/settlements")]
    [InlineData("/api/groups/1/summary?year=2026&month=12")]
    [InlineData("/api/invitations")]
    public async Task Get_WithoutToken_Returns401(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("another-key-that-an-attacker-might-try", 60)] // wrong signature
    [InlineData(ApiFactory.Key, -60)]                          // expired an hour ago
    public async Task Get_WithBadToken_Returns401(string key, int expiryMinutes)
    {
        Assert.Equal(HttpStatusCode.Unauthorized, await GetSummaryStatus(key, expiryMinutes));
    }

    [Fact]
    public async Task Get_WithGoodToken_GetsPastTheTokenCheck()
    {
        // Month 13 is refused by validation, which only runs after the token was accepted.
        Assert.Equal(HttpStatusCode.BadRequest, await GetSummaryStatus(ApiFactory.Key, expiryMinutes: 60));
    }

    [Theory]
    [InlineData("", "asha@example.com", "long-enough")]
    [InlineData("Asha", "not-an-email", "long-enough")]
    [InlineData("Asha", "asha@example.com", "short")]
    public async Task Register_InvalidInput_Returns400(string name, string email, string password)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new { name, email, password });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<HttpStatusCode> GetSummaryStatus(string key, int expiryMinutes)
    {
        var tokenService = new TokenService(new JwtSettings
        {
            Key = key,
            Issuer = "SplitMate",
            Audience = "SplitMate.Web",
            ExpiryMinutes = expiryMinutes
        });
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/groups/1/summary?year=2026&month=13");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenService.CreateToken(new User { Id = 1 }).Token);

        return (await _client.SendAsync(request)).StatusCode;
    }
}
