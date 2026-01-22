namespace IconMM.Transit.MieTracker.Domain.Application.MemoryCache;

public interface IGetCachedDataByKeyUseCase
{
    public Task<T?> ExecuteAsync<T>(string key);
}