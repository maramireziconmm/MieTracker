using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Mie;

public interface IDeleteMultipleMiesUseCase
{
    Task<bool> ExecuteAsync(List<MieEntity> entities);
}