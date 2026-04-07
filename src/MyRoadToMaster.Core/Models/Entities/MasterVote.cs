namespace MyRoadToMaster.Core.Models.Entities;

public class MasterVote
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int NominationId { get; set; }
    public MasterNomination Nomination { get; set; } = null!;

    public string VoterId { get; set; } = string.Empty;
    public ApplicationUser Voter { get; set; } = null!;
}
