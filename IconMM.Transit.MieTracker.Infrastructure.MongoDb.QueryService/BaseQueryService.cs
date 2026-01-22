using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService;

public abstract class BaseQueryService
{
    protected readonly IMongoDatabase MongoDatabase;

    protected BaseQueryService(IMongoDatabase mongoDatabase)
    {
        MongoDatabase = mongoDatabase;
    }

    protected IMongoCollection<T> GetCollection<T>(string collectionName)
    {
        return MongoDatabase.GetCollection<T>(collectionName);
    }
}