using Microsoft.AspNetCore.Mvc;
using TaskFlowAI.Api.DTOs.Auth;
using TaskFlowAI.Api.Services.Interfaces;

namespace TaskFlowAI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }
    [HttpPost("register")]
public async Task<IActionResult> Register(
    RegisterRequest request)
{
    var result = await _authService.RegisterAsync(request);

    if (!result.Succeeded)
    {
        return BadRequest(result.Errors);
    }

    return Ok(new
    {
        Message = "Registration successful. Please check your email to confirm your account."
    });
}

[HttpGet("confirm-email")]
public async Task<IActionResult> ConfirmEmail(
    [FromQuery] string userId,
    [FromQuery] string token)
{
    var result = await _authService.ConfirmEmailAsync(
        userId,
        token);

    if (!result.Succeeded)
    {
        return BadRequest(result.Errors);
    }

    return Ok(new
    {
        Message = "Email confirmed successfully. You can now log in."
    });
}

}
