using MyRoadToMaster.Core.Models.Enums;

namespace MyRoadToMaster.Core.Models.Entities;

public class MasterNomination
{
    public int Id { get; set; }
    public string Reason { get; set; } = string.Empty;
    public NominationStatus Status { get; set; } = NominationStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string NomineeId { get; set; } = string.Empty;
    public ApplicationUser Nominee { get; set; } = null!;

    public string NominatorId { get; set; } = string.Empty;
    public ApplicationUser Nominator { get; set; } = null!;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public ICollection<MasterVote> Votes { get; set; } = [];
}
