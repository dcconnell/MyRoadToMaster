namespace MyRoadToMaster.Core.Models.Entities;

public class Follow
{
    public int Id { get; set; }
    public string FollowerId { get; set; } = string.Empty;
    public ApplicationUser Follower { get; set; } = null!;

    public string FolloweeId { get; set; } = string.Empty;
    public ApplicationUser Followee { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
