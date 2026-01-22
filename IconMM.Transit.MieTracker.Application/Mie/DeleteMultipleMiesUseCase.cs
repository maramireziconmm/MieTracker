using IconMM.Transit.MieTracker.Domain.Application.Mie;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.Mie;

public class DeleteMultipleMiesUseCase : IDeleteMultipleMiesUseCase
{
    private readonly IMieRepository _mieRepository;

    public DeleteMultipleMiesUseCase(IMieRepository mieRepository)
    {
        _mieRepository = mieRepository;
    }

    public async Task<bool> ExecuteAsync(List<MieEntity> entities)
    {
        return await _mieRepository.DeleteMultiple(entities);
    }
}