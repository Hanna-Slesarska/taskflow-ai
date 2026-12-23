using Microsoft.AspNetCore.Identity;

namespace TaskFlowAI.Api.Models;

public class ApplicationUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = string.Empty;
}