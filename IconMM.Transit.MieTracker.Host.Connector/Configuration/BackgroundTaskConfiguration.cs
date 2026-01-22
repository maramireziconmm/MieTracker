using IconMM.Transit.MieTracker.Domain.Application.Init;

namespace IconMM.Transit.MieTracker.Host.Connector.Configuration;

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
                    logger.LogInformation("InitConnector arrancando…");

                    var init = app.Services.GetRequiredService<IInitConnectorUseCase>();
                    await init.ExecuteAsync();

                    logger.LogInformation("InitConnector finalizó.");
                }
                catch (Exception ex)
                {
                    var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("InitBackground");
                    logger.LogError(ex, "Fallo en InitConnector");
                    throw;
                }
            }, lifetime.ApplicationStopping);
        });
    }
}