using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;

public class TrainRouteDto
{
    [BsonId] public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

    [BsonElement("external_id")]
    [BsonRepresentation(BsonType.Int32)]
    public int ExternalId { get; set; }

    [BsonElement("external_train_id")]
    [BsonRepresentation(BsonType.Int32)]
    public int ExternalTrainId { get; set; }

    [BsonElement("external_control_point_id")]
    [BsonRepresentation(BsonType.Int32)]
    public int ExternalControlPointId { get; set; }

    [BsonElement("external_route_type_id")]
    [BsonRepresentation(BsonType.Int32)]
    public int ExternalRouteTypeId { get; set; }

    [BsonElement("order")]
    [BsonRepresentation(BsonType.Int32)]
    public int Order { get; set; }

    [BsonElement("technical_key")]
    [BsonRepresentation(BsonType.String)]
    public string TechnicalKey { get; set; } = string.Empty;

    [BsonElement("control_type")]
    [BsonRepresentation(BsonType.String)]
    public string ControlType { get; set; } = string.Empty;

    [BsonElement("train_route_type")]
    [BsonRepresentation(BsonType.String)]
    public string TrainRouteType { get; set; } = string.Empty;

    [BsonElement("theoretical_arrival")]
    [BsonRepresentation(BsonType.DateTime)]
    public DateTime TheoreticalArrival { get; set; }

    [BsonElement("current_arrival")]
    [BsonRepresentation(BsonType.DateTime)]
    public DateTime CurrentArrival { get; set; }

    [BsonElement("theoretical_departure")]
    [BsonRepresentation(BsonType.DateTime)]
    public DateTime TheoreticalDeparture { get; set; }

    [BsonElement("current_departure")]
    [BsonRepresentation(BsonType.DateTime)]
    public DateTime CurrentDeparture { get; set; }

    [BsonElement("time_stopped")]
    [BsonRepresentation(BsonType.Int32)]
    public int TimeStopped { get; set; }

    [BsonElement("time_next_stop")]
    [BsonRepresentation(BsonType.Int32)]
    public int TimeNextStop { get; set; }

    [BsonElement("external_theoretical_arrival_track_id")]
    [BsonRepresentation(BsonType.Int32)]
    public int ExternalTheoreticalArrivalTrackId { get; set; }

    [BsonElement("external_current_arrival_track_id")]
    [BsonRepresentation(BsonType.Int32)]
    public int ExternalCurrentArrivalTrackId { get; set; }

    [BsonElement("external_theoretical_departure_track_id")]
    [BsonRepresentation(BsonType.Int32)]
    public int ExternalTheoreticalDepartureTrackId { get; set; }

    [BsonElement("external_current_departure_track_id")]
    [BsonRepresentation(BsonType.Int32)]
    public int ExternalCurrentDepartureTrackId { get; set; }

    [BsonElement("has_entered")]
    [BsonRepresentation(BsonType.Boolean)]
    public bool HasEntered { get; set; }

    [BsonElement("has_exited")]
    [BsonRepresentation(BsonType.Boolean)]
    public bool HasExited { get; set; }

    public static string GetCollectionName()
    {
        return "Train_Route";
    }
}