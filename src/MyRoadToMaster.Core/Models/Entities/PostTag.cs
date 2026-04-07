namespace MyRoadToMaster.Core.Models.Entities;

public class PostTag
{
    public int PostId { get; set; }
    public BlogPost Post { get; set; } = null!;

    public int TagId { get; set; }
    public Tag Tag { get; set; } = null!;
}
