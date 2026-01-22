using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Mie;

public interface IGetMieConfigByNameUseCase
{
    Task<MieEntity?> Execute(string mieName);
}