using IconMM.Transit.MieTracker.Domain.Application.ClientEventLogic;
using IconMM.Transit.MieTracker.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.ClientEventLogic;

public class ClientEventLogicResolver : IClientEventLogicResolver
{
    private readonly ILogger<ClientEventLogicHandler> _logger;
    private readonly IServiceProvider _serviceProvider;

    public ClientEventLogicResolver(IServiceProvider serviceProvider, ILogger<ClientEventLogicHandler> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public IClientEventLogic Resolve(ClientName clientName)
    {
        return _serviceProvider.GetRequiredKeyedService<IClientEventLogic>(clientName);
    }

    public bool TryResolve(ClientName clientName, out IClientEventLogic? clientEventLogic)
    {
        try
        {
            clientEventLogic = _serviceProvider.GetRequiredKeyedService<IClientEventLogic>(clientName);
            return true;
        }
        catch (Exception ex)
        {
            clientEventLogic = null;
            _logger.LogError(ex, "Error while resolving client event logic for {ClientName}",
                clientName);
            return false;
        }
    }
}