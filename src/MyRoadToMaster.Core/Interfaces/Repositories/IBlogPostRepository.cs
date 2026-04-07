using MyRoadToMaster.Core.Models.Entities;
using MyRoadToMaster.Core.Models.Enums;

namespace MyRoadToMaster.Core.Interfaces.Repositories;

public interface IBlogPostRepository : IRepository<BlogPost>
{
    Task<BlogPost?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BlogPost>> GetByAuthorAsync(string authorId, PostStatus? status = null, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BlogPost>> GetPublishedByCategoryAsync(int categoryId, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BlogPost>> GetPublishedByTagAsync(string tagSlug, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BlogPost>> GetFeedForUserAsync(string userId, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BlogPost>> GetLatestPublishedAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<bool> SlugExistsAsync(string slug, int? excludePostId = null, CancellationToken cancellationToken = default);
}
