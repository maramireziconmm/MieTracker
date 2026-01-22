using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.Track;

public interface IGetValidTrackByDenoAndDirUseCase
{
    Task<TrackEntity?> ExecuteAsync(string deno, Direction direction);
}