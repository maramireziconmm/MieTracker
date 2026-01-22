using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;
using Bogus;
using IconMM.Artifact.CoreDomainComponents.Utils;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
[SimpleJob(RuntimeMoniker.Net90, warmupCount: 0, iterationCount: 1, launchCount: 1)]
public class MongoFramesBench
{
    private readonly string _collectionName = "Benchmark_frames";

    private List<FrameDto> _batchAllUnique = default!;
    private List<FrameDto> _batchWithDuplicates = default!;

    private IMongoClient _client = default!;
    private IMongoCollection<FrameDto> _coll = default!;
    private IMongoDatabase _db = default!;
    private List<FrameDto> _preExisting = default!;

    [Params(66)] public int DuplicatePercent;

    [Params(250_000)] public int N;

    [GlobalSetup]
    public void GlobalSetup()
    {
        var conn = Environment.GetEnvironmentVariable("MONGO_CONN") ??
                   "mongodb://root:Iconmm2k8@192.168.60.159:27017,192.168.60.159:27018,192.168.60.159:27019/admin?replicaSet=rs0";
        var dbName = Environment.GetEnvironmentVariable("MONGO_DB") ?? "mie-tracking";

        _client = new MongoClient(conn);
        _db = _client.GetDatabase(dbName);
        _coll = _db.GetCollection<FrameDto>(_collectionName);

        // 1) Datos todos únicos
        _batchAllUnique = GenerateFrames(N, 100);

        // 2) Base preexistente y batch mixto (dup % duplicados + resto nuevos)
        _preExisting = GenerateFrames(N, 2001);

        var dupCount = Math.Clamp(DuplicatePercent * N / 100, 0, N);
        var duplicates = _preExisting.Take(dupCount).Select(d => new FrameDto
        {
            Id = ObjectId.GenerateNewId(),
            Content = d.Content,
            Hash = d.Hash, // mismo hash => duplicado real
            CreatedAt = DateTime.UtcNow,
            MieId = d.MieId
        }).ToList();

        var fresh = GenerateFrames(N - dupCount, 2002);

        // Asegurar que los "fresh" no colisionan con la base
        var existingHashes = new HashSet<string>(_preExisting.Select(x => x.Hash));
        foreach (var f in fresh)
            while (!existingHashes.Add(f.Hash))
                f.Hash = Crypto.GetHashSha256(f.Content + Guid.NewGuid().ToString("N"));

        _batchWithDuplicates = new List<FrameDto>(N);
        _batchWithDuplicates.AddRange(duplicates);
        _batchWithDuplicates.AddRange(fresh);
    }

    private static List<FrameDto> GenerateFrames(int n, int seed)
    {
        Randomizer.Seed = new Random(seed);
        var faker = new Faker<FrameDto>("es")
            .RuleFor(x => x.Id, _ => ObjectId.GenerateNewId())
            .RuleFor(x => x.Content, f => f.Lorem.Sentence(12))
            .RuleFor(x => x.MieId, _ => ObjectId.GenerateNewId().ToString())
            .RuleFor(x => x.CreatedAt, f => f.Date.RecentOffset(14).DateTime)
            .FinishWith((_, x) => x.Hash = Crypto.GetHashSha256(x.Content));
        return faker.Generate(n);
    }

    private async Task ResetCollection()
    {
        await _db.DropCollectionAsync(_collectionName); // limpio (sin índices)
        _coll = _db.GetCollection<FrameDto>(_collectionName);
        var idx = Builders<FrameDto>.IndexKeys.Ascending(x => x.Hash);
        await _coll.Indexes.CreateOneAsync(new CreateIndexModel<FrameDto>(idx,
            new CreateIndexOptions { Unique = true, Name = "UX_hash" }));
    }

    [Benchmark(Description = "Pre-check $in en lote + InsertMany solo nuevos")]
    public async Task BatchPrecheck_Then_InsertMany()
    {
        await ResetCollection();
        await _coll.InsertManyAsync(_preExisting, new InsertManyOptions { IsOrdered = false });

        // 1) Recojo todos los hashes existentes por chunks (evita >16MB)
        var existing = new HashSet<string>();
        const int chunkSize = 50_000; // ajusta si hace falta
        foreach (var chunk in _batchWithDuplicates.Select(d => d.Hash).Chunk(chunkSize))
        {
            var found = await _coll
                .Find(Builders<FrameDto>.Filter.In(x => x.Hash, chunk))
                .Project(x => x.Hash)
                .ToListAsync();
            existing.UnionWith(found);
        }

        // 2) Me quedo solo con los nuevos
        var toInsert = _batchWithDuplicates.Where(d => !existing.Contains(d.Hash)).ToList();
        if (toInsert.Count == 0) return;

        // 3) Inserto en bloque
        try
        {
            await _coll.InsertManyAsync(toInsert, new InsertManyOptions { IsOrdered = false });
        }
        catch (MongoBulkWriteException<FrameDto> ex) when (ex.WriteErrors.Any(e => e.Code == 11000))
        {
        }
    }


    [Benchmark(Description = "InsertMany directo")]
    public async Task InsertMany_Direct_WithDuplicates()
    {
        await ResetCollection();
        await _coll.InsertManyAsync(_preExisting, new InsertManyOptions { IsOrdered = false });

        var chunkSize = 50_000; // ajusta si hace falta
        foreach (var chunk in _batchAllUnique.Chunk(chunkSize))
            try
            {
                await _coll.InsertManyAsync(chunk, new InsertManyOptions { IsOrdered = false });
            }
            catch (MongoBulkWriteException<FrameDto> ex) when (ex.WriteErrors.Any(e => e.Code == 11000))
            {
            }
    }

    [Benchmark(Description = "Find antes de Insert (per-item)")]
    public async Task FindThenInsert_PerItem_WithDuplicates()
    {
        await ResetCollection();
        await _coll.InsertManyAsync(_preExisting, new InsertManyOptions { IsOrdered = false });

        foreach (var doc in from doc in _batchWithDuplicates
                 let exists = _coll.Find(x => x.Hash == doc.Hash).Limit(1).Any()
                 where !exists
                 select doc)
            try
            {
                await _coll.InsertOneAsync(doc);
            }
            catch (MongoWriteException ex) when (ex.WriteError?.Code == 11000)
            {
            }
    }
}