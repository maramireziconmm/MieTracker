using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;

public class TrackDto
{
    [BsonId] [BsonElement("_id")] public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

    [BsonElement("external_id")]
    [BsonRepresentation(BsonType.Int32)]
    public int ExternalId { get; set; }

    [BsonElement("denomination")]
    [BsonRepresentation(BsonType.String)]
    public string Denomination { get; set; } = string.Empty;

    [BsonElement("external_system_id")]
    [BsonRepresentation(BsonType.Int32)]
    public int ExternalSystemId { get; set; }

    [BsonElement("is_enabled")]
    [BsonRepresentation(BsonType.Boolean)]
    public bool IsEnabled { get; set; }

    [BsonElement("track_type")]
    [BsonRepresentation(BsonType.String)]
    public string TrackType { get; set; } = string.Empty;

    [BsonElement("direction")]
    [BsonRepresentation(BsonType.String)]
    public string Direction { get; set; } = string.Empty;

    [BsonElement("external_control_point_id")]
    [BsonRepresentation(BsonType.Int32)]
    public int ExternalControlPointId { get; set; }

    [BsonElement("track_position")]
    [BsonRepresentation(BsonType.Int32)]
    public int TrackPosition { get; set; }


    [BsonElement("defined_duration")]
    [BsonRepresentation(BsonType.Int32)]
    public int DefinedDuration { get; set; }


    [BsonElement("security_time")]
    [BsonRepresentation(BsonType.Int32)]
    public int SecurityTime { get; set; }


    public static string GetCollectionName()
    {
        return "Track";
    }
}