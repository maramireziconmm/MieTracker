using IconMM.Transit.MieTracker.Domain.Application.Frame;
using IconMM.Transit.MieTracker.Domain.Application.Init;
using IconMM.Transit.MieTracker.Domain.ChangeStream;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Init;

public class InitWrapperUseCase : IInitWrapperUseCase
{
    private readonly IFrameChangeStream _changeStream;
    private readonly IHandleWrapperFrameChangeStreamUseCase _handleWrapperFrameChangeStreamUseCase;
    private readonly ILogger<InitWrapperUseCase> _logger;
    private readonly ISuscribeToFrameChangeStreamUseCase _suscribeToFrameChangeStreamUseCase;

    public InitWrapperUseCase(IFrameChangeStream changeStream,
        ILogger<InitWrapperUseCase> logger,
        ISuscribeToFrameChangeStreamUseCase suscribeToFrameChangeStreamUseCase,
        IHandleWrapperFrameChangeStreamUseCase handleWrapperFrameChangeStreamUseCase)
    {
        _changeStream = changeStream;
        _logger = logger;
        _suscribeToFrameChangeStreamUseCase = suscribeToFrameChangeStreamUseCase;
        _handleWrapperFrameChangeStreamUseCase = handleWrapperFrameChangeStreamUseCase;
    }

    public async Task ExecuteAsync()
    {
        _logger.LogInformation("Starting initialization...");
        await _suscribeToFrameChangeStreamUseCase.ExecuteAsync(async (frame, _) =>
            await _handleWrapperFrameChangeStreamUseCase.ExecuteAsync(frame)
        );

        await Task.Run(() => _changeStream.ExecuteAsync("Diary_frames"));
    }
}