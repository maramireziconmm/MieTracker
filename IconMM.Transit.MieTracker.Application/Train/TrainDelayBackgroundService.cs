using System.Threading.Channels;
using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Train;

public class TrainDelayBackgroundService : BackgroundService
{
    private readonly ChannelReader<TrainEntryEventEntity> _events;
    private readonly ILogger<TrainDelayBackgroundService> _logger;
    private readonly IManageDynamicTrainDelayUseCase _manageDynamicTrainDelayUseCase;

    public TrainDelayBackgroundService(IManageDynamicTrainDelayUseCase manageDynamicTrainDelayUseCase,
        ChannelReader<TrainEntryEventEntity> events,
        ILogger<TrainDelayBackgroundService> logger)
    {
        _manageDynamicTrainDelayUseCase = manageDynamicTrainDelayUseCase;
        _events = events;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var ev in _events.ReadAllAsync(stoppingToken))
            try
            {
                _ = Task.Run(
                    () => _manageDynamicTrainDelayUseCase.ExecuteAsync(ev),
                    stoppingToken
                ).ContinueWith(t =>
                {
                    if (t.IsFaulted && t.Exception != null)
                        _logger.LogError(t.Exception, "Monitor task failed");
                }, TaskContinuationOptions.OnlyOnFaulted);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing train entry event");
            }
    }
}