using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;

public class JourneyRouteDto
{
    [BsonId] [BsonElement("_id")] public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

    [BsonElement("external_id")]
    [BsonRepresentation(BsonType.Int32)]
    public int ExternalId { get; set; }

    [BsonElement("external_journey_id")]
    [BsonRepresentation(BsonType.Int32)]
    public int ExternalJourneyId { get; set; }

    [BsonElement("external_control_point_id")]
    [BsonRepresentation(BsonType.Int32)]
    public int ExternalControlPointId { get; set; }

    [BsonElement("external_tour_type")]
    [BsonRepresentation(BsonType.String)]
    public string TourType { get; set; } = string.Empty;

    [BsonElement("direction")]
    [BsonRepresentation(BsonType.String)]
    public string Direction { get; set; } = string.Empty;

    [BsonElement("order")]
    [BsonRepresentation(BsonType.Int32)]
    public int Order { get; set; }

    [BsonElement("time_stopped")]
    [BsonRepresentation(BsonType.Int32)]
    public int TimeStopped { get; set; }

    [BsonElement("time_next_stop")]
    [BsonRepresentation(BsonType.Int32)]
    public int TimeNextStop { get; set; }

    [BsonElement("regulation_offset")]
    [BsonRepresentation(BsonType.Int32)]
    public int RegulationOffset { get; set; }

    public static string GetCollectionName()
    {
        return "Journey_Route";
    }
}