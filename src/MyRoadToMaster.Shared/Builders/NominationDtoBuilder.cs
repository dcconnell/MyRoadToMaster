using MyRoadToMaster.Shared.DTOs;

namespace MyRoadToMaster.Shared.Builders;

public class NominationDtoBuilder
{
    private readonly NominationDto _dto = new();

    public NominationDtoBuilder WithId(int id) { _dto.Id = id; return this; }
    public NominationDtoBuilder WithNominee(string id, string displayName, string? avatarUrl)
    {
        _dto.NomineeId = id;
        _dto.NomineeDisplayName = displayName;
        _dto.NomineeAvatarUrl = avatarUrl;
        return this;
    }
    public NominationDtoBuilder WithNominatorDisplayName(string name) { _dto.NominatorDisplayName = name; return this; }
    public NominationDtoBuilder WithReason(string reason) { _dto.Reason = reason; return this; }
    public NominationDtoBuilder WithCategoryName(string category) { _dto.CategoryName = category; return this; }
    public NominationDtoBuilder WithStatus(string status) { _dto.Status = status; return this; }
    public NominationDtoBuilder WithVoteCount(int count) { _dto.VoteCount = count; return this; }
    public NominationDtoBuilder WithHasCurrentUserVoted(bool voted) { _dto.HasCurrentUserVoted = voted; return this; }
    public NominationDtoBuilder WithCreatedAt(DateTime date) { _dto.CreatedAt = date; return this; }

    public NominationDto Build() => _dto;
}
