using IconMM.Transit.MieTracker.Domain.Application.Frame;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.Frame;

public class InsertMultipleDiaryFramesUseCase : IInsertMultipleDiaryFramesUseCase
{
    private readonly IFrameRepository _frameRepository;

    public InsertMultipleDiaryFramesUseCase(IFrameRepository frameRepository)
    {
        _frameRepository = frameRepository;
    }

    public async Task ExecuteAsync(List<FrameEntity> entities)
    {
        await _frameRepository.CreateMultipleDiaryFrameAsync(entities);
    }
}