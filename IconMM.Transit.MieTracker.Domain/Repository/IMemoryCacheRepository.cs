namespace IconMM.Transit.MieTracker.Domain.Repository;

public interface IMemoryCacheRepository
{
    Task Add<T>(string key, T entity, int absoluteExpirationRelativeToNowInMinutes);
    Task<T?> Get<T>(string key);
}