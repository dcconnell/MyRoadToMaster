using MyRoadToMaster.Shared.DTOs;

namespace MyRoadToMaster.Shared.Builders;

public class NotificationDtoBuilder
{
    private readonly NotificationDto _dto = new();

    public NotificationDtoBuilder WithId(int id) { _dto.Id = id; return this; }
    public NotificationDtoBuilder WithType(string type) { _dto.Type = type; return this; }
    public NotificationDtoBuilder WithMessage(string message) { _dto.Message = message; return this; }
    public NotificationDtoBuilder WithIsRead(bool isRead) { _dto.IsRead = isRead; return this; }
    public NotificationDtoBuilder WithRelatedEntityId(string? id) { _dto.RelatedEntityId = id; return this; }
    public NotificationDtoBuilder WithCreatedAt(DateTime date) { _dto.CreatedAt = date; return this; }

    public NotificationDto Build() => _dto;
}
