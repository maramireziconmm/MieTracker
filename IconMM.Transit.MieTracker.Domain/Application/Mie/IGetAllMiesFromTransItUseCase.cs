using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Mie;

public interface IGetAllMiesFromTransItUseCase
{
    Task<List<MieEntity>> ExecuteAsync();
}