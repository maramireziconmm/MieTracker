using IconMM.Transit.MieTracker.Domain.Application.CvRelation;
using IconMM.Transit.MieTracker.Domain.Application.Init;
using IconMM.Transit.MieTracker.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Init;

public class InitAnalyzerUseCase : IInitAnalyzerUseCase
{
    // private readonly ISuscribeToFrameChangeStreamUseCase _suscribeToFrameChangeStreamUseCase;
    // private readonly IHandleAnalyzerFrameChangeStreamUseCase _handleAnalyzerFrameChangeStreamUseCase;
    private readonly ICalculateCvRelationsByLineUseCase _calculateCvRelationsByLineUseCase;

    // private readonly IFrameChangeStream _changeStream;
    private readonly ILogger<InitAnalyzerUseCase> _logger;

    public InitAnalyzerUseCase(
        // IFrameChangeStream changeStream,
        ILogger<InitAnalyzerUseCase> logger,
        // ISuscribeToFrameChangeStreamUseCase suscribeToFrameChangeStreamUseCase,
        // IHandleAnalyzerFrameChangeStreamUseCase handleAnalyzerFrameChangeStreamUseCase,
        ICalculateCvRelationsByLineUseCase calculateCvRelationsByLineUseCase)
    {
        // _changeStream = changeStream;
        _logger = logger;
        // _suscribeToFrameChangeStreamUseCase = suscribeToFrameChangeStreamUseCase;
        // _handleAnalyzerFrameChangeStreamUseCase = handleAnalyzerFrameChangeStreamUseCase;
        _calculateCvRelationsByLineUseCase = calculateCvRelationsByLineUseCase;
    }

    public async Task ExecuteAsync()
    {
        _logger.LogInformation("Starting initialization...");
        await Task.Run(() =>
            _calculateCvRelationsByLineUseCase.ExecuteAsync("3", Direction.Right, "VMA7O", "RGM1O"));
        // await _suscribeToFrameChangeStreamUseCase.ExecuteAsync(async (frame, _) =>
        //     await _handleAnalyzerFrameChangeStreamUseCase.ExecuteAsync(frame)
        // );
        //
        // await Task.Run(() => _changeStream.ExecuteAsync("History_frames"));
    }
}