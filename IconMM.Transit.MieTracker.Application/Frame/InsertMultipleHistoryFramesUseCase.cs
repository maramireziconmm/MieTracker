using IconMM.Transit.MieTracker.Domain.Application.Frame;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.Frame;

public class InsertMultipleHistoryFramesUseCase : IInsertMultipleHistoryFramesUseCase
{
    private readonly IFrameRepository _frameRepository;

    public InsertMultipleHistoryFramesUseCase(IFrameRepository frameRepository)
    {
        _frameRepository = frameRepository;
    }

    public async Task ExecuteAsync(List<FrameEntity> entities)
    {
        await _frameRepository.CreateMultipleHistoryFrameAsync(entities);
    }
}