using Microsoft.EntityFrameworkCore;
using MyRoadToMaster.Core.Interfaces.Repositories;
using MyRoadToMaster.Core.Models.Entities;
using MyRoadToMaster.Infrastructure.Data;

namespace MyRoadToMaster.Infrastructure.Data.Repositories;

public class NotificationRepository(AppDbContext context) : Repository<Notification>(context), INotificationRepository
{
    public async Task<IReadOnlyList<Notification>> GetForUserAsync(string userId, bool unreadOnly = false, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var query = Context.Notifications.Where(n => n.UserId == userId);

        if (unreadOnly)
            query = query.Where(n => !n.IsRead);

        return await query
            .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetUnreadCountAsync(string userId, CancellationToken cancellationToken = default)
        => await Context.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead, cancellationToken);

    public async Task MarkAsReadAsync(int notificationId, CancellationToken cancellationToken = default)
    {
        await Context.Notifications
            .Where(n => n.Id == notificationId)
            .ExecuteUpdateAsync(n => n.SetProperty(x => x.IsRead, true), cancellationToken);
    }

    public async Task MarkAllAsReadAsync(string userId, CancellationToken cancellationToken = default)
    {
        await Context.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ExecuteUpdateAsync(n => n.SetProperty(x => x.IsRead, true), cancellationToken);
    }
}
