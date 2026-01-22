using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Bson;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;

public static class TempTrainMapper
{
    public static TempTrainDto ToDto(this TempTrainEntity entity)
    {
        var id = ObjectId.TryParse(entity.Id, out var parsedId)
            ? parsedId
            : ObjectId.GenerateNewId();

        return new TempTrainDto
        {
            Id = id,
            OriginalDirection = (int)entity.OriginalDirection,
            TmpDirection = (int)entity.TempDirection,
            TechnicalKey = entity.TechnicalKey,
            ExternalJourneyId = entity.ExternalJourneyId,
            TrackNemonic = entity.TrackNemonic,
            ControlPointMieNemonic = entity.ControlPointMieNemonic
        };
    }

    public static TempTrainEntity ToEntity(this TempTrainDto dto)
    {
        return new TempTrainEntity
        {
            Id = dto.Id == ObjectId.Empty ? string.Empty : dto.Id.ToString(),
            OriginalDirection = (Direction)dto.OriginalDirection,
            TempDirection = (Direction)dto.TmpDirection,
            TechnicalKey = dto.TechnicalKey,
            ExternalJourneyId = dto.ExternalJourneyId,
            TrackNemonic = dto.TrackNemonic,
            ControlPointMieNemonic = dto.ControlPointMieNemonic
        };
    }
}