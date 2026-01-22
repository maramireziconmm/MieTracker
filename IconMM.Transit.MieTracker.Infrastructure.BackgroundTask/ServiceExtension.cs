using Hangfire;
using Hangfire.MemoryStorage;
using IconMM.Transit.MieTracker.Domain.BackgroundTask;
using IconMM.Transit.MieTracker.Infrastructure.BackgroundTask.Hangfire;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace IconMM.Transit.MieTracker.Infrastructure.BackgroundTask;

public static class ServiceExtension
{
    public static IServiceCollection AddBackgroundTask(this IServiceCollection services)
    {
        services.AddHangfire(configuration => configuration
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseMemoryStorage()
        );

        services.AddHangfireServer(options =>
        {
            options.WorkerCount = Environment.ProcessorCount;
            options.ServerName = "mie-tracking";
        });

        services
            .AddHealthChecks()
            .AddHangfire(opt =>
                {
                    opt.MaximumJobsFailed = 5;
                    opt.MinimumAvailableServers = 1;
                },
                "Hangfire-server",
                timeout: TimeSpan.FromSeconds(5),
                failureStatus: HealthStatus.Unhealthy,
                tags: ["hangfire", "background-task"]
            );

        services.AddScoped<IJobScheduler, JobScheduler>();
        return services;
    }

    public static WebApplication AddHangfireScheduler(this WebApplication app)
    {
        app.UseHangfireDashboard();
        return app;
    }
}