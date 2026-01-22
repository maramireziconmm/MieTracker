using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;

public class GarageLockInDto
{
    [BsonId] [BsonElement("_id")] public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

    [BsonElement("direction")]
    [BsonRepresentation(BsonType.Int32)]
    public int Direction { get; set; }

    [BsonElement("technical_key")]
    [BsonRepresentation(BsonType.String)]
    public string TechnicalKey { get; set; } = string.Empty;

    [BsonElement("garage_denomination")]
    [BsonRepresentation(BsonType.String)]
    public string GarageLockInDenomination { get; set; } = string.Empty;

    [BsonElement("track_denomination")]
    [BsonRepresentation(BsonType.String)]
    public string TrackDenomination { get; set; } = string.Empty;

    public static string GetCollectionName()
    {
        return "Train_Garage_Lock_In";
    }
}