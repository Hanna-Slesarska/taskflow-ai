using Microsoft.AspNetCore.Identity;
using TaskFlowAI.Api.DTOs.Auth;

namespace TaskFlowAI.Api.Services.Interfaces;

public interface IAuthService
{
    Task<IdentityResult> RegisterAsync(RegisterRequest request);
    Task<IdentityResult> ConfirmEmailAsync(string userId, string token);
}