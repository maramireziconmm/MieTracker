using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Mie;

public interface IGetAllMiesFromMieTrackingUseCase
{
    Task<List<MieEntity>> ExecuteAsync();
}