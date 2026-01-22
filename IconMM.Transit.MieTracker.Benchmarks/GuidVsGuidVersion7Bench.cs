using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace IconMM.Transit.MieTracker.Benchmarks;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net90, warmupCount: 0, iterationCount: 5, launchCount: 1)]
public class GuidVsGuidVersion7Bench
{
    [Benchmark]
    public void Generate_Guid()
    {
        Guid.NewGuid();
    }

    [Benchmark]
    public void Generate_NewGuid7()
    {
        Guid.CreateVersion7();
    }

    [Benchmark]
    public void Generate_Ulid()
    {
        Ulid.NewUlid();
    }

    [Benchmark]
    public void Generate_UlidToGuid()
    {
        Ulid.NewUlid().ToGuid();
    }
}