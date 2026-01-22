using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Repository;

public interface IGarageLockInRepository
{
    Task DeleteByTecnicalKeyDirectionAsync(string tecnicalKey, Direction direction);
}