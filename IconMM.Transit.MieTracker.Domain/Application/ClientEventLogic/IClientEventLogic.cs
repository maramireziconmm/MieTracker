using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.ClientEventLogic;

public interface IClientEventLogic
{
    ClientName ClientName { get; }
    Task ExecuteAsync(FrameEntity entity, MieEntity mieEntity, CancellationToken cancellationToken = default);
}