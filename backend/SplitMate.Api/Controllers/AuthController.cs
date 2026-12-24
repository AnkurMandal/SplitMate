using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SplitMate.Api.Dtos;
using SplitMate.Api.Services;

namespace SplitMate.Api.Controllers;

// The only controller that works without a token.
[ApiController]
[AllowAnonymous]
[Route("api/auth")]
public class AuthController(AuthService authService) : ControllerBase
{
    /// <summary>Creates an account and returns a token, so the user is logged in straight away.</summary>
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var response = await authService.RegisterAsync(request);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    /// <summary>Checks the email and password and returns a token.</summary>
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request) =>
        await authService.LoginAsync(request);
}
