using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace IconMM.Transit.MieTracker.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.NativeAot90, 1, 0, 1)]
public class StringNullOrEmptyBench
{
    // Casos de prueba (incluye null)
    [ParamsSource(nameof(Cases))] public string? Value { get; set; }

    public static IEnumerable<string?> Cases =>
    [
        null,
        "",
        "x",
        new('a', 100)
    ];

    [Benchmark(Baseline = true)]
    public bool Manual()
    {
        return Value is null || Value == "";
    }

    [Benchmark]
    public bool ManualNew()
    {
        return Value is null or "";
    }

    [Benchmark]
    public bool IsNullOrEmpty()
    {
        return string.IsNullOrEmpty(Value);
    }
}