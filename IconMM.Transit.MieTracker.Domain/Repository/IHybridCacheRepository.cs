namespace IconMM.Transit.MieTracker.Domain.Repository;

public interface IHybridCacheRepository
{
    // Task<List<MieEntity>?> GetAsync(string key, CancellationToken cancellationToken = default);
    // Task<IConnection?> GetAsync(string key, Func<Task<IConnection>> factory, CancellationToken cancellationToken = default);
    Task<T?> GetOrCreateAsync<T>(string key,
        Func<Task<T>> factory,
        TimeSpan expiration,
        string[] tags,
        CancellationToken cancellationToken = default);
}