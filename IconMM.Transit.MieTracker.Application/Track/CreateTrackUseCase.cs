using IconMM.Transit.MieTracker.Domain.Application.Track;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.Track;

public class CreateTrackUseCase : ICreateTrackUseCase
{
    private readonly ITrackRepository _trackRepository;

    public CreateTrackUseCase(ITrackRepository trackRepository)
    {
        _trackRepository = trackRepository;
    }

    public async Task ExecuteAsync(TrackEntity entity)
    {
        await _trackRepository.CreateMultiple([entity]);
    }
}