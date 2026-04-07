using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyRoadToMaster.Core.Interfaces.Repositories;
using MyRoadToMaster.Core.Interfaces.Services;
using MyRoadToMaster.Infrastructure.Data;
using MyRoadToMaster.Infrastructure.Data.Repositories;
using MyRoadToMaster.Infrastructure.Services;

namespace MyRoadToMaster.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Repositories
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IBlogPostRepository, BlogPostRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IFollowRepository, FollowRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<INominationRepository, NominationRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();

        // Services
        services.AddSingleton<IMarkdownService, MarkdownService>();
        services.AddScoped<IEmailService, GmailApiEmailService>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        services.AddScoped<ILoginCodeService, LoginCodeService>();

        return services;
    }
}
