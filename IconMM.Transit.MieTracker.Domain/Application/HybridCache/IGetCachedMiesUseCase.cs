namespace IconMM.Transit.MieTracker.Domain.Application.HybridCache;

public interface IGetCachedValueByKeyUseCase
{
    Task<List<T>> ExecuteAsync<T>(string key,
        string[] tags,
        Func<Task<List<T>>> factory,
        CancellationToken cancellationToken);
}