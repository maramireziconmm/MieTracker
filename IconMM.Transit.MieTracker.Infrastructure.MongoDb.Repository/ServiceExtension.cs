using IconMM.Artifact.CoreDomainComponents.Utils;
using IconMM.Transit.MieTracker.Domain.Repository;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository._Migrations;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.ControlPoint;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.CvStep;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.ErrorFrame;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.Frame;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.GarageLockIn;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.Journey;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.JourneyRoute;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.Mie;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.TableSyncStatus;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.TempTrain;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.Track;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.Train;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.TrainRoute;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.Trigger;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository;

public static class ServiceExtension
{
    public static IServiceCollection AddMongoRepository(this IServiceCollection services,
        IConfiguration config)
    {
        var connectionStringEncrypted = config.GetConnectionString("Mongo")!;

        var userName = Crypto.DecipherIcon(config["MongoSettings:UserName"]!);
        var password = Crypto.DecipherIcon(config["MongoSettings:Password"]!);

        var connectionString = connectionStringEncrypted
            .Replace("{UserName}", userName)
            .Replace("{Password}", password);

        services.AddSingleton<IMongoClient>(_ =>
        {
            BsonSerializer.RegisterSerializer(typeof(DateTime), new DateTimeSerializer(DateTimeKind.Local));

            var url = new MongoUrl(connectionString);
            var settings = MongoClientSettings.FromUrl(url);

            settings.ServerSelectionTimeout = TimeSpan.FromSeconds(30); // << NO 3s
            settings.ConnectTimeout = TimeSpan.FromSeconds(5);
            settings.SocketTimeout = Timeout.InfiniteTimeSpan; // long-poll sin cortar
            settings.HeartbeatInterval = TimeSpan.FromSeconds(10);
            settings.RetryWrites = true;

            return new MongoClient(settings);
        });

        services.AddSingleton<IMongoDatabase>(sp =>
        {
            var client = sp.GetRequiredService<IMongoClient>();
            var dbName = config["MongoSettings:DatabaseName"]!;
            return client.GetDatabase(dbName);
        });

        services.AddSingleton(sp =>
        {
            var client = sp.GetRequiredService<IMongoClient>();
            var dbName = config["MongoSettings:DatabaseName"]!;
            var migrationsPath = Path.Combine(AppContext.BaseDirectory, "_Migrations", "Scripts");
            return new MongoMigrationRunner(client, dbName, migrationsPath: migrationsPath,
                logger: sp.GetRequiredService<ILogger<MongoMigrationRunner>>());
        });

        services.AddHostedService(sp => sp.GetRequiredService<MongoMigrationRunner>());

        services
            .AddHealthChecks()
            .AddMongoDb(
                sp => sp.GetRequiredService<IMongoDatabase>().Client,
                sp =>
                    sp.GetRequiredService<IConfiguration>()["MongoSettings:DatabaseName"]!,
                "mongo-replica-set-1",
                HealthStatus.Unhealthy,
                ["db", "mongo", "replica-set"]
            );

        services
            .AddScoped<ITempTrainRepository, TempTrainRepository>()
            .AddScoped<IMieRepository, MieRepository>()
            .AddSingleton<IFrameRepository, FrameRepository>()
            .AddScoped<ITableSyncStatusRepository, TableSyncStatusRepository>()
            .AddScoped<ITriggerRepository, TriggerRepository>()
            .AddScoped<IControlPointRepository, ControlPointRepository>()
            .AddScoped<IJourneyRepository, JourneyRepository>()
            .AddScoped<IJourneyRouteRepository, JourneyRouteRepository>()
            .AddScoped<ITrackRepository, TrackRepository>()
            .AddScoped<ITrainRepository, TrainRepository>()
            .AddScoped<ITrainRouteRepository, TrainRouteRepository>()
            .AddScoped<IGarageLockInRepository, GarageLockInRepository>()
            .AddScoped<ITempTrainRepository, TempTrainRepository>()
            .AddScoped<ICvStepRepository, CvStepRepository>()
            .AddScoped<IErrorFrameRepository, ErrorFrameRepository>();

        return services;
    }
}