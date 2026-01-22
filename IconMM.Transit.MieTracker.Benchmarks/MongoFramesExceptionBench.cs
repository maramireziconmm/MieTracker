using System.Collections.Concurrent;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;
using Bogus;
using IconMM.Artifact.CoreDomainComponents.Utils;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Bson;
using MongoDB.Driver;

// Crypto.GetHashSha256

namespace IconMM.Transit.MieTracker.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
[ThreadingDiagnoser] // para ver el tiempo de GC
[GcForce] // GC completo entre iteraciones para aislar alocaciones del benchmark
[BaselineColumn]
[SimpleJob(RuntimeMoniker.Net90, warmupCount: 0, iterationCount: 1, launchCount: 1)]
public class MongoFramesExceptionBench
{
    private readonly Dictionary<int, List<FrameDto>> _batchesByPercent = new(); // lote por % dup
    private readonly string _collectionName = "Benchmark_frames";

    [Params(99)] private readonly int DuplicatePercent;

    private IMongoClient _client = default!;
    private IMongoCollection<FrameDto> _coll = default!;
    private IMongoDatabase _db = default!;

    private List<FrameDto> _preExisting = default!; // base ya en DB antes del test
    private List<FrameDto> _selectedBatch = default!; // lote a usar en esta iteración

    [Params(250_000)] public int N;

    public MongoFramesExceptionBench(int duplicatePercent)
    {
        DuplicatePercent = duplicatePercent;
    }

    [GlobalSetup]
    public void GlobalSetup()
    {
        var conn = Environment.GetEnvironmentVariable("MONGO_CONN") ??
                   "mongodb://root:Iconmm2k8@192.168.60.159:27017,192.168.60.159:27018,192.168.60.159:27019/admin?replicaSet=rs0";
        var dbName = Environment.GetEnvironmentVariable("MONGO_DB") ?? "mie-tracking";

        _client = new MongoClient(conn);
        _db = _client.GetDatabase(dbName);
        _coll = _db.GetCollection<FrameDto>(_collectionName);

        // 1) Genera la base preexistente (N docs con hash únicos)
        _preExisting = GenerateFrames(N, 2001);
        EnsureUniqueHashes(_preExisting);

        // 2) Preconstruye los 4 lotes (0/33/66/99) SIN tocarlos después
        foreach (var p in new[] { 0, 33, 66, 99 })
            _batchesByPercent[p] = BuildBatchWithPercentDuplicates(N, p, _preExisting);
    }

    [IterationSetup]
    public void IterationSetup()
    {
        // Re-crear colección e índice único por iteración
        _db.DropCollectionAsync(_collectionName).GetAwaiter().GetResult();

        _coll = _db.GetCollection<FrameDto>(_collectionName);

        var idxUniqueHash = new CreateIndexModel<FrameDto>(
            Builders<FrameDto>.IndexKeys.Ascending(x => x.Hash),
            new CreateIndexOptions { Unique = true, Name = "UX_Hash" });

        var idxCreatedAtHash = new CreateIndexModel<FrameDto>(
            Builders<FrameDto>.IndexKeys.Ascending(x => x.CreatedAt).Ascending(x => x.Hash),
            new CreateIndexOptions { Name = "IX_CreatedAt_Hash" });

        _coll.Indexes.CreateManyAsync([idxUniqueHash, idxCreatedAtHash]).GetAwaiter().GetResult();

        // Selecciona el lote ya generado para el % actual
        _selectedBatch = _batchesByPercent[DuplicatePercent];
    }


    // MÉTRICA: Memoria y tiempo de lanzar excepciones por duplicidad vs no lanzarlas
    [Benchmark(Description = "InsertMany con % duplicados preconstruidos")]
    public async Task InsertMany_WithDuplicates_Prebuilt()
    {
        // Carga base
        await _coll.InsertManyAsync(_preExisting, new InsertManyOptions { IsOrdered = false });

        // Inserta el lote seleccionado (provocará dup o no según %)
        const int chunkSize = 50_000;
        foreach (var chunk in _selectedBatch.Chunk(chunkSize))
            try
            {
                await _coll.InsertManyAsync(chunk, new InsertManyOptions { IsOrdered = false });
            }
            catch (MongoBulkWriteException<FrameDto> ex) when (ex.WriteErrors.Any(e => e.Code == 11000))
            {
                // Swallow: justo lo que queremos medir (alocación + manejo de la excepción)
                // Nota: si quieres ver el coste de inspeccionar errores, puedes sumar ex.WriteErrors.Count, etc.
            }
    }

