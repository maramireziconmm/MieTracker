using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface IMieQueryService
{
    /// <summary>
    ///     Metodo para obtener una MIE por su Name de Mongo
    /// </summary>
    /// <param name="mieConfigName"></param>
    /// <returns></returns>
    Task<MieEntity?> GetMieConfigByNameAsync(string mieConfigName);

    Task<List<MieEntity>> GetMiesWithThirdPartyPublicationAsync();

    /// <summary>
    ///     Método para obtener todas las entidades
    /// </summary>
    /// <returns></returns>
    Task<List<MieEntity>> GetAllAsync();
}