using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.AspNetCore.Identity;
using TaskFlowAI.Api.DTOs.Auth;
using TaskFlowAI.Api.Models;
using TaskFlowAI.Api.Services.Interfaces;

namespace TaskFlowAI.Api.Services;

public class AuthService : IAuthService
{
    private readonly IEmailSender _emailSender;
    private readonly UserManager<ApplicationUser> _userManager;

    private readonly IConfiguration _configuration;

public async Task<IdentityResult> ConfirmEmailAsync(
    string userId,
    string token)
{
    if (!Guid.TryParse(userId, out _))
    {
        return IdentityResult.Failed(
            new IdentityError
            {
                Description = "Invalid user ID."
            });
    }

    var user = await _userManager.FindByIdAsync(userId);

    if (user is null)
    {
        return IdentityResult.Failed(
            new IdentityError
            {
                Description = "User not found."
            });
    }

    string decodedToken;

    try
    {
        decodedToken = Encoding.UTF8.GetString(
            WebEncoders.Base64UrlDecode(token));
    }
    catch (FormatException)
    {
        return IdentityResult.Failed(
            new IdentityError
            {
                Description = "Invalid confirmation token."
            });
    }

    return await _userManager.ConfirmEmailAsync(user, decodedToken);
}

public AuthService(
    UserManager<ApplicationUser> userManager,
    IEmailSender emailSender,
    IConfiguration configuration)
{
    _userManager = userManager;
    _emailSender = emailSender;
    _configuration = configuration;
}

    public async Task<IdentityResult> RegisterAsync(RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            DisplayName = request.DisplayName,
            Email = request.Email,
            UserName = request.Email
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            return result;
        }
        
        var frontendUrl = _configuration["Frontend:BaseUrl"];

        if (string.IsNullOrWhiteSpace(frontendUrl))
        {
            throw new InvalidOperationException(
                "Frontend:BaseUrl is not configured.");
        }
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = WebEncoders.Base64UrlEncode(
        Encoding.UTF8.GetBytes(token));
        var confirmationLink =
        $"{frontendUrl}/confirm-email?userId={user.Id}&token={encodedToken}";

        await _emailSender.SendConfirmationEmailAsync(
            user.Email!,
            confirmationLink);

        return result;
    }
}