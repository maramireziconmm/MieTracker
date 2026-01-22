using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace IconMM.Transit.MieTracker.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net90, 1, 1, 3)]
public class TokenManagerBench
{
    [Params(1000, 10000, 100000)] // Número de tokens
    public int TokenCount { get; set; }

    [Benchmark]
    public async Task AddTokens()
    {
        var manager = TokenManager.Instance;

        for (var i = 0; i < TokenCount; i++)
        {
            var key = $"token-{i}";

            manager.AddOrRenewToken(
                key,
                TimeSpan.FromMilliseconds(10), // caduca rápido para el benchmark
                () =>
                {
                    /* acción al caducar */
                }
            );
        }

        // Esperamos a que todos los tokens caduquen
        await Task.Delay(50);
    }

    [Benchmark]
    public async Task RenewTokens()
    {
        var manager = TokenManager.Instance;

        for (var i = 0; i < TokenCount; i++)
        {
            var key = $"token-{i}";
            manager.AddOrRenewToken(
                key,
                TimeSpan.FromMilliseconds(10),
                () =>
                {
                    /* acción al caducar */
                }
            );
        }

        // Renovamos todos
        for (var i = 0; i < TokenCount; i++)
        {
            var key = $"token-{i}";
            manager.AddOrRenewToken(
                key,
                TimeSpan.FromMilliseconds(10),
                () =>
                {
                    /* acción al caducar */
                }
            );
        }

        await Task.Delay(50);
    }
}