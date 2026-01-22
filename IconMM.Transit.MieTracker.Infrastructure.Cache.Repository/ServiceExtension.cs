using IconMM.Transit.MieTracker.Domain.Repository;
using IconMM.Transit.MieTracker.Infrastructure.Cache.Repository.HybridCache;
using IconMM.Transit.MieTracker.Infrastructure.Cache.Repository.MemoryCache;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;

namespace IconMM.Transit.MieTracker.Infrastructure.Cache.Repository;

public static class ServiceExtension
{
    public static IServiceCollection AddCacheRepository(this IServiceCollection services)
    {
        services.AddHybridCache();

        services.AddSingleton<IMemoryCache>(sp => new Microsoft.Extensions.Caching.Memory.MemoryCache(
            new MemoryCacheOptions
            {
                ExpirationScanFrequency = TimeSpan.FromSeconds(10)
            }));

        services
            .AddSingleton<IHybridCacheRepository, HybridHybridCacheRepository>()
            .AddSingleton<IMemoryCacheRepository, MemoryCacheRepository>();

        return services;
    }
}