using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Mie;

public interface IUpsertMultipleMieUseCase
{
    Task<List<MieEntity>> ExecuteAsync(List<MieEntity> entities);
}