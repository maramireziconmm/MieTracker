using IconMM.Transit.MieTracker.Domain.Application.Frame;
using IconMM.Transit.MieTracker.Domain.ChangeStream;
using IconMM.Transit.MieTracker.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Frame;

public class SuscribeToFrameChangeStreamUseCase : ISuscribeToFrameChangeStreamUseCase
{
    private readonly IFrameChangeStream _frameChangeStream;
    private readonly ILogger<SuscribeToFrameChangeStreamUseCase> _logger;

    // --- Métrica de tasa (msg/s)
    private long _processedThisSecond;

    public SuscribeToFrameChangeStreamUseCase(IFrameChangeStream frameChangeStream,
        ILogger<SuscribeToFrameChangeStreamUseCase> logger)
    {
        _frameChangeStream = frameChangeStream;
        _logger = logger;
    }

    public Task ExecuteAsync(Func<FrameEntity, CancellationToken, Task> onFrame,
        CancellationToken cancellationToken = default)
    {
        _ = Task.Run(() => SampleRateAsync(cancellationToken), cancellationToken);

        _frameChangeStream.OnChangeReceived += async (_, frame) =>
        {
            await onFrame(frame, cancellationToken);
            Interlocked.Increment(ref _processedThisSecond);
        };

        return Task.CompletedTask;
    }

    private async Task SampleRateAsync(CancellationToken ct)
    {
        var idleSeconds = 0;
        var interval = TimeSpan.FromSeconds(1);
        var maxInterval = TimeSpan.FromSeconds(10);

        while (!ct.IsCancellationRequested)
        {
            await Task.Delay(interval, ct);

            var count = Interlocked.Exchange(ref _processedThisSecond, 0);

            if (count == 0)
            {
                idleSeconds++;
                if (idleSeconds <= 3)
                    _logger.LogDebug("Frame change stream idle {IdleSeconds}s", idleSeconds);
                if (idleSeconds == 3)
                    _logger.LogInformation("Reducing sampling frequency due to inactivity");
                // Exponential until the maximum
                interval = TimeSpan.FromSeconds(Math.Min(interval.TotalSeconds * 2, maxInterval.TotalSeconds));
                continue;
            }

            // Activity detected: restore interval and log rate
            if (idleSeconds >= 3 && interval > TimeSpan.FromSeconds(1))
                _logger.LogInformation("Activity resumed, restoring sampling to 1s");

            idleSeconds = 0;
            interval = TimeSpan.FromSeconds(1);
            _logger.LogInformation("Frame change stream rate: {Rate} msg/s", count);
        }
    }
}