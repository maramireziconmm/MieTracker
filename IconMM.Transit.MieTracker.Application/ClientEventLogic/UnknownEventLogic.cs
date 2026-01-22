using IconMM.Transit.MieTracker.Domain.Application.ClientEventLogic;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Application.ClientEventLogic;

public class UnknownEventLogic : IClientEventLogic
{
    public ClientName ClientName => ClientName.Unknown;

    public Task ExecuteAsync(FrameEntity entity, MieEntity mieEntity, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}