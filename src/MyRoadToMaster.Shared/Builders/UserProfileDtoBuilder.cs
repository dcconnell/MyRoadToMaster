using MyRoadToMaster.Shared.DTOs;

namespace MyRoadToMaster.Shared.Builders;

public class UserProfileDtoBuilder
{
    private readonly UserProfileDto _dto = new();

    public UserProfileDtoBuilder WithId(string id) { _dto.Id = id; return this; }
    public UserProfileDtoBuilder WithDisplayName(string name) { _dto.DisplayName = name; return this; }
    public UserProfileDtoBuilder WithUserName(string userName) { _dto.UserName = userName; return this; }
    public UserProfileDtoBuilder WithBio(string bio) { _dto.Bio = bio; return this; }
    public UserProfileDtoBuilder WithAvatarUrl(string? url) { _dto.AvatarUrl = url; return this; }
    public UserProfileDtoBuilder WithRole(string role) { _dto.Role = role; return this; }
    public UserProfileDtoBuilder WithPrimaryCategory(string? category) { _dto.PrimaryCategory = category; return this; }
    public UserProfileDtoBuilder WithFollowerCount(int count) { _dto.FollowerCount = count; return this; }
    public UserProfileDtoBuilder WithFollowingCount(int count) { _dto.FollowingCount = count; return this; }
    public UserProfileDtoBuilder WithPostCount(int count) { _dto.PostCount = count; return this; }
    public UserProfileDtoBuilder WithJoinedDate(DateTime date) { _dto.JoinedDate = date; return this; }
    public UserProfileDtoBuilder WithIsFollowedByCurrentUser(bool isFollowed) { _dto.IsFollowedByCurrentUser = isFollowed; return this; }

    public UserProfileDto Build() => _dto;
}
