namespace MyRoadToMaster.Core.Interfaces.Services;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string htmlContent, CancellationToken cancellationToken = default);
    Task SendNewPostNotificationAsync(string toEmail, string authorName, string postTitle, string postUrl, CancellationToken cancellationToken = default);
}
