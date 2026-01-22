using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.ControlPoint;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.CvRelation;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.GarageLockIn;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.Journey;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.JourneyRoute;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.Mie;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.TableSyncStatus;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.TempTrain;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.Track;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.Train;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.TrainRoute;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.Trigger;
using Microsoft.Extensions.DependencyInjection;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService;

public static class ServiceExtension
{
    public static IServiceCollection AddMongoQueryService(this IServiceCollection services)
    {
        services
            .AddScoped<ICvRelationQueryService, CvRelationQueryService>()
            .AddScoped<IMieQueryService, MieQueryService>()
            .AddScoped<ITableSyncStatusQueryService, TableSyncStatusQueryService>()
            .AddScoped<ITriggerQueryService, TriggerQueryService>()
            .AddScoped<IControlPointQueryService, ControlPointQueryService>()
            .AddScoped<IJourneyQueryService, JourneyQueryService>()
            .AddScoped<IJourneyRouteQueryService, JourneyRouteQueryService>()
            .AddScoped<ITrackQueryService, TrackQueryService>()
            .AddScoped<ITrainQueryService, TrainQueryService>()
            .AddScoped<ITrainRouteQueryService, TrainRouteQueryService>()
            .AddScoped<ITempTrainQueryService, TempTrainQueryService>()
            .AddScoped<IGarageLockInQueryService, GarageLockInQueryService>();

        return services;
    }
}