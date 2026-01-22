using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace IconMM.Transit.MieTracker.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net90, 1, 1, 3)]
public class TimerVsTokenBench
{
    // ───── Parámetros que puedes variar desde la tabla de benchmarks ─────
    [Params(5, 10, 50)] public int PeriodMs { get; set; } // periodo “deseado”

    [Params(50)]
    public int WorkMs { get; set; } // trabajo simulado (tarda más que algunos periodos para provocar solapes)

    [Params(2000)] public int DurationMs { get; set; } // cuánto dura cada medición

    // ───────────────────────── Benchmarks ─────────────────────────

    [Benchmark(Baseline = true, Description = "System.Threading.Timer (posible solape)")]
    public async Task Timer_Overlap()
    {
        var stats = await RunTimerAsync(PeriodMs, WorkMs, DurationMs);
        Console.WriteLine($"[Timer] ticks={stats.Ticks} overlaps={stats.Overlaps} maxConcurrent={stats.MaxConcurrent}");
    }

    [Benchmark(Description = "PeriodicTimer (secuencial)")]
    public async Task PeriodicTimer_Overlap()
    {
        var stats = await RunPeriodicTimerAsync(PeriodMs, WorkMs, DurationMs);
        Console.WriteLine(
            $"[PeriodicTimer] ticks={stats.Ticks} overlaps={stats.Overlaps} maxConcurrent={stats.MaxConcurrent}");
    }

    [Benchmark(Description = "Task.Delay loop (secuencial)")]
    public async Task TaskDelay_Overlap()
    {
        var stats = await RunTaskDelayAsync(PeriodMs, WorkMs, DurationMs);
        Console.WriteLine(
            $"[TaskDelay] ticks={stats.Ticks} overlaps={stats.Overlaps} maxConcurrent={stats.MaxConcurrent}");
    }

    // ───────────────────────── Implementaciones ─────────────────────────

    private static async Task<OverlapStats> RunTimerAsync(int periodMs, int workMs, int durationMs)
    {
        int concurrent = 0, maxConcurrent = 0, overlaps = 0, ticks = 0;

        using var doneCts = new CancellationTokenSource(durationMs);
        await using var timer = new Timer(async void (_) =>
        {
            // Detectar solape
            var now = Interlocked.Increment(ref concurrent);
            if (now > 1) Interlocked.Increment(ref overlaps);
            UpdateMax(ref maxConcurrent, now);

            Interlocked.Increment(ref ticks);

            // Simula trabajo “largo”
            try
            {
                await Task.Delay(workMs);
            }
            catch
            {
                /* cancel */
            }
            finally
            {
                Interlocked.Decrement(ref concurrent);
            }
        }, null, 0, periodMs);

        // Espera a que pase el tiempo de prueba
        try
        {
            await Task.Delay(durationMs, doneCts.Token);
        }
        catch
        {
            /* cancel */
        }

        // Para el timer sin esperar a que termine la última callback
        timer.Change(Timeout.Infinite, Timeout.Infinite);

        return new OverlapStats(ticks, overlaps, maxConcurrent);
    }

    private static async Task<OverlapStats> RunPeriodicTimerAsync(int periodMs, int workMs, int durationMs)
    {
        int concurrent = 0, maxConcurrent = 0, overlaps = 0, ticks = 0;

        using var cts = new CancellationTokenSource(durationMs);
        using var pt = new PeriodicTimer(TimeSpan.FromMilliseconds(periodMs));

        try
        {
            while (await pt.WaitForNextTickAsync(cts.Token))
            {
                var now = Interlocked.Increment(ref concurrent);
                if (now > 1) Interlocked.Increment(ref overlaps);
                UpdateMax(ref maxConcurrent, now);

                ticks++;

                try
                {
                    await Task.Delay(workMs, cts.Token);
                }
                catch
                {
                    /* cancel */
                }
                finally
                {
                    Interlocked.Decrement(ref concurrent);
                }
            }
        }
        catch (OperationCanceledException)
        {
            /* fin */
        }

        return new OverlapStats(ticks, overlaps, maxConcurrent);
    }

    private static async Task<OverlapStats> RunTaskDelayAsync(int periodMs, int workMs, int durationMs)
    {
        int concurrent = 0, maxConcurrent = 0, overlaps = 0, ticks = 0;

        using var cts = new CancellationTokenSource(durationMs);
        var period = TimeSpan.FromMilliseconds(periodMs);

        try
        {
            while (!cts.IsCancellationRequested)
            {
                // “Tick”
                try
                {
                    await Task.Delay(period, cts.Token);
                }
                catch
                {
                    break;
                }

                var now = Interlocked.Increment(ref concurrent);
                if (now > 1) Interlocked.Increment(ref overlaps);
                UpdateMax(ref maxConcurrent, now);

                ticks++;

                try
                {
                    await Task.Delay(workMs, cts.Token);
                }
                catch
                {
                    /* cancel */
                }
                finally
                {
                    Interlocked.Decrement(ref concurrent);
                }
            }
        }
        catch (OperationCanceledException)
        {
            /* fin */
        }

        return new OverlapStats(ticks, overlaps, maxConcurrent);
    }

    private static void UpdateMax(ref int max, int value)
    {
        int current;
        while ((current = max) < value)
            Interlocked.CompareExchange(ref max, value, current);
    }

    // Resultado común
    public record OverlapStats(int Ticks, int Overlaps, int MaxConcurrent);
}