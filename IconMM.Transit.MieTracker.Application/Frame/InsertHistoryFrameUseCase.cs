using IconMM.Transit.MieTracker.Domain.Application.Frame;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.Frame;

public class InsertHistoryFrameUseCase : IInsertHistoryFrameUseCase
{
    private readonly IFrameRepository _frameRepository;

    public InsertHistoryFrameUseCase(IFrameRepository frameRepository)
    {
        _frameRepository = frameRepository;
    }

    public async Task ExecuteAsync(FrameEntity frame)
    {
        await _frameRepository.CreateHistoryFrameAsync(frame);
    }
}