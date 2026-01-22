using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Mie;

public interface IGetMiesWithThirdPartyPublicationUseCase
{
    /// <summary>
    ///     Obtenemos todas las Mies de la base de datos
    /// </summary>
    /// <returns></returns>
    Task<List<MieEntity>> ExecuteAsync();
}