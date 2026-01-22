using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface ITriggerQueryService
{
    /// <summary>
    ///     Obtener todos los triggers almacenados en MongoDb
    /// </summary>
    /// <returns></returns>
    Task<List<TriggerEntity>> GetAllTriggersAsync();

    /// <summary>
    ///     Obtener todos los triggers almacenados en MongoDb por track, direccion y evento
    /// </summary>
    /// <param name="track"></param>
    /// <param name="direction"></param>
    /// <param name="eventoId"></param>
    /// <returns></returns>
    Task<List<TriggerEntity>> GetTriggersByTrackEventDirAsync(string track, Direction direction, string eventoId);

    /// <summary>
    ///     Obtener todos los triggers almacenados en MongoDb por external system id
    /// </summary>
    /// <param name="externalSystemId"></param>
    /// <returns></returns>
    Task<List<TriggerEntity>> GetAllTriggersByExternalSystemIdAsync(int externalSystemId);
}