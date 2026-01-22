using System.Diagnostics;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Benchmarks.FrameBench;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
[SimpleJob(RuntimeMoniker.Net90, warmupCount: 0, iterationCount: 1, launchCount: 1)]
public class MongoFramesPerItemBench
{
    private static readonly byte[] _allTypes = { 1, 2, 4, 5, 6 };
    private readonly string _collectionName = "Processed_frames_35F4269E";
    private readonly char[] _dirs = { '0', '1' };

    // Frame constants
    private readonly string _mie = "MIE1";
    private readonly string[] _objects = { "10", "9", "12" }; // 6 chars
    private readonly string _see = "SEE1";

    // Input domains (edit if you want)
    private readonly string[] _stations = { "BR", "VU", "CF" }; // <= 3 chars

    // Mongo
    private IMongoClient _client = default!;
    private IMongoCollection<FrameDto> _coll = default!;
    private IMongoDatabase _db = default!;
    private ushort _seqStart;

    // [Params((byte)1, (byte)2, (byte)4, (byte)5, (byte)6)]
    public byte EventType; // run once per type

    // ---- Parameters ----
    [Params(100_000)] public int N; // messages per benchmark iteration

    [GlobalSetup]
    public void GlobalSetup()
    {
        var conn = Environment.GetEnvironmentVariable("MONGO_CONN")
                   ?? "mongodb://root:Iconmm2k8@192.168.60.159:27017,192.168.60.159:27018,192.168.60.159:27019";
        var dbName = Environment.GetEnvironmentVariable("MONGO_DB") ?? "mie-tracking";

        _client = new MongoClient(conn);
        _db = _client.GetDatabase(dbName);
        _coll = _db.GetCollection<FrameDto>(_collectionName);

        _seqStart = 1;
    }

    [IterationSetup]
    public void CleanCollectionForThisRun()
    {
        // Clean slate per (N, EventType) run so results are comparable
        _db.DropCollection(_collectionName);
        _coll = _db.GetCollection<FrameDto>(_collectionName);
    }

    [Benchmark(Description = "InsertOneAsync per item (TN/STN/OBJ/DIR varying)")]
    public async Task InsertPerItem()
    {
        var seq = _seqStart;
        var sw = Stopwatch.StartNew();

        await Parallel.ForAsync(0, N, async (i, ct) =>
        {
            // Vary fields deterministically (round-robin)
            var tipo = _allTypes[Random.Shared.Next(_allTypes.Length)];
            var tn = i.ToString().PadLeft(5, '0'); // TN: 00000..(N-1)
            var stn = FrameBuilder.Fix(_stations[i % _stations.Length], 3, false);
            var obj = FrameBuilder.Fix(_objects[i % _objects.Length], 6, false);
            var dir = _dirs[i % _dirs.Length];

            var base64 = FrameBuilder.CrearMensajeBase64(
                tipo,
                _mie,
                _see,
                tn,
                stn,
                obj,
                dir,
                seq++
            );

            var frame = new FrameDto
            {
                Content = base64,
                ClientName = ClientName.AdifMie.ToString(),
                MieId = "68a5a9331079c7632a520b1d"
            };

            var tipoString = tipo switch
            {
                1 => Domain.Enums.EventType.FRAME_ADIF_MIE_REGISTER_TRAIN.ToString(),
                2 => Domain.Enums.EventType.FRAME_ADIF_MIE_UNREGISTER_TRAIN.ToString(),
                4 => Domain.Enums.EventType.FRAME_ADIF_MIE_TRAIN_OCCUPATION.ToString(),
                5 => Domain.Enums.EventType.FRAME_ADIF_MIE_TRAIN_LIBERATION.ToString(),
                6 => Domain.Enums.EventType.FRAME_ADIF_MIE_EVENT_PLATFORM_CHANGE.ToString(),
                _ => "Unknown"
            };

            Console.WriteLine(
                $"[Type {tipoString}] Inserting doc {i + 1}/{N} with TN={tn}, STN={stn}, OBJ={obj}, DIR={dir}");

            await _coll.InsertOneAsync(frame, cancellationToken: ct);
        });

        sw.Stop();
        // Optional: write one sample for sanity (doesn't affect BenchmarkDotNet summary)
        Console.WriteLine($"Inserted {N:n0} docs in {sw.Elapsed.TotalSeconds:n2}s");
    }
}