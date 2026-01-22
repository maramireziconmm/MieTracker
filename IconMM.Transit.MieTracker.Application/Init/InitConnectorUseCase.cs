using IconMM.Transit.MieTracker.Domain.Application.Init;
using IconMM.Transit.MieTracker.Domain.Application.Messaging;
using IconMM.Transit.MieTracker.Domain.Application.Mie;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Init;

public class InitConnectorUseCase : IInitConnectorUseCase
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<InitConnectorUseCase> _logger;
    private readonly IServiceScopeFactory _serviceScope;

    public InitConnectorUseCase(IConfiguration configuration,
        ILogger<InitConnectorUseCase> logger,
        IServiceScopeFactory serviceScope)
    {
        _configuration = configuration;
        _logger = logger;
        _serviceScope = serviceScope;
    }

    public async Task ExecuteAsync()
    {
        using var scope = _serviceScope.CreateScope();
        var getMieConfigByNameUseCase = scope.ServiceProvider.GetRequiredService<IGetMieConfigByNameUseCase>();
        var messagingSubscriberFactoryUseCase =
            scope.ServiceProvider.GetRequiredService<IMessagingSubscriberFactoryUseCase>();

        var mieName = _configuration["ConnectorSettings:MieName"];

        if (mieName == null)
        {
            _logger.LogWarning("Mie not found");
            return;
        }

        var mieEntity = await getMieConfigByNameUseCase.Execute(mieName);
        if (mieEntity == null) return;

        _logger.LogInformation("Mie {MieName} found!", mieName);

        var messagingClient = await messagingSubscriberFactoryUseCase.ExecuteAsync(mieEntity);

        await messagingClient.ConnectAsync(mieEntity);
    }
}