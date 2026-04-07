using Microsoft.EntityFrameworkCore;
using MyRoadToMaster.Core.Interfaces.Repositories;
using MyRoadToMaster.Core.Models.Entities;
using MyRoadToMaster.Core.Models.Enums;
using MyRoadToMaster.Infrastructure.Data;

namespace MyRoadToMaster.Infrastructure.Data.Repositories;

public class NominationRepository(AppDbContext context) : Repository<MasterNomination>(context), INominationRepository
{
    public async Task<IReadOnlyList<MasterNomination>> GetActiveByCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
        => await Context.MasterNominations
            .Include(n => n.Nominee)
            .Include(n => n.Nominator)
            .Include(n => n.Category)
            .Include(n => n.Votes)
            .Where(n => n.CategoryId == categoryId && n.Status == NominationStatus.Pending)
            .OrderByDescending(n => n.Votes.Count)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MasterNomination>> GetActiveAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        => await Context.MasterNominations
            .Include(n => n.Nominee)
            .Include(n => n.Nominator)
            .Include(n => n.Category)
            .Include(n => n.Votes)
            .Where(n => n.Status == NominationStatus.Pending)
            .OrderByDescending(n => n.Votes.Count)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    public async Task<int> GetVoteCountAsync(int nominationId, CancellationToken cancellationToken = default)
        => await Context.MasterVotes.CountAsync(v => v.NominationId == nominationId, cancellationToken);

    public async Task<bool> HasUserVotedAsync(int nominationId, string userId, CancellationToken cancellationToken = default)
        => await Context.MasterVotes.AnyAsync(v => v.NominationId == nominationId && v.VoterId == userId, cancellationToken);

    public async Task<bool> HasActiveNominationAsync(string nomineeId, int categoryId, CancellationToken cancellationToken = default)
        => await Context.MasterNominations.AnyAsync(
            n => n.NomineeId == nomineeId && n.CategoryId == categoryId && n.Status == NominationStatus.Pending,
            cancellationToken);
}
