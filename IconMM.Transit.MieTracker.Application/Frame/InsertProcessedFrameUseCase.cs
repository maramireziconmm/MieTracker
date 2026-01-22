using IconMM.Transit.MieTracker.Domain.Application.Frame;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.Frame;

public class InsertProcessedFrameUseCase : IInsertProcessedFrameUseCase
{
    private readonly IFrameRepository _frameRepository;

    public InsertProcessedFrameUseCase(IFrameRepository frameRepository)
    {
        _frameRepository = frameRepository;
    }

    public async Task ExecuteAsync(FrameEntity entity)
    {
        await _frameRepository.CreateProcessedFrameAsync(entity);
    }
}