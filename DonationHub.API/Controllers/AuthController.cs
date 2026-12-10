using System.Security.Claims;
using Asp.Versioning;
using DonationHub.API.Extensions;
using DonationHub.Application.Features.Auth.DTOs;
using DonationHub.Application.Features.Auth.GetCurrentUser;
using DonationHub.Application.Features.Auth.Login;
using DonationHub.Application.Features.Auth.Logout;
using DonationHub.Application.Features.Auth.Refresh;
using DonationHub.Application.Features.Auth.Register;
using DonationHub.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DonationHub.API.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[EnableRateLimiting("auth")]
public class AuthController : ApiControllerBase
{
    private readonly IAuthService _authService;
    private readonly ISender _sender;

    public AuthController(IAuthService authService, ISender sender)
    {
        _authService = authService;
        _sender = sender;
    }

    [HttpPost("Register")]
    public async Task<IActionResult> RegisterAsync(RegistrationDTO userInfo)
    {
        var result = await _sender.Send(new RegisterCommand(userInfo));
        if (!result.IsSuccess)
            return ProblemFrom(result.Error);
        // return result.ToProblemDetails();
        return Ok();
    }

    [HttpPost("Login")]
    public async Task<IActionResult> LoginAsync(LoginDTO request)
    {
        var result = await _sender.Send(new LoginCommand(request));
        if (result.IsSuccess)
            return ProblemFrom(result.Error);
        // return result.ToProblemDetails();
        return Ok(result.Data);
        /* var result = await _authService.LoginAsync(request);
        return Ok(result); */
    }

    [HttpPost("Logout")]
    public async Task<IActionResult> LogoutAsync(string rawToken)
    {
        var result = await _sender.Send(new LogoutCommand(rawToken));
        if (!result.IsSuccess)
            return ProblemFrom(result.Error);
        // return result.ToProblemDetails();
        return Ok();
    }

    [HttpPost("Refresh")]
    public async Task<IActionResult> RefreshTokenAsync(string? refreshToken)
    {
        var result = await _sender.Send(new RefreshTokenCommand(refreshToken));
        if (!result.IsSuccess)
            return ProblemFrom(result.Error);
        // return result.ToProblemDetails();
        return Ok(result.Data);
    }

    [Authorize]
    [HttpGet("Me")]
    public async Task<IActionResult> MeAsync()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var result = await _sender.Send(new GetCurrentUserQuery(userId));
        if (!result.IsSuccess)
            return ProblemFrom(result.Error);
        // return result.ToProblemDetails();
        return Ok(result);

        /* var result = await _sender.Send(new GetCurrentUserQuery(userId));
        if (result is null)
            return BadRequest("Invalid User Id");
        return Ok(result); */
    }

}
