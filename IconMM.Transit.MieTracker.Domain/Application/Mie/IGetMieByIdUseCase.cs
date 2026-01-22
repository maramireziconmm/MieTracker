using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Mie;

public interface IGetMieByIdUseCase
{
    Task<MieEntity?> ExecuteAsync(string id);
}