using MyRoadToMaster.Core.Models.Entities;

namespace MyRoadToMaster.Core.Interfaces.Repositories;

public interface ITagRepository : IRepository<Tag>
{
    Task<Tag?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Tag>> SearchByNameAsync(string query, int limit = 10, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Tag>> GetPopularAsync(int count = 20, CancellationToken cancellationToken = default);
    Task<Tag> GetOrCreateAsync(string name, CancellationToken cancellationToken = default);
}
