// Program.cs

using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace IconMM.Transit.MieTracker.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net90, warmupCount: 1, iterationCount: 5, launchCount: 1)]
public class MonitorBench
{
    public MonitorBench(int monitors, int periodMs, int ticksPerMonitor)
    {
        Monitors = monitors;
        PeriodMs = periodMs;
        TicksPerMonitor = ticksPerMonitor;
    }

    // ⚙️ Parámetros del experimento
    [Params(1, 10, 100, 300, 500)] // súbelo a 300-500 si quieres tensar más
    private int Monitors { get; }

    // Evita periodos demasiado bajos por la resolución del sistema (Windows suele ~ 15.6 ms)
    [Params(25, 50)] // ms
    private int PeriodMs { get; }

    [Params(40)] // ticks por monitor (40 * 25ms ≈ 1s por monitor)
    private int TicksPerMonitor { get; }

    // 🔹 1) Enfoque PeriodicTimer
    [Benchmark(Baseline = true, Description = "PeriodicTimer")]
    public async Task PeriodicTimer_Monitors()
    {
        var period = TimeSpan.FromMilliseconds(PeriodMs);
        using var cts = new CancellationTokenSource();
        var tasks = new List<Task>(Monitors);

        for (var i = 0; i < Monitors; i++)
            tasks.Add(RunWithPeriodicTimerAsync(period, TicksPerMonitor, cts.Token));

        await Task.WhenAll(tasks);
    }

    // 🔹 2) Enfoque solo con CTS (CancelAfter + Task.Delay)
    [Benchmark(Description = "CancelAfter + Task.Delay")]
    public async Task CancellationTokenWindows_Monitors()
    {
        var period = TimeSpan.FromMilliseconds(PeriodMs);
        using var cts = new CancellationTokenSource();
        var tasks = new List<Task>(Monitors);

        for (var i = 0; i < Monitors; i++)
            tasks.Add(RunWithCancellationWindowsAsync(period, TicksPerMonitor, cts.Token));

        await Task.WhenAll(tasks);
    }

    // ===================== Helpers =====================

    private static async Task RunWithPeriodicTimerAsync(TimeSpan period, int ticks, CancellationToken ct)
    {
        // cada monitor tiene su propio PeriodicTimer
        using var timer = new PeriodicTimer(period);

        // tick inmediato opcional:
        // await EmitAsync(); // si quisieras primer tick 0ms

        var count = 0;
        while (count < ticks && await timer.WaitForNextTickAsync(ct))
            // Trabajo mínimo por tick
            // (simula cálculo y publicación con algo que no bloquee)
            count++;
    }

    private static async Task RunWithCancellationWindowsAsync(TimeSpan period, int ticks, CancellationToken lifeToken)
    {
        var count = 0;
        var nextPeriod = TimeSpan.Zero; // primer "tick" inmediato

        while (!lifeToken.IsCancellationRequested && count < ticks)
        {
            using var windowCts = new CancellationTokenSource();
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(lifeToken, windowCts.Token);

            if (nextPeriod > TimeSpan.Zero)
                windowCts.CancelAfter(nextPeriod);

            try
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, linked.Token);
            }
            catch (OperationCanceledException)
            {
                if (lifeToken.IsCancellationRequested) break;

                // Trabajo mínimo por “tick”

                count++;
                nextPeriod = period; // política simple: siempre el mismo periodo
            }
        }
    }
}