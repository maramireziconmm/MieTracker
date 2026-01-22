using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Bson;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;

public static class TrainRouteMapper
{
    public static TrainRouteDto ToDto(this TrainRouteEntity entity)
    {
        return new TrainRouteDto
        {
            Id = ObjectId.TryParse(entity.Id, out var parsedId) ? parsedId : ObjectId.GenerateNewId(),
            ExternalId = entity.ExternalId,
            ExternalTrainId = entity.ExternalTrainId,
            ExternalControlPointId = entity.ExternalControlPointId,
            ExternalRouteTypeId = entity.ExternalRouteTypeId,
            Order = entity.Order,
            TechnicalKey = entity.TechnicalKey,
            TheoreticalArrival = entity.TheoreticalArrival.ToUniversalTime(),
            CurrentArrival = entity.CurrentArrival.ToUniversalTime(),
            TheoreticalDeparture = entity.TheoreticalDeparture.ToUniversalTime(),
            CurrentDeparture = entity.CurrentDeparture.ToUniversalTime(),
            TimeStopped = entity.TimeStopped,
            TimeNextStop = entity.TimeNextStop,
            ExternalTheoreticalArrivalTrackId = entity.ExternalTheoreticalArrivalTrackId,
            ExternalCurrentArrivalTrackId = entity.ExternalCurrentArrivalTrackId,
            ExternalTheoreticalDepartureTrackId = entity.ExternalTheoreticalDepartureTrackId,
            ExternalCurrentDepartureTrackId = entity.ExternalCurrentDepartureTrackId,
            HasEntered = entity.HasEntered,
            HasExited = entity.HasExited,
            ControlType = entity.ControlType.ToString(),
            TrainRouteType = entity.TrainRouteType.ToString()
        };
    }

    public static TrainRouteEntity ToDomain(this TrainRouteDto dto)
    {
        return new TrainRouteEntity
        {
            Id = dto.Id.ToString(),
            ExternalId = dto.ExternalId,
            ExternalTrainId = dto.ExternalTrainId,
            ExternalControlPointId = dto.ExternalControlPointId,
            ExternalRouteTypeId = dto.ExternalRouteTypeId,
            Order = dto.Order,
            TechnicalKey = dto.TechnicalKey,
            TheoreticalArrival = dto.TheoreticalArrival.ToLocalTime(),
            CurrentArrival = dto.CurrentArrival.ToLocalTime(),
            TheoreticalDeparture = dto.TheoreticalDeparture.ToLocalTime(),
            CurrentDeparture = dto.CurrentDeparture.ToLocalTime(),
            TimeStopped = dto.TimeStopped,
            TimeNextStop = dto.TimeNextStop,
            ExternalTheoreticalArrivalTrackId = dto.ExternalTheoreticalArrivalTrackId,
            ExternalCurrentArrivalTrackId = dto.ExternalCurrentArrivalTrackId,
            ExternalTheoreticalDepartureTrackId = dto.ExternalTheoreticalDepartureTrackId,
            ExternalCurrentDepartureTrackId = dto.ExternalCurrentDepartureTrackId,
            HasEntered = dto.HasEntered,
            HasExited = dto.HasExited,
            ControlType = Enum.TryParse<TrainControlType>(dto.ControlType, out var controlType)
                ? controlType
                : TrainControlType.Manual,
            TrainRouteType = Enum.TryParse<TrainRouteType>(dto.TrainRouteType, out var trainRouteType)
                ? trainRouteType
                : TrainRouteType.NonCommercial
        };
    }
}