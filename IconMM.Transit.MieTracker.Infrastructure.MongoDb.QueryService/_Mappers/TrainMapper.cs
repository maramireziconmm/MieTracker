using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Bson;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;

public static class TrainMapper
{
    public static TrainDto ToDto(this TrainEntity entity)
    {
        return new TrainDto
        {
            Id = ObjectId.TryParse(entity.Id, out var parsedId) ? parsedId : ObjectId.GenerateNewId(),
            ExternalId = entity.ExternalId,
            ExternalJourneyId = entity.ExternalJourneyId,
            Direction = entity.Direction.ToString(),
            TechnicalKey = entity.TechnicalKey,
            MieKey = entity.MieKey,
            StartAt = entity.StartAt.ToUniversalTime(),
            TechnicalStartAt = entity.TechnicalStartAt.ToUniversalTime(),
            EndAt = entity.EndAt.ToUniversalTime(),
            ExternalCurrentTrackId = entity.ExternalCurrentTrackId,
            IsScheduleForStabling = entity.IsScheduleForStabling,
            ControlType = entity.ControlType.ToString()
        };
    }

    public static TrainEntity ToDomain(this TrainDto dto)
    {
        return new TrainEntity
        {
            Id = dto.Id.ToString(),
            ExternalId = dto.ExternalId,
            ExternalJourneyId = dto.ExternalJourneyId,
            Direction = Enum.TryParse<Direction>(dto.Direction, true, out var dir) ? dir : Direction.Unknown,
            TechnicalKey = dto.TechnicalKey,
            MieKey = dto.MieKey,
            StartAt = dto.StartAt.ToLocalTime(),
            TechnicalStartAt = dto.TechnicalStartAt.ToLocalTime(),
            EndAt = dto.EndAt.ToLocalTime(),
            ExternalCurrentTrackId = dto.ExternalCurrentTrackId,
            IsScheduleForStabling = dto.IsScheduleForStabling,
            ControlType = Enum.TryParse<TrainControlType>(dto.ControlType, true, out var controlType)
                ? controlType
                : TrainControlType.Manual
        };
    }
}