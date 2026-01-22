using Artifact.Transit.Logging;
using IconMM.Transit.MieTracker.Application;
using IconMM.Transit.MieTracker.Infrastructure.Cache.Repository;
using IconMM.Transit.MieTracker.Infrastructure.ChangeSteam;
using IconMM.Transit.MieTracker.Infrastructure.Messaging;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository;
using Serilog;

namespace IconMM.Transit.MieTracker.Host.Connector.Configuration;

public static class BuilderConfiguration
{
    public static WebApplicationBuilder ConfigureBuilder(this WebApplicationBuilder builder)
    {
        builder.Configuration.AddAppsettingsConfiguration();
        builder.Configuration.AddConfigurationHandler();

        builder.AddSerilogLogging("Connector", opt =>
        {
            opt.BasePath = builder.Configuration["SerilogConfiguration:PathLog"]!;
            opt.FlushToDiskInterval = TimeSpan.FromSeconds(1);
            opt.Rolling = RollingInterval.Day;
            opt.RollOnFileSizeLimit = true;
            
            // NO loguear "Audit" en consola (solo en archivo)
            opt.ConsoleExclusionFilters.Add("Audit");
            opt.FileExclusionFilters.Add("Audit");
            
            opt.ConsoleExclusionFilters.Add("Microsoft.Hosting.Lifetime");
            opt.ConsoleExclusionFilters.Add("Microsoft.AspNetCore.Hosting");
            opt.ConsoleExclusionFilters.Add("Microsoft.AspNetCore.Server.Kestrel");
    
            // Archivo separado para auditoría
            opt.FilteredSinks.Add(new FilteredFileSink
            {
                FilePath = builder.Configuration["SerilogConfiguration:PathLog"]!,
                FileName = "Connector_Audit.log",
                SourceContextFilters = ["Audit"], // Solo logs con categoría "Audit"
                Rolling = RollingInterval.Day
            });
        });

        builder.AddOpenTelemetryConfiguration();
        builder.Services.AddHealthChecks();

        builder.Services.AddMongoRepository(builder.Configuration);
        builder.Services.AddConnectorApplication();
        builder.Services.AddMongoQueryService();
        builder.Services.AddMessagingExtension();
        builder.Services.AddChangeStream();
        builder.Services.AddCacheRepository();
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