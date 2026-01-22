using IconMM.Transit.MieTracker.Domain.Application.Frame;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.Frame;

public class DeleteProcessedFramesUseCase : IDeleteProcessedFramesUseCase
{
    private readonly IFrameRepository _frameRepository;

    public DeleteProcessedFramesUseCase(IFrameRepository frameRepository)
    {
        _frameRepository = frameRepository;
    }

    public async Task ExecuteAsync(FrameEntity entity)
    {
        await _frameRepository.DeleteOneAsync(entity);
    }
}