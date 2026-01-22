using IconMM.Transit.MieTracker.Domain.Application.Mie;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Mie;

public class GetAllMiesFromTransItUseCase : IGetAllMiesFromTransItUseCase
{
    private readonly ISistemaExternoQueryService _sistemaExternoQueryService;

    public GetAllMiesFromTransItUseCase(ISistemaExternoQueryService sistemaExternoQueryService)
    {
        _sistemaExternoQueryService = sistemaExternoQueryService;
    }

    public async Task<List<MieEntity>> ExecuteAsync()
    {
        return await _sistemaExternoQueryService.GetAllAsync();
    }
}