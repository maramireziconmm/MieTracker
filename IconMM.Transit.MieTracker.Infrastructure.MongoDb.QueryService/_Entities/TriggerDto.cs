using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;

public class TriggerDto
{
    /// <summary>
    ///     Id generado por MongoDB
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("_id")]
    public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

    /// <summary>
    ///     Id externo de la MIE
    /// </summary>
    [BsonElement("external_system_id")]
    public int ExternalSystemId { get; set; }

    /// <summary>
    ///     Que aplica el Trigger
    /// </summary>
    [BsonElement("track_deno")]
    public string TrackDeno { get; set; } = string.Empty;

    /// <summary>
    ///     Denominación del evento del sistema externo
    /// </summary>
    [BsonElement("external_system_event_type")]
    public string ExternalSystemEventType { get; set; } = string.Empty;

    [BsonElement("server_nemonic")] public string ServerNemonic { get; set; } = string.Empty;

    [BsonElement("server_deno")] public string ServerDeno { get; set; } = string.Empty;

    /// <summary>
    ///     Denominación de la estación que aplica en el trigger
    /// </summary>
    [BsonElement("control_point_id_destination")]
    public int ControlPointIdDestination { get; set; }

    /// <summary>
    ///     Nemonico de la estación que aplica en el trigger (3 caracteres máximo)
    /// </summary>
    [BsonElement("control_point_nemonic_destination")]
    public string ControlPointNemonicDestination { get; set; } = string.Empty;

    /// <summary>
    ///     Dirección del tren que aplica el trigger
    /// </summary>
    [BsonElement("direction")]
    public string Direction { get; set; } = string.Empty;

    /// <summary>
    ///     Nemonico del evento a generar
    /// </summary>
    [BsonElement("event_to_generate_nemonic")]
    public string EventToGenerateNemonic { get; set; } = string.Empty;

    public static string GetCollectionName()
    {
        return "Triggers";
    }
}