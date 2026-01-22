using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace IconMM.Transit.MieTracker.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net90, 1, 1, 3)]
public class TypeCheckBench
{
    public TypeCheckBench(object value, int iterations)
    {
        Value = value;
        Iterations = iterations;
    }

    // Casos: diferentes tipos de objeto
    [ParamsSource(nameof(Objects))] private object Value { get; }

    public static IEnumerable<object> Objects =>
    [
        "hello", // string
        42, // int
        3.14, // double
        new() // otro
    ];

    [Params(10_000_000)] private int Iterations { get; }

    // 🔹 1. If clásico con "is"
    [Benchmark(Baseline = true)]
    public int IfIsType()
    {
        var sum = 0;
        for (var i = 0; i < Iterations; i++)
            if (Value is string s) sum += s.Length;
            else if (Value is int n) sum += n;
            else if (Value is double d) sum += (int)d;
            else sum += 1;
        return sum;
    }

    // 🔹 2. Switch con pattern matching
    [Benchmark]
    public int SwitchPattern()
    {
        var sum = 0;
        for (var i = 0; i < Iterations; i++)
            switch (Value)
            {
                case string s:
                    sum += s.Length;
                    break;
                case int n:
                    sum += n;
                    break;
                case double d:
                    sum += (int)d;
                    break;
                default:
                    sum += 1;
                    break;
            }

        return sum;
    }

    // 🔹 3. Switch expression moderno
    [Benchmark]
    public int SwitchExpression()
    {
        var sum = 0;
        for (var i = 0; i < Iterations; i++)
            sum += Value switch
            {
                string s => s.Length,
                int n => n,
                double d => (int)d,
                _ => 1
            };
        return sum;
    }
}