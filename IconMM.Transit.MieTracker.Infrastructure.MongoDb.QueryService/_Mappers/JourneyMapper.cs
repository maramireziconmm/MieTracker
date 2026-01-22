using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Bson;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;

public static class JourneyMapper
{
    public static JourneyEntity ToDomain(this JourneyDto dto)
    {
        return new JourneyEntity
        {
            Id = dto.Id.ToString(),
            ExternalId = dto.ExternalId,
            Denomination = dto.Denomination,
            CurrentVa = dto.CurrentVa,
            JourneyTypeId = (JourneyType)dto.JourneyTypeId,
            LineNemonic = dto.LineNemonic,
            VaNemonic = dto.VaNemonic
        };
    }

    public static JourneyDto ToDto(this JourneyEntity entity)
    {
        ObjectId parsedId;

        if (!ObjectId.TryParse(entity.Id, out parsedId)) parsedId = ObjectId.GenerateNewId();

        return new JourneyDto
        {
            Id = parsedId,
            ExternalId = entity.ExternalId,
            Denomination = entity.Denomination,
            CurrentVa = entity.CurrentVa,
            JourneyTypeId = (int)entity.JourneyTypeId,
            LineNemonic = entity.LineNemonic,
            VaNemonic = entity.VaNemonic
        };
    }
}