    [Benchmark(Description = "InsertMany pararelo con % duplicados preconstruidos")]
    public async Task InsertMany_WithDuplicates_Prebuilt_Pararell()
    {
        // Carga base
        await _coll.InsertManyAsync(_preExisting, new InsertManyOptions { IsOrdered = false });

        // Inserta el lote seleccionado (provocará dup o no según %)
        const int chunkSize = 50_000;

        await Parallel.ForEachAsync(_selectedBatch.Chunk(chunkSize), async (chunk, ct) =>
        {
            try
            {
                await _coll.InsertManyAsync(chunk, new InsertManyOptions { IsOrdered = false }, ct);
            }
            catch (MongoBulkWriteException<FrameDto> ex) when (ex.WriteErrors.Any(e => e.Code == 11000))
            {
                // Swallow: justo lo que queremos medir (alocación + manejo de la excepción)
                // Nota: si quieres ver el coste de inspeccionar errores, puedes sumar ex.WriteErrors.Count, etc.
            }
        });
    }

    [Benchmark(Description = "BulkWrite con Upsert + $setOnInsert")]
    public async Task BuldkWrite_With_Upsert_plus_setOnInsert()
    {
        var writeModels = new List<WriteModel<FrameDto>>(_selectedBatch.Count);

        foreach (var doc in _selectedBatch)
        {
            var filter = Builders<FrameDto>.Filter.Eq(x => x.Hash, doc.Hash);

            var update = Builders<FrameDto>.Update
                .SetOnInsert(x => x.Id, doc.Id)
                .SetOnInsert(x => x.Content, doc.Content)
                .SetOnInsert(x => x.MieId, doc.MieId)
                .SetOnInsert(x => x.CreatedAt, doc.CreatedAt)
                .SetOnInsert(x => x.Hash, doc.Hash);

            // Upsert idempotente
            var model = new UpdateOneModel<FrameDto>(filter, update) { IsUpsert = true };
            writeModels.Add(model);
        }

        var bulkOpts = new BulkWriteOptions { IsOrdered = false };
        await _coll.BulkWriteAsync(writeModels, bulkOpts);
    }

    [Benchmark(Description = "BulkWrite con Upsert + $setOnInsert With PararellForEach")]
    public async Task BuldkWrite_With_Upsert_plus_setOnInsert_with_pararellForEach()
    {
        var writeModels = new ConcurrentBag<WriteModel<FrameDto>>();

        Parallel.ForEach(_selectedBatch, doc =>
        {
            var filter = Builders<FrameDto>.Filter.Eq(x => x.Hash, doc.Hash);

            var update = Builders<FrameDto>.Update
                .SetOnInsert(x => x.Id, doc.Id)
                .SetOnInsert(x => x.Content, doc.Content)
                .SetOnInsert(x => x.MieId, doc.MieId)
                .SetOnInsert(x => x.CreatedAt, doc.CreatedAt)
                .SetOnInsert(x => x.Hash, doc.Hash);

            // Upsert idempotente
            var model = new UpdateOneModel<FrameDto>(filter, update) { IsUpsert = true };
            writeModels.Add(model);
        });

        var bulkOpts = new BulkWriteOptions { IsOrdered = false };
        await _coll.BulkWriteAsync(writeModels, bulkOpts);
    }

    [Benchmark(Description = "Who’s missing (ventana) + InsertMany solo nuevos (Current day)")]
    public async Task InsertOnlyNew_byTimeWindow_current_day()
    {
        await _coll.InsertManyAsync(_preExisting, new InsertManyOptions { IsOrdered = false });

        var fromUtc = DateTime.UtcNow.Date;

        var recentHashes = await GetRecentHashesAsync(_coll, fromUtc);

        var newDocs = _selectedBatch.Where(x => !recentHashes.Contains(x.Hash)).ToList();
        if (newDocs.Count == 0) return;

        await Parallel.ForEachAsync(newDocs.Chunk(10_000), async (chunk, ct) =>
        {
            try
            {
                await _coll.InsertManyAsync(chunk, new InsertManyOptions
                {
                    IsOrdered = false,
                    BypassDocumentValidation = true
                }, ct);
            }
            catch (MongoBulkWriteException<FrameDto> ex) when (ex.WriteErrors.Any(e => e.Code == 11000))
            {
                // Muy esporádico: otro productor insertó entre el check y el insert. Ignora y sigue.
            }
        });
    }

