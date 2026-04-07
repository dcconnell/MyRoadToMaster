using MyRoadToMaster.Core.Models.Entities;

namespace MyRoadToMaster.Core.Interfaces.Repositories;

public interface IUserRepository
{
    Task<ApplicationUser?> GetByIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<ApplicationUser?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ApplicationUser>> GetFollowersAsync(string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ApplicationUser>> GetFollowingAsync(string userId, CancellationToken cancellationToken = default);
    Task<int> GetFollowerCountAsync(string userId, CancellationToken cancellationToken = default);
    Task<int> GetFollowingCountAsync(string userId, CancellationToken cancellationToken = default);
    Task UpdateAsync(ApplicationUser user, CancellationToken cancellationToken = default);
}
