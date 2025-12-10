using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using TalentoPlus.Domain.Interfaces;

namespace TalentoPlus.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendWelcomeEmailAsync(string toEmail, string employeeName)
    {
        var subject = "Bienvenido a TalentoPlus S.A.S.";
        var body = $@"
            <html>
            <body style='font-family: Arial, sans-serif;'>
                <h2>¡Bienvenido a TalentoPlus S.A.S.!</h2>
                <p>Estimado/a <strong>{employeeName}</strong>,</p>
                <p>Su registro ha sido completado exitosamente en nuestro sistema de gestión de empleados.</p>
                <p>Ahora puede autenticarse en la plataforma utilizando sus credenciales.</p>
                <p>Si tiene alguna pregunta, no dude en contactar al departamento de Recursos Humanos.</p>
                <br/>
                <p>Saludos cordiales,</p>
                <p><strong>Equipo de TalentoPlus S.A.S.</strong></p>
            </body>
            </html>
        ";

        await SendEmailAsync(toEmail, subject, body);
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        var smtpHost = _configuration["Smtp:Host"];
        var smtpPort = int.Parse(_configuration["Smtp:Port"] ?? "587");
        var smtpUsername = _configuration["Smtp:Username"];
        var smtpPassword = _configuration["Smtp:Password"];
        var fromEmail = _configuration["Smtp:FromEmail"];

        if (string.IsNullOrEmpty(smtpHost) || string.IsNullOrEmpty(smtpUsername) || 
            string.IsNullOrEmpty(smtpPassword) || string.IsNullOrEmpty(fromEmail))
        {
            throw new InvalidOperationException("SMTP configuration is missing. Please configure Smtp settings in appsettings.json or environment variables.");
        }

        using var smtpClient = new SmtpClient(smtpHost, smtpPort);
        smtpClient.EnableSsl = true;
        smtpClient.Credentials = new NetworkCredential(smtpUsername, smtpPassword);

        var mailMessage = new MailMessage
        {
            From = new MailAddress(fromEmail, "TalentoPlus S.A.S."),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };
        mailMessage.To.Add(toEmail);

        await smtpClient.SendMailAsync(mailMessage);
    }
}
