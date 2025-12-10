namespace TalentoPlus.Domain.Interfaces;

public interface IEmailService
{
    Task SendWelcomeEmailAsync(string toEmail, string employeeName);
    Task SendEmailAsync(string toEmail, string subject, string body);
}
