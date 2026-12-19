using System.IdentityModel.Tokens.Jwt;
using LibraryHub.Application.DTOs.Auth;
using LibraryHub.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : LibraryControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // POST: api/auth/login
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request)
    {
        try
        {
            var response = await _authService
                .LoginAsync(request);

            return Ok(response);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    // POST: api/auth/change-password
    [HttpPost("change-password")]
    [Authorize(Policy = "AuthenticatedUser")]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequest request)
    {
        try
        {
            var userIdClaim = User
                .FindFirst(JwtRegisteredClaimNames.Sub)?
                .Value;

            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            await _authService.ChangePasswordAsync(
                userId,
                request);

            return Ok(new
            {
                success = true,
                message =
                    "Password changed successfully. " +
                    "Please log in again."
            });
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    // GET: api/auth/me
    [HttpGet("me")]
    [Authorize(Policy = "AuthenticatedUser")]
    public async Task<ActionResult<UserInfoDto>> Me()
    {
        try
        {
            var userIdClaim = User
                .FindFirst(JwtRegisteredClaimNames.Sub)?
                .Value;

            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            var user = await _authService
                .GetCurrentUserAsync(userId);

            return Ok(user);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}