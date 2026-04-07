namespace MyRoadToMaster.Core.Models.Entities;

public class PostImage
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public int PostId { get; set; }
    public BlogPost Post { get; set; } = null!;
}
