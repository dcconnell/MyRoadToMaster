using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MyRoadToMaster.Core.Interfaces.Services;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace MyRoadToMaster.Infrastructure.Services;

public class SendGridEmailService(IConfiguration configuration, ILogger<SendGridEmailService> logger) : IEmailService
{
    public async Task SendEmailAsync(string toEmail, string subject, string htmlContent, CancellationToken cancellationToken = default)
    {
        var apiKey = configuration["SendGrid:ApiKey"];
        if (string.IsNullOrEmpty(apiKey))
        {
            logger.LogWarning("SendGrid API key not configured. Email not sent to {Email}", toEmail);
            return;
        }

        var client = new SendGridClient(apiKey);
        var from = new EmailAddress(
            configuration["SendGrid:FromEmail"] ?? "noreply@myroadtomaster.com",
            configuration["SendGrid:FromName"] ?? "MyRoadToMaster");
        var to = new EmailAddress(toEmail);
        var msg = MailHelper.CreateSingleEmail(from, to, subject, null, htmlContent);

        var response = await client.SendEmailAsync(msg, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("Failed to send email to {Email}. Status: {StatusCode}", toEmail, response.StatusCode);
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
