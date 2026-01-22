using IconMM.Transit.MieTracker.Application;
using IconMM.Transit.MieTracker.Infrastructure.ChangeSteam;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository;

namespace IconMM.Transit.MieTracker.Host.Analyzer.Configuration;

public static class BuilderConfiguration
{
    public static WebApplicationBuilder ConfigureBuilder(this WebApplicationBuilder builder)
    {
        builder.Configuration.AddConfigurationHandler();

        builder.AddSerilogConfiguration();

        builder.AddOpenTelemetryConfiguration();
        builder.Services.AddHealthChecks();

        builder.Services.AddMongoRepository(builder.Configuration);
        builder.Services.AddAnalyzerApplication();
        builder.Services.AddMongoQueryService();
        builder.Services.AddChangeStream();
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