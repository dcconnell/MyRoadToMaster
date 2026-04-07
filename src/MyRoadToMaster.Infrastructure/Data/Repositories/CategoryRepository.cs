using Microsoft.EntityFrameworkCore;
using MyRoadToMaster.Core.Interfaces.Repositories;
using MyRoadToMaster.Core.Models.Entities;
using MyRoadToMaster.Infrastructure.Data;

namespace MyRoadToMaster.Infrastructure.Data.Repositories;

public class CategoryRepository(AppDbContext context) : Repository<Category>(context), ICategoryRepository
{
    public async Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
        => await Context.Categories.FirstOrDefaultAsync(c => c.Slug == slug, cancellationToken);
}
