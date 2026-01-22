using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.GarageLockIn;

public interface IGetGarageLockInByTecnicalKeyDirUseCase
{
    Task<GarageLockInEntity?> ExecuteAsync(string tecnicalKey, Direction direction);
}