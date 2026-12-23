using TaskFlowAI.Api.Services.Interfaces;

namespace TaskFlowAI.Api.Services;

public class DevelopmentEmailSender : IEmailSender
{
    private readonly ILogger<DevelopmentEmailSender> _logger;

    public DevelopmentEmailSender(
        ILogger<DevelopmentEmailSender> logger)
    {
        _logger = logger;
    }

    public Task SendConfirmationEmailAsync(
        string email,
        string confirmationLink)
    {
        _logger.LogInformation(
            "Email confirmation link for {Email}: {Link}",
            email,
            confirmationLink);

        return Task.CompletedTask;
    }
}