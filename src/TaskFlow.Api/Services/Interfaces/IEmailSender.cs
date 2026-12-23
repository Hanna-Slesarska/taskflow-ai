namespace TaskFlowAI.Api.Services.Interfaces;

public interface IEmailSender
{
    Task SendConfirmationEmailAsync(
        string email,
        string confirmationLink);
}