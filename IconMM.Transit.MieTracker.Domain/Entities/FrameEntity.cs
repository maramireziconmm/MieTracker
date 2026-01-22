using IconMM.Artifact.CoreDomainComponents.Utils;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Entities;

/// <summary>
///     Entidad que representa una trama de datos obtenida
/// </summary>
public sealed class FrameEntity
{
    private string _content = string.Empty;

    /// <summary>
    ///     Id de la trama
    /// </summary>

    public string Id { get; set; } = string.Empty;

    /// <summary>
    ///     Contenido obtenido de la trama
    /// </summary>
    public string Content
    {
        get => _content;
        set
        {
            _content = value;
            Hash = Crypto.GetHashSha256(_content);
        }
    }

    /// <summary>
    ///     Hash autogenerado al establecer el `Content`
    /// </summary>
    public string Hash { get; private set; } = string.Empty;

    /// <summary>
    ///     Fecha y hora de creación
    /// </summary>

    public DateTime CreatedAt { get; set; } = DateTime.Now;


    /// <summary>
    ///     Id de la MIE a la que pertenece la trama
    /// </summary>
    public string MieId { get; set; } = string.Empty;

    public ClientName ClientName { get; set; }
}