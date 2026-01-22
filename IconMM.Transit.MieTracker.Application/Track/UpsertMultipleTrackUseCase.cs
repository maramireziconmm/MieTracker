using IconMM.Transit.MieTracker.Domain.Application.Track;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.Track;

public class UpsertMultipleTrackUseCase : IUpsertMultipleTrackUseCase
{
    private readonly ITrackRepository _trackRepository;

    public UpsertMultipleTrackUseCase(ITrackRepository trackRepository)
    {
        _trackRepository = trackRepository;
    }

    public async Task<List<TrackEntity>> ExecuteAsync(List<TrackEntity> entities)
    {
        return await _trackRepository.UpsertMultiple(entities);
    }
}