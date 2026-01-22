using IconMM.Transit.MieTracker.Domain.Application.Init;

namespace IconMM.Transit.MieTracker.Host.MieSimulator.Configurations;

public static class BackgroundTaskConfiguration
{
    public static void AddBackgroundTask(this WebApplication app)
    {
        var lifetime = app.Lifetime;

        lifetime.ApplicationStarted.Register(() =>
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("InitBackground");
                    logger.LogInformation("MieSimulator arrancando…");
                    using (var scope = app.Services.CreateScope())
                    {
                        var init = scope.ServiceProvider.GetRequiredService<IInitMieSimulatorUseCase>();
                        await init.ExecuteAsync();
                    }

                    logger.LogInformation("MieSimulator finalizó.");
                }
                catch (Exception ex)
                {
                    var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("InitBackground");
                    logger.LogError(ex, "Fallo en MieSimulator");
                    throw;
                }
            }, lifetime.ApplicationStopping);
        });
    }
}