    [Benchmark(Description = "Who’s missing (ventana) + InsertMany solo nuevos (Now minus 6h)")]
    public async Task InsertOnlyNew_byTimeWindow_now_mins_6h()
    {
        await _coll.InsertManyAsync(_preExisting, new InsertManyOptions { IsOrdered = false });

        var fromUtc = DateTime.UtcNow.AddHours(-6);

        var recentHashes = await GetRecentHashesAsync(_coll, fromUtc);

        var newDocs = _selectedBatch.Where(x => !recentHashes.Contains(x.Hash)).ToList();
        if (newDocs.Count == 0) return;

        await Parallel.ForEachAsync(newDocs.Chunk(10_000), async (chunk, ct) =>
        {
            try
            {
                await _coll.InsertManyAsync(chunk, new InsertManyOptions
                {
                    IsOrdered = false,
                    BypassDocumentValidation = true
                }, ct);
            }
            catch (MongoBulkWriteException<FrameDto> ex) when (ex.WriteErrors.Any(e => e.Code == 11000))
            {
                // Muy esporádico: otro productor insertó entre el check y el insert. Ignora y sigue.
            }
        });
    }

    // ---------- Helpers ----------

    // Lee Hash recientes usando Find + Project (streaming) para no inflar memoria
    private static async Task<HashSet<string>> GetRecentHashesAsync(
        IMongoCollection<FrameDto> coll, DateTime fromUtc)
    {
        var filter = Builders<FrameDto>.Filter.Gte(x => x.CreatedAt, fromUtc);
        var proj = Builders<FrameDto>.Projection.Include(x => x.Hash).Exclude("_id");

        var set = new HashSet<string>(StringComparer.Ordinal);
        using var cursor = await coll.Find(filter).Project(proj).ToCursorAsync();
        while (await cursor.MoveNextAsync())
            foreach (var raw in cursor.Current)
            {
                // BsonDocument proyectado con solo Hash
                var doc = raw;
                set.Add(doc["hash"].AsString);
            }

        return set;
    }

    private static List<FrameDto> GenerateFrames(int n, int seed)
    {
        var rnd = new Random(seed);
        Randomizer.Seed = new Random(seed);
        var faker = new Faker<FrameDto>("es")
            .RuleFor(x => x.Id, _ => ObjectId.GenerateNewId())
            .RuleFor(x => x.Content, f => f.Lorem.Sentence(12))
            .RuleFor(x => x.MieId, _ => ObjectId.GenerateNewId().ToString())
            .RuleFor(x => x.CreatedAt, _ => RandomTodayUtc(rnd))
            .FinishWith((_, x) => x.Hash = Crypto.GetHashSha256(x.Content));
        return faker.Generate(n);
    }

    private static void EnsureUniqueHashes(List<FrameDto> list)
    {
        var seen = new HashSet<string>(list.Count * 2);
        foreach (var f in list)
            while (!seen.Add(f.Hash))
                f.Hash = Crypto.GetHashSha256(f.Content + Guid.NewGuid().ToString("N"));
    }

    private static DateTime RandomTodayUtc(Random r)
    {
        var start = DateTime.UtcNow.Date; // 00:00 UTC de hoy
        return start.AddMinutes(r.Next(0, 24 * 60)) // minuto del día
            .AddSeconds(r.Next(0, 60)); // segundo
    }

    private static List<FrameDto> BuildBatchWithPercentDuplicates(int n, int percent, List<FrameDto> preExisting)
    {
        if (percent == 0)
        {
            percent += 3000;
            // Todo nuevos y no colisionan con la base
            var fresh = GenerateFrames(n, percent);
            var occupied = new HashSet<string>(preExisting.Select(x => x.Hash));
            foreach (var f in fresh)
                while (!occupied.Add(f.Hash))
                    f.Hash = Crypto.GetHashSha256(f.Content + Guid.NewGuid().ToString("N"));
            return fresh;
        }

        var dupCount = Math.Clamp(percent * n / 100, 0, n);

        // Duplicados: clona Hash (y contenido) de la base para provocar 11000
        var duplicates = preExisting.Take(dupCount)
            .Select(d => new FrameDto
            {
                Id = ObjectId.GenerateNewId(),
                Content = d.Content,
                Hash = d.Hash, // misma clave única
                CreatedAt = DateTime.UtcNow,
                MieId = d.MieId
            })
            .ToList();

        // Resto nuevos sin colisión
        var fresh2 = GenerateFrames(n - dupCount, 4000 + percent);
        var occupiedAll = new HashSet<string>(preExisting.Select(x => x.Hash).Concat(duplicates.Select(x => x.Hash)));
        foreach (var f in fresh2)
            while (!occupiedAll.Add(f.Hash))
                f.Hash = Crypto.GetHashSha256(f.Content + Guid.NewGuid().ToString("N"));

        var batch = new List<FrameDto>(n);
        batch.AddRange(duplicates);
        batch.AddRange(fresh2);
        return batch;
    }
}