using IconMM.Transit.MieTracker.Domain.Attributes;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Entities;

public sealed class TriggerEntity : HashableEntity
{
    /// <summary>
    ///     Id generado por MongoDB
    /// </summary>
    [ExcludedFromHash]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    ///     Id externo de la MIE
    /// </summary>
    public int ExternalSystemId { get; set; }

    /// <summary>
    ///     Que aplica el Trigger
    /// </summary>
    public string TrackDeno { get; set; } = string.Empty;

    /// <summary>
    ///     Id del evento del sistema externo
    /// </summary>
    public ExternalEventType ExternalSystemEventType { get; set; }

    /// <summary>
    ///     Dirección del tren que aplica el trigger
    /// </summary>
    public Direction Direction { get; set; }

    public string ServerDeno { get; set; } = string.Empty;

    public string ServerNemonic { get; set; } = string.Empty;

    /// <summary>
    ///     Id externo de la estación que aplica en el trigger
    /// </summary>
    public int ControlPointIdDestination { get; set; }

    /// <summary>
    ///     Denominación de la estación que aplica en el trigger
    /// </summary>
    public string ControlPointNemonicDestination { get; set; } = string.Empty;

    /// <summary>
    ///     Nemonico del evento a generar
    /// </summary>
    public string EventToGenerateNemonic { get; set; } = string.Empty;
}