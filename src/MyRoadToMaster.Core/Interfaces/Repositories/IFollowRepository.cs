using MyRoadToMaster.Core.Models.Entities;

namespace MyRoadToMaster.Core.Interfaces.Repositories;

public interface IFollowRepository : IRepository<Follow>
{
    Task<bool> IsFollowingAsync(string followerId, string followeeId, CancellationToken cancellationToken = default);
    Task<Follow?> GetFollowAsync(string followerId, string followeeId, CancellationToken cancellationToken = default);
}
