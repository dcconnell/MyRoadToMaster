using MyRoadToMaster.Core.Models.Entities;
using MyRoadToMaster.Core.Models.Enums;

namespace MyRoadToMaster.Core.Interfaces.Repositories;

public interface INominationRepository : IRepository<MasterNomination>
{
    Task<IReadOnlyList<MasterNomination>> GetActiveByCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MasterNomination>> GetActiveAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<int> GetVoteCountAsync(int nominationId, CancellationToken cancellationToken = default);
    Task<bool> HasUserVotedAsync(int nominationId, string userId, CancellationToken cancellationToken = default);
    Task<bool> HasActiveNominationAsync(string nomineeId, int categoryId, CancellationToken cancellationToken = default);
}
