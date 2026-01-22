using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;

public class TempTrainDto
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

    [BsonElement("original_direction")] public int OriginalDirection { get; set; }

    [BsonElement("tmp_direction")] public int TmpDirection { get; set; }

    [BsonElement("technical_key")] public required string TechnicalKey { get; set; }

    [BsonElement("track_nemonic")] public required string TrackNemonic { get; set; }

    [BsonElement("control_point_mie_nemonic")]
    public required string ControlPointMieNemonic { get; set; }

    [BsonElement("ExternalJourneyId")] public int ExternalJourneyId { get; set; }

    public static string GetCollectionName()
    {
        return "Temp_Train";
    }
}