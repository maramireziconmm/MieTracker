using System.Globalization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace IconMM.Transit.MieTracker.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net90, 1, 1, 10)]
public class StringComparisonBench
{
    [ParamsSource(nameof(Pairs))] public Pair Case { get; set; } = default!;

    public static IEnumerable<Pair> Pairs =>
    [
        new(null, null, "null == null"),
        new("", "", "empty == empty"),
        new("archivo", "archivo", "igual"),
        new("archivo", "ARCHIVO", "solo mayúsculas"),
        new("straße", "STRASSE", "ß vs SS"),
        new("İstanbul", "istanbul", "Turkish-I")
    ];

    // ---------- Tipos de comparación ----------
    [Params(
        StringComparison.Ordinal,
        StringComparison.OrdinalIgnoreCase,
        StringComparison.InvariantCulture,
        StringComparison.InvariantCultureIgnoreCase,
        StringComparison.CurrentCulture,
        StringComparison.CurrentCultureIgnoreCase
    )]
    public StringComparison Comparison { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        // Opcional: fija la cultura con BENCH_CULTURE=tr-TR / es-ES / en-US...
        var env = Environment.GetEnvironmentVariable("BENCH_CULTURE") ?? "es-ES";
        if (string.IsNullOrWhiteSpace(env)) return;

        var ci = new CultureInfo(env);
        CultureInfo.CurrentCulture = ci;
        CultureInfo.CurrentUICulture = ci;
    }

    // Baseline: Equals con StringComparison
    [Benchmark(Baseline = true)]
    public bool Equals_WithComparison()
    {
        return string.Equals(Case.A, Case.B, Comparison);
    }

    // Operador == (ordinal, sensible a mayúsculas, sin cultura)
    [Benchmark]
    public bool OperatorEq()
    {
        return Case.A == Case.B;
    }

    // Compare con StringComparison
    [Benchmark]
    public bool Compare_WithComparison()
    {
        return string.Compare(Case.A, Case.B, Comparison) == 0;
    }

    // ---------- Casos (pares de strings) ----------
    public record Pair(string? A, string? B, string Label)
    {
        public override string ToString()
        {
            return Label;
            // así se ve bonito en la tabla
        }
    }
}