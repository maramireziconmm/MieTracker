using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Bson;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;

public static class ControlPointMapper
{
    public static ControlPointDto ToDto(this ControlPointEntity entity)
    {
        ObjectId parsedId;
        if (!ObjectId.TryParse(entity.Id, out parsedId)) parsedId = ObjectId.GenerateNewId();

        return new ControlPointDto
        {
            Id = parsedId,
            Denomination = entity.Denomination,
            ExternalId = entity.ExternalId,
            Nemonic = entity.Nemonic,
            MieNemonic = entity.MieNemonic,
            MieNemonicsExternalSystem = entity.MieNemonicsExternalSystem
        };
    }

    public static ControlPointEntity ToDomain(this ControlPointDto dto)
    {
        return new ControlPointEntity
        {
            Id = dto.Id.ToString(),
            Denomination = dto.Denomination,
            ExternalId = dto.ExternalId,
            Nemonic = dto.Nemonic,
            MieNemonic = dto.MieNemonic,
            MieNemonicsExternalSystem = dto.MieNemonicsExternalSystem
        };
    }
}