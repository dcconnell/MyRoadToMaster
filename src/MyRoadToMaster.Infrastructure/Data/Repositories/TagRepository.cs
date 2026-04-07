using Microsoft.EntityFrameworkCore;
using MyRoadToMaster.Core.Interfaces.Repositories;
using MyRoadToMaster.Core.Models.Entities;
using MyRoadToMaster.Shared.Helpers;
using MyRoadToMaster.Infrastructure.Data;

namespace MyRoadToMaster.Infrastructure.Data.Repositories;

public class TagRepository(AppDbContext context) : Repository<Tag>(context), ITagRepository
{
    public async Task<Tag?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
        => await Context.Tags.FirstOrDefaultAsync(t => t.Slug == slug, cancellationToken);

    public async Task<IReadOnlyList<Tag>> SearchByNameAsync(string query, int limit = 10, CancellationToken cancellationToken = default)
        => await Context.Tags
            .Where(t => t.Name.Contains(query))
            .OrderBy(t => t.Name)
            .Take(limit)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Tag>> GetPopularAsync(int count = 20, CancellationToken cancellationToken = default)
        => await Context.Tags
            .OrderByDescending(t => t.PostTags.Count)
            .Take(count)
            .ToListAsync(cancellationToken);

    public async Task<Tag> GetOrCreateAsync(string name, CancellationToken cancellationToken = default)
    {
        var slug = SlugHelper.GenerateSlug(name);
        var existing = await Context.Tags.FirstOrDefaultAsync(t => t.Slug == slug, cancellationToken);
        if (existing is not null)
            return existing;

        var tag = new Tag { Name = name.Trim(), Slug = slug };
        await Context.Tags.AddAsync(tag, cancellationToken);
        await Context.SaveChangesAsync(cancellationToken);
        return tag;
    }
}
