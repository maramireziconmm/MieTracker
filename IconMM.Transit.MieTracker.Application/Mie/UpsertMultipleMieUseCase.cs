using IconMM.Transit.MieTracker.Domain.Application.Mie;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.Mie;

public class UpsertMultipleMieUseCase : IUpsertMultipleMieUseCase
{
    private readonly IMieRepository _mieRepository;

    public UpsertMultipleMieUseCase(IMieRepository mieRepository)
    {
        _mieRepository = mieRepository;
    }

    public async Task<List<MieEntity>> ExecuteAsync(List<MieEntity> entities)
    {
        return await _mieRepository.UpsertMultiple(entities);
    }
}