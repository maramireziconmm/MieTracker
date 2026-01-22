using IconMM.Transit.MieTracker.Domain.Application.BackgroundTask;
using IconMM.Transit.MieTracker.Domain.Application.DataSynchronization;
using IconMM.Transit.MieTracker.Domain.Application.Init;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace IconMM.Transit.MieTracker.Application.Init;

public class InitGatewayUseCase : BackgroundService, IInitGatewayUseCase
{
    private readonly IConfiguration _configuration;
    private readonly IServiceScopeFactory _serviceScopeFactory;

    public InitGatewayUseCase(IConfiguration configuration, IServiceScopeFactory serviceScopeFactory)
    {
        _configuration = configuration;
        _serviceScopeFactory = serviceScopeFactory;
    }

    public Task ExecuteAsync()
    {
        // Obtenemos las configuraciones de los jobs
        var cron = _configuration["SynchronizeData"] ?? "*/4 * * * *";

        using var scope = _serviceScopeFactory.CreateScope();

        var enqueue = scope.ServiceProvider.GetRequiredService<IEnqueueTaskUseCase>(); // scoped/ transient OK
        var schedule = scope.ServiceProvider.GetRequiredService<IScheduleTaskWithCronUseCase>(); // scoped/transient OK

        enqueue
            .Execute<ISynchronizeDataUseCase>(x => x.ExecuteAsync());

        schedule
            .Execute<ISynchronizeDataUseCase>("synchronize-data", x => x.ExecuteAsync(), cron);

        return Task.CompletedTask;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await ExecuteAsync();
    }
}