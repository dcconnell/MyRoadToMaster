namespace MyRoadToMaster.Shared.DTOs;

public class NominationDto
{
    public int Id { get; set; }
    public string NomineeId { get; set; } = string.Empty;
    public string NomineeDisplayName { get; set; } = string.Empty;
    public string? NomineeAvatarUrl { get; set; }
    public string NominatorDisplayName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int VoteCount { get; set; }
    public bool HasCurrentUserVoted { get; set; }
    public DateTime CreatedAt { get; set; }
}
