using System.Net.Mail;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using MyRoadToMaster.Core.Interfaces.Services;

namespace MyRoadToMaster.Infrastructure.Services;

public class GmailApiEmailService(IConfiguration configuration, ILogger<GmailApiEmailService> logger) : IEmailService
{
    public async Task SendEmailAsync(string toEmail, string subject, string htmlContent, CancellationToken cancellationToken = default)
    {
        var clientId = configuration["Gmail:ClientId"];
        var clientSecret = configuration["Gmail:ClientSecret"];
        var refreshToken = configuration["Gmail:RefreshToken"];
        var fromEmail = configuration["Gmail:FromEmail"] ?? "info@myroadtomaster.com";
        var fromName = configuration["Gmail:FromName"] ?? "MyRoadToMaster";

        if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret) || string.IsNullOrEmpty(refreshToken))
        {
            logger.LogWarning("Gmail API not configured. Email to {Email} not sent. Subject: {Subject}", toEmail, subject);
            return;
        }

        try
        {
            var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
            {
                ClientSecrets = new ClientSecrets
                {
                    ClientId = clientId,
                    ClientSecret = clientSecret
                },
                Scopes = [GmailService.Scope.GmailSend]
            });

            var credential = new UserCredential(flow, "user", new TokenResponse
            {
                RefreshToken = refreshToken
            });

            // Force a token refresh to ensure we have a valid access token
            await credential.RefreshTokenAsync(cancellationToken);

            using var service = new GmailService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "MyRoadToMaster"
            });

            var mimeMessage = new MimeMessage();
            mimeMessage.From.Add(new MailboxAddress(fromName, fromEmail));
            mimeMessage.To.Add(new MailboxAddress("", toEmail));
            mimeMessage.Subject = subject;

            var bodyBuilder = new BodyBuilder { HtmlBody = htmlContent };
            mimeMessage.Body = bodyBuilder.ToMessageBody();

            using var stream = new MemoryStream();
            await mimeMessage.WriteToAsync(stream, cancellationToken);
            var rawMessage = Convert.ToBase64String(stream.ToArray())
                .Replace('+', '-')
                .Replace('/', '_')
                .Replace("=", "");

            var gmailMessage = new Message { Raw = rawMessage };
            await service.Users.Messages.Send(gmailMessage, "me").ExecuteAsync(cancellationToken);

            logger.LogInformation("Email sent to {Email} via Gmail API. Subject: {Subject}", toEmail, subject);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send email to {Email} via Gmail API", toEmail);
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
