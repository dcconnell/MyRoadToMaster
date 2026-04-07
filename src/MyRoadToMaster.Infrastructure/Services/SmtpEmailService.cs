using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MyRoadToMaster.Core.Interfaces.Services;

namespace MyRoadToMaster.Infrastructure.Services;

public class SmtpEmailService(IConfiguration configuration, ILogger<SmtpEmailService> logger) : IEmailService
{
    public async Task SendEmailAsync(string toEmail, string subject, string htmlContent, CancellationToken cancellationToken = default)
    {
        var host = configuration["Smtp:Host"];
        var portStr = configuration["Smtp:Port"];
        var username = configuration["Smtp:Username"];
        var password = configuration["Smtp:Password"];
        var fromEmail = configuration["Smtp:FromEmail"] ?? username;
        var fromName = configuration["Smtp:FromName"] ?? "MyRoadToMaster";

        if (string.IsNullOrEmpty(host) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            logger.LogWarning("SMTP not configured. Email to {Email} not sent. Subject: {Subject}", toEmail, subject);
            return;
        }

        var port = int.TryParse(portStr, out var p) ? p : 587;

        using var message = new MailMessage
        {
            From = new MailAddress(fromEmail!, fromName),
            Subject = subject,
            Body = htmlContent,
            IsBodyHtml = true
        };
        message.To.Add(new MailAddress(toEmail));

        using var client = new SmtpClient(host, port)
        {
            Credentials = new NetworkCredential(username, password),
            EnableSsl = true
        };

        try
        {
            await client.SendMailAsync(message, cancellationToken);
            logger.LogInformation("Email sent to {Email}. Subject: {Subject}", toEmail, subject);
        }
        catch (SmtpException ex)
        {
            logger.LogError(ex, "Failed to send email to {Email} via SMTP", toEmail);
        }
    }

    public async Task SendNewPostNotificationAsync(string toEmail, string authorName, string postTitle, string postUrl, CancellationToken cancellationToken = default)
    {
        var subject = $"New post from {authorName}: {postTitle}";
        var htmlContent = $"""
            <div style="font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;">
                <div style="background: linear-gradient(135deg, #003545, #008B8B); color: white; padding: 20px; border-radius: 8px 8px 0 0;">
                    <h1 style="margin: 0; font-size: 24px;">🌊 MyRoadToMaster</h1>
                </div>
                <div style="padding: 20px; background: #f8f9fa; border-radius: 0 0 8px 8px;">
                    <h2 style="color: #003545;">{authorName} published a new post!</h2>
                    <h3 style="color: #008B8B;">{postTitle}</h3>
                    <a href="{postUrl}" style="display: inline-block; background: #008B8B; color: white; padding: 12px 24px; border-radius: 6px; text-decoration: none; margin-top: 16px;">
                        Read Post →
                    </a>
                </div>
            </div>
            """;

        await SendEmailAsync(toEmail, subject, htmlContent, cancellationToken);
    }
}
