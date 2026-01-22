using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.ClientEventLogic;

public interface IClientEventLogicResolver
{
    IClientEventLogic Resolve(ClientName clientName);
    bool TryResolve(ClientName clientName, out IClientEventLogic? clientEventLogic);
}