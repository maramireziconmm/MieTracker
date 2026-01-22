using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository._Migrations;

public sealed class MongoMigrationRunner : BackgroundService
{
    private readonly IMongoClient _client;
    private readonly IMongoDatabase _db;
    private readonly IMongoCollection<BsonDocument> _executed;
    private readonly ILogger<MongoMigrationRunner> _logger;
    private readonly string _migrationsPath;

    public MongoMigrationRunner(IMongoClient client, string dbName, ILogger<MongoMigrationRunner> logger,
        string? migrationsPath = null)
    {
        _client = client;
        _logger = logger;
        _db = client.GetDatabase(dbName);
        _executed = _db.GetCollection<BsonDocument>("Executed_Migrations");
        _migrationsPath = migrationsPath ?? Path.Combine(AppContext.BaseDirectory, "_Migrations", "Scripts");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await RunAsync(stoppingToken);
    }

    private async Task RunAsync(CancellationToken ct = default)
    {
        if (!Directory.Exists(_migrationsPath))
        {
            _logger.LogError("Migration path: {MigrationPath} not exists", _migrationsPath);
            return;
        }

        var files = Directory.GetFiles(_migrationsPath, "*.json", SearchOption.TopDirectoryOnly)
            .OrderBy(f => f, StringComparer.OrdinalIgnoreCase);

        foreach (var file in files)
        {
            var name = Path.GetFileName(file);
            if (await AlreadyExecutedAsync(name, ct))
            {
                _logger.LogDebug("Script {ScriptName} already executed", name);
                continue;
            }

            var json = await File.ReadAllTextAsync(file, ct);
            var doc = BsonDocument.Parse(json);

            try
            {
                if (doc.Contains("command"))
                {
                    // 1) Comandos: fuera de transacción (createIndexes, collMod, etc.)
                    await RetryAsync(async () =>
                    {
                        var cmd = doc["command"].AsBsonDocument;
                        await _db.RunCommandAsync<BsonDocument>(cmd, cancellationToken: ct);
                    }, ct);
                }
                else if (doc.Contains("operations"))
                {
                    // 2) Operaciones CRUD: dentro de transacción por archivo
                    using var session = await _client.StartSessionAsync(cancellationToken: ct);
                    var txnOptions = new TransactionOptions(
                        ReadConcern.Snapshot,
                        writeConcern: WriteConcern.WMajority,
                        readPreference: ReadPreference.Primary);

                    await TransactWithRetries(async token =>
                    {
                        var ops = doc["operations"].AsBsonArray;
                        foreach (var opVal in ops)
                        {
                            var op = opVal.AsBsonDocument;
                            var coll = _db.GetCollection<BsonDocument>(op["collection"].AsString);
                            var type = op["type"].AsString;

                            switch (type)
                            {
                                case "insertOne":
                                    await coll.InsertOneAsync(session, op["document"].AsBsonDocument,
                                        cancellationToken: token);
                                    break;

                                case "insertMany":
                                    var docs = op["documents"].AsBsonArray.Select(x => x.AsBsonDocument).ToList();
                                    await coll.InsertManyAsync(session, docs, cancellationToken: token);
                                    break;

                                case "updateOne":
                                    await coll.UpdateOneAsync(session, op["filter"].AsBsonDocument,
                                        op["update"].AsBsonDocument,
                                        new UpdateOptions { IsUpsert = op.GetValue("upsert", false).ToBoolean() },
                                        token);
                                    break;

                                case "upsertOne":
                                    await coll.UpdateOneAsync(session, op["filter"].AsBsonDocument,
                                        op["update"].AsBsonDocument,
                                        new UpdateOptions { IsUpsert = true }, token);
                                    break;

                                case "deleteOne":
                                    await coll.DeleteOneAsync(session, op["filter"].AsBsonDocument,
                                        cancellationToken: token);
                                    break;

                                case "bulkWrite":
                                    var models = new List<WriteModel<BsonDocument>>();
                                    foreach (var m in op["models"].AsBsonArray)
                                    {
                                        var mdoc = m.AsBsonDocument;
                                        var kind = mdoc["kind"].AsString;
                                        switch (kind)
                                        {
                                            case "insert":
                                                models.Add(new InsertOneModel<BsonDocument>(mdoc["document"]
                                                    .AsBsonDocument));
                                                break;
                                            case "update":
                                                models.Add(new UpdateOneModel<BsonDocument>(
                                                        mdoc["filter"].AsBsonDocument,
                                                        mdoc["update"].AsBsonDocument)
                                                    { IsUpsert = mdoc.GetValue("upsert", false).ToBoolean() });
                                                break;
                                            case "delete":
                                                models.Add(new DeleteOneModel<BsonDocument>(mdoc["filter"]
                                                    .AsBsonDocument));
                                                break;
                                        }
                                    }

                                    await coll.BulkWriteAsync(session, models, cancellationToken: token);
                                    break;

                                default:
                                    throw new NotSupportedException($"Tipo de operación no soportado: {type}");
                            }
                        }
                    }, session, txnOptions, ct);
                }
                else
                {
                    throw new InvalidOperationException($"Archivo {name}: no contiene 'command' ni 'operations'.");
                }

                await MarkExecutedAsync(name, ct); // se marca solo si todo salió bien

                _logger.LogInformation("Script {ScriptName} executed", name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while executing script {Script}", name);
            }
        }
    }

    private async Task<bool> AlreadyExecutedAsync(string name, CancellationToken ct)
    {
        return await _executed.Find(Builders<BsonDocument>.Filter.Eq("name", name))
            .AnyAsync(ct);
    }

    private async Task MarkExecutedAsync(string name, CancellationToken ct)
    {
        await _executed.InsertOneAsync(new BsonDocument
        {
            { "name", name },
            { "dateUtc", DateTime.UtcNow }
        }, cancellationToken: ct);
    }

    // Reintento genérico (para comandos fuera de transacción)
    private static async Task RetryAsync(Func<Task> action, CancellationToken ct, int maxRetries = 5, int baseMs = 200)
    {
        var attempt = 0;
        while (true)
            try
            {
                await action();
                return;
            }
            catch (MongoException) when (attempt < maxRetries)
            {
                await Task.Delay(baseMs * (int)Math.Pow(2, attempt) + Random.Shared.Next(0, 100), ct);
                attempt++;
                if (attempt == maxRetries) throw;
            }
    }

    // Patrón oficial de reintentos para transacciones
    private static async Task TransactWithRetries(Func<CancellationToken, Task> body,
        IClientSessionHandle session, TransactionOptions options, CancellationToken ct)
    {
        while (true)
            try
            {
                session.StartTransaction(options);
                await body(ct);
                await CommitWithRetry(session, ct);
                break;
            }
            catch (MongoException ex) when (ex.HasErrorLabel("TransientTransactionError"))
            {
                // retry loop completo
                await Task.Delay(200 + Random.Shared.Next(0, 100), ct);
            }
    }

    private static async Task CommitWithRetry(IClientSessionHandle session, CancellationToken ct)
    {
        while (true)
            try
            {
                await session.CommitTransactionAsync(ct);
                break;
            }
            catch (MongoException ex) when (ex.HasErrorLabel("UnknownTransactionCommitResult"))
            {
                // volver a intentar el commit
                await Task.Delay(200 + Random.Shared.Next(0, 100), ct);
            }
    }
}