using Microsoft.EntityFrameworkCore;
using MyRoadToMaster.Core.Interfaces.Repositories;
using MyRoadToMaster.Core.Models.Entities;
using MyRoadToMaster.Core.Models.Enums;
using MyRoadToMaster.Infrastructure.Data;

namespace MyRoadToMaster.Infrastructure.Data.Repositories;

public class BlogPostRepository(AppDbContext context) : Repository<BlogPost>(context), IBlogPostRepository
{
    public async Task<BlogPost?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
        => await Context.BlogPosts
            .Include(p => p.Author)
            .Include(p => p.Category)
            .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
            .FirstOrDefaultAsync(p => p.Slug == slug, cancellationToken);

    public async Task<IReadOnlyList<BlogPost>> GetByAuthorAsync(string authorId, PostStatus? status = null, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var query = Context.BlogPosts
            .Include(p => p.Category)
            .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
            .Where(p => p.AuthorId == authorId);

        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);

        return await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<BlogPost>> GetPublishedByCategoryAsync(int categoryId, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        => await Context.BlogPosts
            .Include(p => p.Author)
            .Include(p => p.Category)
            .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
            .Where(p => p.Status == PostStatus.Published && p.CategoryId == categoryId)
            .OrderByDescending(p => p.PublishedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BlogPost>> GetPublishedByTagAsync(string tagSlug, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        => await Context.BlogPosts
            .Include(p => p.Author)
            .Include(p => p.Category)
            .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
            .Where(p => p.Status == PostStatus.Published && p.PostTags.Any(pt => pt.Tag.Slug == tagSlug))
            .OrderByDescending(p => p.PublishedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BlogPost>> GetFeedForUserAsync(string userId, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var followedUserIds = await Context.Follows
            .Where(f => f.FollowerId == userId)
            .Select(f => f.FolloweeId)
            .ToListAsync(cancellationToken);

        return await Context.BlogPosts
            .Include(p => p.Author)
            .Include(p => p.Category)
            .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
            .Where(p => p.Status == PostStatus.Published && followedUserIds.Contains(p.AuthorId))
            .OrderByDescending(p => p.PublishedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<BlogPost>> GetLatestPublishedAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        => await Context.BlogPosts
            .Include(p => p.Author)
            .Include(p => p.Category)
            .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
            .Where(p => p.Status == PostStatus.Published)
            .OrderByDescending(p => p.PublishedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    public async Task<bool> SlugExistsAsync(string slug, int? excludePostId = null, CancellationToken cancellationToken = default)
    {
        var query = Context.BlogPosts.Where(p => p.Slug == slug);
        if (excludePostId.HasValue)
            query = query.Where(p => p.Id != excludePostId.Value);
        return await query.AnyAsync(cancellationToken);
    }
}
