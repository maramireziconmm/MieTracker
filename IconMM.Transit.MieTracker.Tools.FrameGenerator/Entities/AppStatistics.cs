using IconMM.Transit.MieTracker.Tools.FrameGenerator.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IconMM.Transit.MieTracker.Tools.FrameGenerator.Entities;

public class AppStatistics
{
    [BsonId]
    public ObjectId Id { get; set; }
    
    [BsonElement("client_name")]
    public string ClientName { get; set; } = string.Empty;
    
    [BsonElement("mie_id")]
    public string MieId { get; set; } = string.Empty;
    
    [BsonElement("tipo_mensaje")]
    [BsonRepresentation(BsonType.Int32)]
    public TipoMensaje TipoMensaje { get; set; }
    
    [BsonElement("numero_tren")]
    public string NumeroTren { get; set; } = string.Empty;
    
    [BsonElement("estacion")]
    public string Estacion { get; set; } = string.Empty;
    
    [BsonElement("objeto")]
    public string Objeto { get; set; } = string.Empty;
    
    [BsonElement("direccion")]
    public string Direccion { get; set; } = string.Empty;
    
    [BsonElement("secuencia")]
    public int Secuencia { get; set; }
    
    [BsonElement("created_at")]
    public DateTime CreatedAt { get; set; }
    
    [BsonElement("hash")]
    public string Hash { get; set; } = string.Empty;
}