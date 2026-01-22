using System.Threading.Channels;
using IconMM.Transit.MieTracker.Domain.Application.Frame;
using IconMM.Transit.MieTracker.Domain.Entities;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Frame;

public class HandleChannelConnectorFrameUseCase : BackgroundService
{
    // -- Config de batching
    private const int MaxBatchSize = 10_000;
    private static readonly TimeSpan MaxBatchWindow = TimeSpan.FromMilliseconds(1000);
    private readonly IInsertDiaryFrameUseCase _insertDiaryFrameUseCase;
    private readonly IInsertHistoryFrameUseCase _insertHistoryFrameUseCase;
    private readonly IInsertMultipleDiaryFramesUseCase _insertMultipleDiaryFramesUseCase;
    private readonly IInsertMultipleHistoryFramesUseCase _insertMultipleHistoryFramesUseCase;
    private readonly ILogger<HandleChannelConnectorFrameUseCase> _logger;
    private readonly ChannelReader<FrameEntity> _reader;

    // --- Métrica de tasa (msg/s)
    private long _processedThisSecond;

    public HandleChannelConnectorFrameUseCase(
        ChannelReader<FrameEntity> reader,
        IInsertDiaryFrameUseCase insertDiaryFrameUseCase,
        IInsertHistoryFrameUseCase insertHistoryFrameUseCase,
        ILogger<HandleChannelConnectorFrameUseCase> logger,
        IInsertMultipleDiaryFramesUseCase insertMultipleDiaryFramesUseCase,
        IInsertMultipleHistoryFramesUseCase insertMultipleHistoryFramesUseCase)
    {
        _reader = reader;
        _insertDiaryFrameUseCase = insertDiaryFrameUseCase;
        _insertHistoryFrameUseCase = insertHistoryFrameUseCase;
        _logger = logger;
        _insertMultipleDiaryFramesUseCase = insertMultipleDiaryFramesUseCase;
        _insertMultipleHistoryFramesUseCase = insertMultipleHistoryFramesUseCase;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Métrica de tasa 1 Hz
        _ = Task.Run(() => SampleRateAsync(stoppingToken), stoppingToken);

        var buffer = new List<FrameEntity>(MaxBatchSize);

        while (!stoppingToken.IsCancellationRequested)
        {
            // 1) Espera a que haya algo por leer
            var canRead = await _reader.WaitToReadAsync(stoppingToken);
            if (!canRead) // canal cerrado
            {
                // vacía lo que quede y sal
                if (buffer.Count > 0) await FlushBatchAsync(buffer);
                break;
            }

            // 2) Lee el primero y arranca ventana temporal
            if (!_reader.TryRead(out var first))
                continue;

            buffer.Add(first);

            using var windowCts = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
            windowCts.CancelAfter(MaxBatchWindow); // p.ej. 100 ms

            // 3) Sigue llenando hasta tamaño o tiempo
            while (buffer.Count < MaxBatchSize)
            {
                // mete todo lo disponible ahora mismo
                while (buffer.Count < MaxBatchSize && _reader.TryRead(out var next)) buffer.Add(next);

                if (buffer.Count >= MaxBatchSize) break;

                try
                {
                    // espera a que haya más (o a que venza la ventana)
                    var more = await _reader.WaitToReadAsync(windowCts.Token);
                    if (!more) break; // canal cerrado
                }
                catch (OperationCanceledException)
                {
                    // venció la ventana temporal
                    break;
                }
            }

            // 4) Flush del lote (por tamaño o por tiempo)
            await FlushBatchAsync(buffer);
            buffer.Clear();
        }
    }
    private async Task FlushBatchAsync(List<FrameEntity> buffer)
    {
        try
        {
            // Inserción por lotes (orden estricto)
            await _insertMultipleDiaryFramesUseCase.ExecuteAsync(buffer /*, ct si tu interfaz lo acepta */);
            await _insertMultipleHistoryFramesUseCase.ExecuteAsync(buffer /*, ct */);
        }
        catch (Exception)
        {
            // Fallback item-a-item para aislar fallos (p.ej., duplicados)
            foreach (var e in buffer)
                try
                {
                    await _insertDiaryFrameUseCase.ExecuteAsync(e /*, ct */);
                    await _insertHistoryFrameUseCase.ExecuteAsync(e /*, ct */);
                }
                catch (Exception inner)
                {
                    _logger.LogError(inner, "Item failed, skipping");
                }
        }
        finally
        {
            Interlocked.Add(ref _processedThisSecond, buffer.Count);
        }
    }
    
    private async Task SampleRateAsync(CancellationToken ct)
    {
        var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
        while (await timer.WaitForNextTickAsync(ct))
        {
            var count = Interlocked.Exchange(ref _processedThisSecond, 0);
            _logger.LogDebug("Processed rate: {Rate} msg/s", count);
        }
    }
}