using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Bson;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;

public static class MieMapper
{
    public static MieEntity ToDomain(this MieDto mongo)
    {
        return new MieEntity
        {
            Id = mongo.Id.ToString(),
            Denomination = mongo.Denomination,
            ExternalControlSystem = mongo.ExternalControlSystem,
            Settings = mongo.Settings.ToDictionary(
                kvp => Enum.TryParse<Setting>(kvp.Key, true, out var parsed) ? parsed : Setting.Unknown,
                kvp => kvp.Value
            ),
            IsActive = mongo.Status == "Enabled"
        };
    }

    public static MieDto ToDto(this MieEntity mie)
    {
        ObjectId parsedId;

        if (!ObjectId.TryParse(mie.Id, out parsedId)) parsedId = ObjectId.GenerateNewId();

        return new MieDto
        {
            //hacemos el mapeo de MieEntity a MongoMie
            Denomination = mie.Denomination,
            ExternalControlSystem = mie.ExternalControlSystem,
            Settings = mie.Settings.ToDictionary(
                kvp => kvp.Key.ToString(),
                kvp => kvp.Value
            ),
            Status = mie.IsActive ? "Enabled" : "Disabled",
            Id = parsedId
        };
    }
}