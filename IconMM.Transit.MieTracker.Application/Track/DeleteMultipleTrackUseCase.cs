using IconMM.Transit.MieTracker.Domain.Application.Track;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.Track;

public class DeleteMultipleTrackUseCase : IDeleteMultipleTrackUseCase
{
    private readonly ITrackRepository _trackRepository;

    public DeleteMultipleTrackUseCase(ITrackRepository trackRepository)
    {
        _trackRepository = trackRepository;
    }

    public async Task<bool> ExecuteAsync(List<TrackEntity> entities)
    {
        return await _trackRepository.DeleteMultiple(entities);
    }
}