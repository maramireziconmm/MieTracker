using System.Diagnostics;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace IconMM.Transit.MieTracker.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net90, 1, 1, 3)]
public class TimerVsCancellationBench
{
    // Nº de “ticks” (ejecuciones) que haremos en pruebas periódicas
    [Params(50, 200)] public int Ticks { get; set; }

    // Periodo entre ticks (ms)
    [Params(5, 10, 50)] public int PeriodMs { get; set; }

    // ─────────────────────────────────────────────────────────────────────────────
    // 1) Trabajo periódico: Timer clásico
    // ─────────────────────────────────────────────────────────────────────────────
    [Benchmark(Description = "System.Threading.Timer periodic work")]
    public int ThreadingTimer_PeriodicWork()
    {
        using var done = new ManualResetEventSlim(false);

        // Evitar cierres (closures) para reducir allocs

        _ = new Timer(state =>
        {
            var s = (State)state!;
            var c = Interlocked.Increment(ref s.Counter);
            if (c >= s.Target)
                // Detener y señalar
                s.Done.Set();
        }, new State { Target = Ticks, Done = done }, PeriodMs, PeriodMs);

        done.Wait(); // bloquea hasta completar los ticks
        return Ticks;
    }

    // ─────────────────────────────────────────────────────────────────────────────
    // 1) Trabajo periódico: PeriodicTimer + CancellationToken
    // ─────────────────────────────────────────────────────────────────────────────
    [Benchmark(Description = "PeriodicTimer periodic work")]
    public async Task<int> PeriodicTimer_PeriodicWork()
    {
        using var cts = new CancellationTokenSource();
        using var pt = new PeriodicTimer(TimeSpan.FromMilliseconds(PeriodMs));

        var n = 0;
        try
        {
            while (n < Ticks && await pt.WaitForNextTickAsync(cts.Token)) n++;
        }
        catch (OperationCanceledException)
        {
            // ignorar
        }

        return n;
    }

    // ─────────────────────────────────────────────────────────────────────────────
    // 1) Trabajo periódico: Bucle con Task.Delay + CancellationToken
    // ─────────────────────────────────────────────────────────────────────────────
    [Benchmark(Description = "Task.Delay loop periodic work")]
    public async Task<int> DelayLoop_PeriodicWork()
    {
        using var cts = new CancellationTokenSource();
        var n = 0;
        try
        {
            while (n < Ticks)
            {
                await Task.Delay(PeriodMs, cts.Token);
                n++;
            }
        }
        catch (OperationCanceledException)
        {
            // ignorar
        }

        return n;
    }

    // ─────────────────────────────────────────────────────────────────────────────
    // 2) Latencia de cancelación: Task.Delay infinito + CTS.Cancel()
    // ─────────────────────────────────────────────────────────────────────────────
    [Benchmark(Description = "Cancellation latency: Task.Delay(∞) + CTS.Cancel()")]
    public long CancelLatency_TaskDelayInfinite()
    {
        using var cts = new CancellationTokenSource();
        var sw = Stopwatch.StartNew();

        var t = Task.Delay(Timeout.InfiniteTimeSpan, cts.Token);
        cts.Cancel(); // cancelar inmediatamente

        try
        {
            t.Wait();
        }
        catch
        {
            /* esperado */
        }

        sw.Stop();
        return sw.ElapsedTicks;
    }

    // ─────────────────────────────────────────────────────────────────────────────
    // 2) Latencia de cancelación: PeriodicTimer + CTS.Cancel()
    // ─────────────────────────────────────────────────────────────────────────────
    [Benchmark(Description = "Cancellation latency: PeriodicTimer + CTS.Cancel()")]
    public long CancelLatency_PeriodicTimer()
    {
        using var cts = new CancellationTokenSource();
        using var pt = new PeriodicTimer(TimeSpan.FromMilliseconds(500)); // suficientemente largo
        var sw = Stopwatch.StartNew();

        var wait = pt.WaitForNextTickAsync(cts.Token);
        cts.Cancel();

        try
        {
            wait.AsTask().Wait();
        }
        catch
        {
            /* esperado */
        }

        sw.Stop();
        return sw.ElapsedTicks;
    }

    // ─────────────────────────────────────────────────────────────────────────────
    // 2) Latencia de parada: Timer.Dispose()
    // ─────────────────────────────────────────────────────────────────────────────
    [Benchmark(Description = "Stop latency: System.Threading.Timer.Dispose()")]
    public long StopLatency_ThreadingTimer_Dispose()
    {
        // Programamos lejos para que no dispare
        using var done = new ManualResetEventSlim(false);
        var sw = Stopwatch.StartNew();

        using var timer = new Timer(static _ => { }, null,
            10_000, // 10s
            Timeout.Infinite);

        // Medimos solo el Dispose (parada)
        sw.Stop();
        return sw.ElapsedTicks;
    }

    private sealed class State
    {
        public int Counter;
        public ManualResetEventSlim Done = default!;
        public int Target;
    }
}