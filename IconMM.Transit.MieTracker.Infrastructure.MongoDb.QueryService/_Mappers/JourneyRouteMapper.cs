using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Bson;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;

public static class JourneyRouteMapper
{
    public static JourneyRouteDto ToDto(this JourneyRouteEntity entity)
    {
        ObjectId parsedId;

        if (!ObjectId.TryParse(entity.Id, out parsedId)) parsedId = ObjectId.GenerateNewId();

        return new JourneyRouteDto
        {
            Id = parsedId,
            Direction = entity.Direction.ToString(),
            ExternalControlPointId = entity.ExternalControlPointId,
            ExternalId = entity.ExternalId,
            ExternalJourneyId = entity.ExternalJourneyId,
            TourType = entity.TourType.ToString(),
            Order = entity.Order,
            TimeNextStop = entity.TimeNextStop,
            TimeStopped = entity.TimeStopped,
            RegulationOffset = entity.RegulationOffset
        };
    }

    public static JourneyRouteEntity ToDomain(this JourneyRouteDto dto)
    {
        return new JourneyRouteEntity
        {
            Id = dto.Id.ToString(),
            Direction = Enum.TryParse<Direction>(dto.Direction, true, out var dir)
                ? dir
                : Direction.Unknown,
            ExternalControlPointId = dto.ExternalControlPointId,
            ExternalId = dto.ExternalId,
            ExternalJourneyId = dto.ExternalJourneyId,
            TourType = Enum.TryParse<JourneyTourType>(dto.TourType, true, out var tourType)
                ? tourType
                : JourneyTourType.Unknown,
            Order = dto.Order,
            TimeNextStop = dto.TimeNextStop,
            TimeStopped = dto.TimeStopped,
            RegulationOffset = dto.RegulationOffset
        };
    }
}