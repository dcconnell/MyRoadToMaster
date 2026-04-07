using Microsoft.EntityFrameworkCore;
using MyRoadToMaster.Core.Interfaces.Repositories;
using MyRoadToMaster.Core.Models.Entities;
using MyRoadToMaster.Infrastructure.Data;

namespace MyRoadToMaster.Infrastructure.Data.Repositories;

public class UserRepository(AppDbContext context) : IUserRepository
{
    public async Task<ApplicationUser?> GetByIdAsync(string userId, CancellationToken cancellationToken = default)
        => await context.Users
            .Include(u => u.PrimaryCategory)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

    public async Task<ApplicationUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
        => await context.Users
            .Include(u => u.PrimaryCategory)
            .FirstOrDefaultAsync(u => u.UserName == username, cancellationToken);

    public async Task<IReadOnlyList<ApplicationUser>> GetFollowersAsync(string userId, CancellationToken cancellationToken = default)
        => await context.Follows
            .Where(f => f.FolloweeId == userId)
            .Select(f => f.Follower)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ApplicationUser>> GetFollowingAsync(string userId, CancellationToken cancellationToken = default)
        => await context.Follows
            .Where(f => f.FollowerId == userId)
            .Select(f => f.Followee)
            .ToListAsync(cancellationToken);

    public async Task<int> GetFollowerCountAsync(string userId, CancellationToken cancellationToken = default)
        => await context.Follows.CountAsync(f => f.FolloweeId == userId, cancellationToken);

    public async Task<int> GetFollowingCountAsync(string userId, CancellationToken cancellationToken = default)
        => await context.Follows.CountAsync(f => f.FollowerId == userId, cancellationToken);

    public async Task UpdateAsync(ApplicationUser user, CancellationToken cancellationToken = default)
    {
        context.Users.Update(user);
        await context.SaveChangesAsync(cancellationToken);
    }
}
