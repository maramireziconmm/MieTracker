using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace IconMM.Transit.MieTracker.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net90, 1, 0, 3)]
public class ManyTokensBench
{
    // Cantidad de tokens a crear en cada benchmark
    [ParamsSource(nameof(TokenCounts))] public int TokenCount { get; set; }

    public static IEnumerable<int> TokenCounts => new[] { 100_000, 1_000_000, 10_000_000 };


    // Duración en milisegundos antes de cancelar
    [Params(10)] public int DurationMs { get; set; }

    // 🔹 Caso 1: Cancelación manual de muchos tokens
    [Benchmark(Baseline = true)]
    public async Task ManualCancelMany()
    {
        var sources = new List<CancellationTokenSource>();

        // Crear todos los tokens
        for (var i = 0; i < TokenCount; i++)
            sources.Add(new CancellationTokenSource());

        // Lanza una tarea por token
        var tareas = new List<Task>();
        foreach (var cts in sources)
            tareas.Add(Task.Run(async () =>
            {
                while (!cts.Token.IsCancellationRequested)
                    await Task.Delay(1);
            }, cts.Token));

        // Cancelar manualmente todos después de cierto tiempo
        await Task.Delay(DurationMs);
        foreach (var cts in sources)
            cts.Cancel();

        try
        {
            await Task.WhenAll(tareas);
        }
        catch (OperationCanceledException)
        {
        }

        // Liberar
        foreach (var cts in sources)
            cts.Dispose();
    }

    // 🔹 Caso 2: CancelAfter automático
    [Benchmark]
    public async Task CancelAfterMany()
    {
        var sources = new List<CancellationTokenSource>();

        // Crear todos los tokens con CancelAfter
        for (var i = 0; i < TokenCount; i++)
        {
            var cts = new CancellationTokenSource();
            cts.CancelAfter(DurationMs);
            sources.Add(cts);
        }

        // Lanza una tarea por token
        var tareas = new List<Task>();
        foreach (var cts in sources)
            tareas.Add(Task.Run(async () =>
            {
                while (!cts.Token.IsCancellationRequested)
                    await Task.Delay(1);
            }, cts.Token));

        try
        {
            await Task.WhenAll(tareas);
        }
        catch (OperationCanceledException)
        {
        }

        foreach (var cts in sources)
            cts.Dispose();
    }

    // 🔹 Caso 3: Renovando tokens en lotes
    [Benchmark]
    public async Task RenewalMany()
    {
        for (var ciclo = 0; ciclo < 3; ciclo++)
        {
            var sources = new List<CancellationTokenSource>();

            for (var i = 0; i < TokenCount; i++)
            {
                var cts = new CancellationTokenSource();
                cts.CancelAfter(DurationMs);
                sources.Add(cts);
            }

            var tareas = new List<Task>();
            foreach (var cts in sources)
                tareas.Add(Task.Run(async () =>
                {
                    while (!cts.Token.IsCancellationRequested)
                        await Task.Delay(1);
                }, cts.Token));

            try
            {
                await Task.WhenAll(tareas);
            }
            catch (OperationCanceledException)
            {
            }

            foreach (var cts in sources)
                cts.Dispose();
        }
    }
}