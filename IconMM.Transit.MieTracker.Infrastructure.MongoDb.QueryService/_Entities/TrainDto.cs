using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;

public class TrainDto
{
    [BsonId] public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

    [BsonElement("external_id")] public int ExternalId { get; set; }

    [BsonElement("external_journey_id")] public int ExternalJourneyId { get; set; }

    [BsonElement("control_type")]
    [BsonRepresentation(BsonType.String)]
    public string ControlType { get; set; } = string.Empty;

    [BsonElement("direction")]
    [BsonRepresentation(BsonType.String)]
    public string Direction { get; set; } = string.Empty;

    [BsonElement("technical_key")] public string TechnicalKey { get; set; } = string.Empty;

    [BsonElement("mie_key")] public string MieKey { get; set; } = string.Empty;

    [BsonElement("start_at")]
    [BsonRepresentation(BsonType.DateTime)]
    public DateTime StartAt { get; set; }

    [BsonElement("technical_start_at")]
    [BsonRepresentation(BsonType.DateTime)]
    public DateTime TechnicalStartAt { get; set; }

    [BsonElement("end_at")]
    [BsonRepresentation(BsonType.DateTime)]
    public DateTime EndAt { get; set; }

    [BsonElement("external_current_track_id")]
    [BsonRepresentation(BsonType.Int32)]
    public int ExternalCurrentTrackId { get; set; }

    [BsonElement("is_schedule_for_stabling")]
    [BsonRepresentation(BsonType.Boolean)]
    public bool IsScheduleForStabling { get; set; }

    public static string GetCollectionName()
    {
        return "Train";
    }
}