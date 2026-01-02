using System.Net;
using System.Net.Mail;
using Application.Common.Interfaces;
using Infrastructure.Dtos;

namespace Infrastructure.Services;

public class EmailService(EmailSettings emailSettings) : IEmailService
{
    private readonly EmailSettings _emailSettings = emailSettings;
    
    public async Task SendEmailAsync(string to, string subject, string htmlMessage)
    {
        using var client = new SmtpClient();
        client.UseDefaultCredentials = false;
        client.Host = _emailSettings.SmtpHost;
        client.Port = _emailSettings.SmtpPort;
        client.Credentials = new NetworkCredential(_emailSettings.SmtpUser,  _emailSettings.SmtpPass);
        client.EnableSsl = false;
        using var message = new MailMessage();
        message.From = new MailAddress(_emailSettings.FromAddress, "No Reply");
        message.Subject = subject;
        message.Body = htmlMessage;
        message.IsBodyHtml = true;

        message.To.Add(to);

        await client.SendMailAsync(message);
    }
}