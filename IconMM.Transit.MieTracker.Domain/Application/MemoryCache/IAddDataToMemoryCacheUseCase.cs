namespace IconMM.Transit.MieTracker.Domain.Application.MemoryCache;

public interface IAddDataToMemoryCacheUseCase
{
    Task ExecuteAsync<T>(string key, T entity, int expirationInMinutes);
}