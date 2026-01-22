using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace IconMM.Transit.MieTracker.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net90, 1, 1, 3)]
public class BoolComparisonHeavyBench
{
    // Probar con true y false
    [ParamsSource(nameof(Bools))] public bool Value { get; set; }

    public static IEnumerable<bool> Bools => new[] { true, false };

    // Número de iteraciones
    [Params(10_000_000)] public int Iterations { get; set; }

    // 🔹 1. If tradicional
    [Benchmark(Baseline = true)]
    public int IfStatement()
    {
        var sum = 0;
        for (var i = 0; i < Iterations; i++)
            if (Value)
                sum++;
            else
                sum--;
        return sum;
    }

    // 🔹 2. Switch sobre bool
    [Benchmark]
    public int SwitchStatement()
    {
        var sum = 0;
        for (var i = 0; i < Iterations; i++)
            switch (Value)
            {
                case true: sum++; break;
                case false: sum--; break;
            }

        return sum;
    }

    // 🔹 3. Operador ternario
    [Benchmark]
    public int TernaryStatement()
    {
        var sum = 0;
        for (var i = 0; i < Iterations; i++) sum += Value ? 1 : -1;
        return sum;
    }
}