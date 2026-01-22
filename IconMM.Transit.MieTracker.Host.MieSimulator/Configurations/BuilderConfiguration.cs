using IconMM.Transit.MieTracker.Application;
using IconMM.Transit.MieTracker.Infrastructure.Cache.Repository;
using IconMM.Transit.MieTracker.Infrastructure.Messaging;

namespace IconMM.Transit.MieTracker.Host.MieSimulator.Configurations;

public static class BuilderConfiguration
{
    public static WebApplicationBuilder ConfigureBuilder(this WebApplicationBuilder builder)
    {
        builder.Configuration.AddConfigurationHandler();
        builder.Services.AddMieSimulatorMessagingExtension();
        builder.Services.AddMieSimulatorApplication();
        builder.Services.AddCacheRepository();

        builder.Services.AddHealthChecks();
        builder.AddOpenTelemetryConfiguration();

        builder.AddSerilogConfiguration();
        builder.ConfigureKestrel();

        return builder;
    }

    private static void ConfigureKestrel(this WebApplicationBuilder builder)
    {
        builder.WebHost.ConfigureKestrel((ctx, kestrel) =>
        {
            kestrel.Configure(ctx.Configuration.GetSection("Kestrel"));
        });
    }
}