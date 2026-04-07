using MyRoadToMaster.Core.Models.Entities;

namespace MyRoadToMaster.Core.Interfaces.Repositories;

public interface ICategoryRepository : IRepository<Category>
{
    Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
}
