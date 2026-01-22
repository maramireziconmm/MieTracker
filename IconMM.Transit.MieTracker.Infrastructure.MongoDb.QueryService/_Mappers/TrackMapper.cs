using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Bson;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;

public static class TrackMapper
{
    public static TrackDto ToDto(this TrackEntity entity)
    {
        ObjectId parsedId;

        if (!ObjectId.TryParse(entity.Id, out parsedId)) parsedId = ObjectId.GenerateNewId();

        return new TrackDto
        {
            Id = parsedId,
            ExternalId = entity.ExternalId,
            Denomination = entity.Denomination,
            ExternalSystemId = entity.ExternalSystemId,
            IsEnabled = entity.IsEnabled,
            TrackType = entity.TrackType.ToString(),
            Direction = entity.Direction.ToString(),
            ExternalControlPointId = entity.ExternalControlPointId,
            TrackPosition = entity.TrackPosition,
            DefinedDuration = entity.DefinedDuration,
            SecurityTime = entity.SecurityTime
        };
    }

    public static TrackEntity ToDomain(this TrackDto dto)
    {
        return new TrackEntity
        {
            Id = dto.Id.ToString(),
            ExternalId = dto.ExternalId,
            Denomination = dto.Denomination,
            ExternalSystemId = dto.ExternalSystemId,
            IsEnabled = dto.IsEnabled,
            TrackType = Enum.TryParse<TrackType>(dto.TrackType, true, out var parsed)
                ? parsed
                : TrackType.Unknown,
            Direction = Enum.TryParse<Direction>(dto.Direction, true, out var dir)
                ? dir
                : Direction.Unknown,
            ExternalControlPointId = dto.ExternalControlPointId,
            TrackPosition = dto.TrackPosition,
            DefinedDuration = dto.DefinedDuration,
            SecurityTime = dto.SecurityTime
        };
    }
}