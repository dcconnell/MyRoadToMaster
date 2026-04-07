using Microsoft.AspNetCore.Identity;
using MyRoadToMaster.Core.Models.Enums;

namespace MyRoadToMaster.Core.Models.Entities;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public UserRole Role { get; set; } = UserRole.Novice;
    public DateTime JoinedDate { get; set; } = DateTime.UtcNow;

    public int? PrimaryCategoryId { get; set; }
    public Category? PrimaryCategory { get; set; }

    public ICollection<BlogPost> BlogPosts { get; set; } = [];
    public ICollection<Follow> Followers { get; set; } = [];
    public ICollection<Follow> Following { get; set; } = [];
    public ICollection<Notification> Notifications { get; set; } = [];
}
