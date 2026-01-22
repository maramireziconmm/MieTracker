using System.Runtime.CompilerServices;
using System.Threading.Channels;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace IconMM.Transit.MieTracker.Benchmarks;

public sealed class Payload
{
    public int A;
    public int B;
}

public sealed class EventBus
{
    public event Action<Payload>? OnChangeReceived;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Publish(Payload p)
    {
        OnChangeReceived?.Invoke(p);
    }
}

public enum ProduceMode
{
    Reused, // reutiliza objetos: mide latencia/handoff “puro”
    Alloc // aloca 1 objeto por mensaje: mide memoria y GC realistas
}

[SimpleJob(RuntimeMoniker.Net90, 1, 1, 5)]
[MemoryDiagnoser] // mide bytes asignados + Gen0/Gen1/Gen2
[ThreadingDiagnoser] // hilos/locks útiles para channels
public class ChannelVsEventsBench
{
    // ============ Infraestructura ============
    private EventBus _bus = default!;

    private Payload[] _pool = default!;

    // ============ Parámetros ============
    // Ahora se leen de ENV VARS con ParamsSource (fallback a valores por defecto)
    [ParamsSource(nameof(SubscribersValues))]
    public int Subscribers { get; set; }

    [ParamsSource(nameof(MessageCountValues))]
    public int MessageCount { get; set; }

    [ParamsSource(nameof(CapacityValues))] public int Capacity { get; set; }

    [ParamsSource(nameof(ReadersValues))] public int Readers { get; set; }

    [ParamsSource(nameof(ProducerModeValues))]
    public ProduceMode ProducerMode { get; set; }

    [ParamsSource(nameof(WorkCyclesValues))]
    public int WorkCycles { get; set; }

    // ======= Fuentes (leyendo env vars) =======
    // SUBS, MSGS, CAPACITY, READERS, MODE, WORK
    public IEnumerable<int> SubscribersValues => GetIntList("SUBS", new[] { 1, 4 });
    public IEnumerable<int> MessageCountValues => GetIntList("MSGS", new[] { 100_000 });
    public IEnumerable<int> CapacityValues => GetIntList("CAPACITY", new[] { 512, 4096 });
    public IEnumerable<int> ReadersValues => GetIntList("READERS", new[] { 1, 4 });

    public IEnumerable<ProduceMode> ProducerModeValues =>
        GetEnumList("MODE", new[] { ProduceMode.Reused, ProduceMode.Alloc });

    public IEnumerable<int> WorkCyclesValues => GetIntList("WORK", new[] { 0, 10 });

    private static IEnumerable<int> GetIntList(string key, int[] defaults)
    {
        var v = Environment.GetEnvironmentVariable(key);
        if (string.IsNullOrWhiteSpace(v)) return defaults;
        return v.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse);
    }

    private static IEnumerable<T> GetEnumList<T>(string key, T[] defaults) where T : struct, Enum
    {
        var v = Environment.GetEnvironmentVariable(key);
        if (string.IsNullOrWhiteSpace(v)) return defaults;
        return v.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(s => (T)Enum.Parse(typeof(T), s, true));
    }

    [GlobalSetup]
    public void Setup()
    {
        // Prepara un pool si se usa modo reutilizado
        _pool = new Payload[MessageCount];
        for (var i = 0; i < _pool.Length; i++)
            _pool[i] = new Payload { A = i, B = i + 1 };

        _bus = new EventBus();
        for (var i = 0; i < Subscribers; i++)
            _bus.OnChangeReceived += HandleEvent;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void HandleEvent(Payload p)
    {
        // Trabajo sintético (muy pequeño) para simular handler barato
        var a = p.A;
        for (var i = 0; i < WorkCycles; i++)
            a = unchecked(a + i * 31);
        if (a == int.MinValue) GC.KeepAlive(p);
    }

    // =================== EVENTOS ===================

    [Benchmark(Baseline = true, Description = "Event (sync, N subscribers)")]
    public void Event_Sync()
    {
        if (ProducerMode == ProduceMode.Reused)
            for (var i = 0; i < MessageCount; i++)
                _bus.Publish(_pool[i]);
        else // Alloc
            for (var i = 0; i < MessageCount; i++)
            {
                var p = new Payload { A = i, B = i + 1 }; // aloca por mensaje
                _bus.Publish(p);
            }
    }

    // =================== CHANNELS ===================

    [Benchmark(Description = "Channel (bounded, DropOldest)")]
    public void Channel_Bounded_DropOldest()
    {
        RunChannelBenchmark(BoundedChannelFullMode.DropOldest, false);
    }

    [Benchmark(Description = "Channel (bounded, Wait/backpressure)")]
    public void Channel_Bounded_Wait()
    {
        RunChannelBenchmark(BoundedChannelFullMode.Wait, true);
    }

    // Núcleo común de medición para Channels
    private void RunChannelBenchmark(BoundedChannelFullMode mode, bool requireAllProcessed)
    {
        var opts = new BoundedChannelOptions(Capacity)
        {
            SingleWriter = true,
            SingleReader = Readers == 1,
            FullMode = mode
        };

        var chan = Channel.CreateBounded<Payload>(opts);
        long processed = 0;

        // Lanza N lectores concurrentes
        var readers = new Task[Readers];
        for (var i = 0; i < Readers; i++)
            readers[i] = Task.Run(() => ConsumeAllAsync(
                chan.Reader,
                () => Interlocked.Increment(ref processed),
                WorkCycles));

        // Productor
        var writer = chan.Writer;

        if (ProducerMode == ProduceMode.Reused)
        {
            for (var i = 0; i < MessageCount; i++)
                if (!writer.TryWrite(_pool[i]))
                    writer.WriteAsync(_pool[i]).AsTask().GetAwaiter().GetResult();
        }
        else // Alloc por mensaje
        {
            for (var i = 0; i < MessageCount; i++)
            {
                var p = new Payload { A = i, B = i + 1 }; // aloca por mensaje
                if (!writer.TryWrite(p))
                    writer.WriteAsync(p).AsTask().GetAwaiter().GetResult();
            }
        }

        // Cierra escritor y espera drenaje de lectores
        writer.TryComplete();
        Task.WhenAll(readers).GetAwaiter().GetResult();

        // Validación de resultados
        if (requireAllProcessed)
        {
            if (processed != MessageCount)
                throw new InvalidOperationException(
                    $"Backpressure debía procesar todo: processed={processed}, expected={MessageCount}");
        }
        else
        {
            // DropOldest puede descartar; debe procesar > 0
            if (processed <= 0)
                throw new InvalidOperationException("DropOldest no procesó elementos.");
        }
    }

    private static async Task ConsumeAllAsync(
        ChannelReader<Payload> reader,
        Action onItem,
        int workCycles)
    {
        await foreach (var item in reader.ReadAllAsync().ConfigureAwait(false))
        {
            // Trabajo sintético “barato” (igual al de eventos)
            var a = item.A;
            for (var i = 0; i < workCycles; i++)
                a = unchecked(a + i * 31);
            if (a == int.MinValue) GC.KeepAlive(item);

            onItem();
        }
    }
}