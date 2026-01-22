using System.Threading.Channels;
using System.Xml.Serialization;
using IconMM.Transit.MieTracker.Application.BackgroundTask;
using IconMM.Transit.MieTracker.Application.ClientEventLogic;
using IconMM.Transit.MieTracker.Application.ControlPoint;
using IconMM.Transit.MieTracker.Application.CtcMessage;
using IconMM.Transit.MieTracker.Application.CtcV2Message.HandleMessageByElement;
using IconMM.Transit.MieTracker.Application.CtcV2Message.HandleMessageByEvent;
using IconMM.Transit.MieTracker.Application.CvRelations;
using IconMM.Transit.MieTracker.Application.CvStep;
using IconMM.Transit.MieTracker.Application.DataSynchronization;
using IconMM.Transit.MieTracker.Application.Frame;
using IconMM.Transit.MieTracker.Application.GarageLockIn;
using IconMM.Transit.MieTracker.Application.HybridCache;
using IconMM.Transit.MieTracker.Application.Init;
using IconMM.Transit.MieTracker.Application.Journey;
using IconMM.Transit.MieTracker.Application.JourneyRoute;
using IconMM.Transit.MieTracker.Application.MemoryCache;
using IconMM.Transit.MieTracker.Application.Messaging;
using IconMM.Transit.MieTracker.Application.Mie;
using IconMM.Transit.MieTracker.Application.MieMessage;
using IconMM.Transit.MieTracker.Application.TableSyncStatus;
using IconMM.Transit.MieTracker.Application.TempTrain;
using IconMM.Transit.MieTracker.Application.Track;
using IconMM.Transit.MieTracker.Application.Train;
using IconMM.Transit.MieTracker.Application.TrainRoute;
using IconMM.Transit.MieTracker.Application.Triggers;
using IconMM.Transit.MieTracker.Domain.Application.BackgroundTask;
using IconMM.Transit.MieTracker.Domain.Application.ClientEventLogic;
using IconMM.Transit.MieTracker.Domain.Application.ControlPoint;
using IconMM.Transit.MieTracker.Domain.Application.CtcMessage;
using IconMM.Transit.MieTracker.Domain.Application.CtcV2Message.HandleMessageByElement;
using IconMM.Transit.MieTracker.Domain.Application.CtcV2Message.HandleMessageByEvent;
using IconMM.Transit.MieTracker.Domain.Application.CvRelation;
using IconMM.Transit.MieTracker.Domain.Application.CvStep;
using IconMM.Transit.MieTracker.Domain.Application.DataSynchronization;
using IconMM.Transit.MieTracker.Domain.Application.Frame;
using IconMM.Transit.MieTracker.Domain.Application.GarageLockIn;
using IconMM.Transit.MieTracker.Domain.Application.HybridCache;
using IconMM.Transit.MieTracker.Domain.Application.Init;
using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Application.JourneyRoute;
using IconMM.Transit.MieTracker.Domain.Application.MemoryCache;
using IconMM.Transit.MieTracker.Domain.Application.Messaging;
using IconMM.Transit.MieTracker.Domain.Application.Mie;
using IconMM.Transit.MieTracker.Domain.Application.MieMessage;
using IconMM.Transit.MieTracker.Domain.Application.TableSyncStatus;
using IconMM.Transit.MieTracker.Domain.Application.TempTrain;
using IconMM.Transit.MieTracker.Domain.Application.Track;
using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Application.Triggers;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.Mmad;
using IconMM.Transit.MieTracker.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace IconMM.Transit.MieTracker.Application;

public static class ServiceExtension
{
    public static IServiceCollection AddConnectorApplication(this IServiceCollection services)
    {
        // Init
        services
            .AddSingleton<IInitConnectorUseCase, InitConnectorUseCase>();

        // Messaging
        services
            .AddScoped<IMessagingSubscriberFactoryUseCase, MessagingSubscriberFactoryUseCase>();

        // Frames
        services
            .AddHostedService<HandleChannelConnectorFrameUseCase>()
            .AddSingleton<IInsertDiaryFrameUseCase, InsertDiaryFrameUseCase>()
            .AddSingleton<IInsertHistoryFrameUseCase, InsertHistoryFrameUseCase>()
            .AddSingleton<IInsertMultipleDiaryFramesUseCase, InsertMultipleDiaryFramesUseCase>()
            .AddSingleton<IInsertMultipleHistoryFramesUseCase, InsertMultipleHistoryFramesUseCase>();

        // Mies
        services
            .AddScoped<IGetMieConfigByNameUseCase, GetMieConfigByNameUseCase>();

        // Cache
        services
            .AddSingleton<IGetCachedDataByKeyUseCase, GetCachedDataByKeyUseCase>()
            .AddSingleton<IAddDataToMemoryCacheUseCase, AddDataToMemoryCacheUseCase>()
            .AddSingleton<IGetCachedValueByKeyUseCase, GetCachedValueByKeyUseCase>();


        return services;
    }

    public static IServiceCollection AddMieSimulatorApplication(this IServiceCollection services)
    {
        // Init
        services
            .AddScoped<IInitMieSimulatorUseCase, InitMieSimulatorUseCase>();

        // Messaging
        services
            .AddScoped<IStartMieTcpClientServerUseCase, StartMieTcpClientServerUseCase>();
        // .AddSingleton<IStartWebSocketServerUseCase, StartWebSocketServerUseCase>()
        // .AddSingleton<IStartSiaWebSocketServerUseCase, StartSiaWebSocketServerUseCase>();

        // Cache
        // services.AddSingleton<IGetCachedDataByKeyUseCase, GetCachedDataByKeyUseCase>()
        //     .AddSingleton<IAddDataToMemoryCacheUseCase, AddDataToMemoryCacheUseCase>()
        //     .AddSingleton<IGetCachedValueByKeyUseCase, GetCachedValueByKeyUseCase>()
        //     .AddScoped<IGetMieByIdUseCase, GetMieByIdUseCase>()
        //     .AddScoped<IGetAllMiesFromMieTrackingUseCase, GetAllMiesFromMieTrackingUseCase>()
        //     .AddScoped<IMessagingSubscriberFactoryUseCase, MessagingSubscriberFactoryUseCase>();

        return services;
    }

    public static IServiceCollection AddWrapperApplication(this IServiceCollection services)
    {
        // Init
        services
            .AddScoped<IInitWrapperUseCase, InitWrapperUseCase>();

        // Frames
        services
            .AddSingleton<IInsertHistoryFrameUseCase, InsertHistoryFrameUseCase>()
            .AddSingleton<IInsertDiaryFrameUseCase, InsertDiaryFrameUseCase>()
            .AddSingleton<IInsertProcessedFrameUseCase, InsertProcessedFrameUseCase>()
            .AddScoped<IMessagingSubscriberFactoryUseCase, MessagingSubscriberFactoryUseCase>();

        // Mies
        services
            .AddScoped<IGetMiesWithThirdPartyPublicationUseCase, GetMiesWithThirdPartyPublicationUseCase>();

        // Messaging
        services
            .AddScoped<IMessagingPublisherFactoryUseCase, MessagingPublisherFactoryUseCase>()
            .AddScoped<IMessagingSubscriberFactoryUseCase, MessagingSubscriberFactoryUseCase>();

        // ChangeStream
        services
            .AddScoped<IHandleWrapperFrameChangeStreamUseCase, HandleWrapperFrameChangeStreamUseCase>()
            .AddScoped<ISuscribeToFrameChangeStreamUseCase, SuscribeToFrameChangeStreamUseCase>();

        // Cache
        services
            .AddSingleton<IGetCachedDataByKeyUseCase, GetCachedDataByKeyUseCase>()
            .AddSingleton<IAddDataToMemoryCacheUseCase, AddDataToMemoryCacheUseCase>()
            .AddSingleton<IGetCachedValueByKeyUseCase, GetCachedValueByKeyUseCase>();

        return services;
    }

    /// <summary>
    ///     Método extensión agregar servicios para Gateway
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddGatewayApplication(this IServiceCollection services)
    {
        // Init
        services
            .AddHostedService<InitGatewayUseCase>();

        // BackgroundTask
        services
            .AddScoped<IEnqueueTaskUseCase, EnqueueTaskUseCase>()
            .AddScoped<IScheduleTaskWithCronUseCase, ScheduleTaskWithCronUseCase>();

        // TableSyncStatus
        services
            .AddScoped<IGetTableSyncStatusByNameUseCase, GetTableSyncStatusByNameUseCase>()
            .AddScoped<IGetAllTableSyncStatusFromTrackingCase, GetAllTableSyncStatusFromTrackingCase>()
            .AddScoped<IGetAllTableSyncStatusFromTransitUseCase, GetAllTableSyncStatusFromTransitUseCase>()
            .AddScoped<IGetTableSyncStatusToSynchronizeUseCase, GetTableSyncStatusToSynchronizeUseCase>()
            .AddScoped<IUpsertMultipleTableSyncStatusUseCase, UpsertMultipleTableSyncStatusUseCase>();

        // Mie
        services
            .AddScoped<IUpsertMultipleMieUseCase, UpsertMultipleMieUseCase>()
            .AddScoped<IDeleteMultipleMiesUseCase, DeleteMultipleMiesUseCase>()
            .AddScoped<IGetMieConfigByNameUseCase, GetMieConfigByNameUseCase>()
            .AddScoped<IGetAllMiesFromTransItUseCase, GetAllMiesFromTransItUseCase>()
            .AddScoped<IGetAllMiesFromMieTrackingUseCase, GetAllMiesFromMieTrackingUseCase>();

        // DataSynchronization
        services
            .AddScoped<ISynchronizeDataUseCase, SynchronizeDataUseCase>()
            .AddScoped<ISynchronizeTriggersUseCase, SynchronizeTriggersUseCase>()
            .AddScoped<ISynchronizeControlPointsUseCase, SynchronizeControlPointsUseCase>()
            .AddScoped<ISynchronizeMiesUseCase, SynchronizeMiesUseCase>()
            .AddScoped<ISynchronizeJourneyRouteUseCase, SynchronizeJourneyRouteUseCase>()
            .AddScoped<ISynchronizeTracksUseCase, SynchronizeTracksUseCase>()
            .AddScoped<ISynchronizeTrainsUseCase, SynchronizeTrainsUseCase>()
            .AddScoped<ISynchronizeTrainRoutesUseCase, SynchronizeTrainRoutesUseCase>()
            .AddScoped<ISynchronizeJourneyUseCase, SynchronizeJourneyUseCase>();

        // Triggers
        services
            .AddScoped<IGetAllTriggersFromTransItUseCase, GetAllTriggersFromTransItUseCase>()
            .AddScoped<IGetAllTriggersFromMieTrackingUseCase, GetAllTriggersFromMieTrackingUseCase>()
            .AddScoped<IUpsertMultipleTriggersUseCase, UpsertMultipleTriggersUseCase>()
            .AddScoped<IDeleteMultipleTriggersUseCase, DeleteMultipleTriggersUseCase>();

        // ControlPoints
        services
            .AddScoped<IGetAllControlPointsFromMieTrackingUseCase, GetAllControlPointsFromMieTrackingUseCase>()
            .AddScoped<IGetAllControlPointsFromTransitUseCase, GetAllControlPointsFromTransitUseCase>()
            .AddScoped<IUpsertMultipleControlPointUseCase, UpsertMultipleControlPointUseCase>()
            .AddScoped<IDeleteMultipleControlPointsUseCase, DeleteMultipleControlPointsUseCase>()
            .AddScoped<IGetControlPointByMieNemonicUseCase, GetControlPointByMieNemonicUseCase>()
            .AddScoped<IGetAllAlternateControlPointNemonicUseCase, GetAllAlternateControlPointNemonicUseCase>();

        // Journey
        services
            .AddScoped<IUpsertMultipleJourneyUseCase, UpsertMultipleJourneyUseCase>()
            .AddScoped<IGetAllJourneyFromTransitUseCase, GetAllJourneyFromTransitUseCase>()
            .AddScoped<IGetAllJourneyFromMieTrackingUseCase, GetAllJourneyFromMieTrackingUseCase>()
            .AddScoped<IDeleteMultipleJourneyUseCase, DeleteMultipleJourneyUseCase>();

        // Trayecto recorrido
        services
            .AddScoped<IDeleteMultipleJourneyRouteUseCase, DeleteMultipleJourneyRouteUseCase>()
            .AddScoped<IGetAllJourneyRoutesFromMieTrackingUseCase, GetAllJourneyRoutesFromMieTrackingUseCase>()
            .AddScoped<IGetAllJourneyRoutesFromTransitUseCase, GetAllJourneyRoutesFromTransitUseCase>()
            .AddScoped<IUpsertMultipleJourneyRouteUseCase, UpsertMultipleJourneyRouteUseCase>();

        // Tracks
        services
            .AddScoped<IDeleteMultipleTrackUseCase, DeleteMultipleTrackUseCase>()
            .AddScoped<IGetAllTracksFromMieTrackingUseCase, GetAllTracksFromMieTrackingUseCase>()
            .AddScoped<IGetAllTracksFromTransitUseCase, GetAllTracksFromTransitUseCase>()
            .AddScoped<IUpsertMultipleTrackUseCase, UpsertMultipleTrackUseCase>();

        // Train
        services
            .AddScoped<IDeleteMultipleTrainUseCase, DeleteMultipleTrainUseCase>()
            .AddScoped<IGetAllTrainsFromMieTrackingUseCase, GetAllTrainsFromMieTrackingUseCase>()
            .AddScoped<IGetAllTrainsFromTransitUseCase, GetAllTrainsFromTransitUseCase>()
            .AddScoped<IUpsertMultipleTrainUseCase, UpsertMultipleTrainUseCase>();

        // Train route
        services
            .AddScoped<IDeleteMultipleTrainRouteUseCase, DeleteMultipleTrainRouteUseCase>()
            .AddScoped<IGetAllTrainRoutesFromMieTrackingUseCase, GetAllTrainRoutesFromMieTrackingUseCase>()
            .AddScoped<IGetAllTrainRoutesFromTransitUseCase, GetAllTrainRoutesFromTransitUseCase>()
            .AddScoped<IUpsertMultipleTrainRouteUseCase, UpsertMultipleTrainRouteUseCase>()
            .AddScoped<IGetAllStreamTrainRoutesFromTransitUseCase, GetAllStreamTrainRoutesFromTransitUseCase>()
            .AddScoped<IGetAllStreamTrainRoutesFromMieTrackingUseCase, GetAllStreamTrainRoutesFromMieTrackingUseCase>();

        return services;
    }

    public static IServiceCollection AddEventTriggerApplication(this IServiceCollection services)
    {
        // Serializers
        services.AddSerializers();

        // ClientEventLogic
        services
            .AddKeyedScoped<IClientEventLogic, MmadCtcV2EventLogic>(ClientName.MmadCtcV2)
            .AddKeyedScoped<IClientEventLogic, AdifSiaEventLogic>(ClientName.AdifSia)
            .AddKeyedScoped<IClientEventLogic, AdifMieEventLogic>(ClientName.AdifMie)
            // .AddKeyedScoped<IClientEventLogic, MmadSieEventLogic>(ClientName.MmadSie)
            .AddKeyedScoped<IClientEventLogic, UnknownEventLogic>(ClientName.Unknown)
            .AddScoped<Func<string, IClientEventLogic>>(sp =>
            {
                return key => sp.GetRequiredKeyedService<IClientEventLogic>(key);
            })
            .AddScoped<IClientEventLogicResolver, ClientEventLogicResolver>()
            .AddScoped<IClientEventLogicHandler, ClientEventLogicHandler>();

        // Init
        services.AddScoped<IInitEventTriggerUseCase, InitEventTriggerUseCase>();

        // Frame
        services
            .AddSingleton<ISuscribeToFrameChangeStreamUseCase, SuscribeToFrameChangeStreamUseCase>()
            .AddSingleton<IDeleteProcessedFramesUseCase, DeleteProcessedFramesUseCase>();

        // Cache
        services
            .AddSingleton<IGetCachedDataByKeyUseCase, GetCachedDataByKeyUseCase>()
            .AddSingleton<IAddDataToMemoryCacheUseCase, AddDataToMemoryCacheUseCase>()
            .AddSingleton<IGetCachedValueByKeyUseCase, GetCachedValueByKeyUseCase>();

        // Mies
        services
            .AddScoped<IGetMieByIdUseCase, GetMieByIdUseCase>()
            .AddScoped<IGetAllMiesFromMieTrackingUseCase, GetAllMiesFromMieTrackingUseCase>()
            .AddScoped<IGetMieByIdUseCase, GetMieByIdUseCase>();

        // Messaging
        services
            .AddScoped<IMessagingPublisherFactoryUseCase, MessagingPublisherFactoryUseCase>()
            .AddScoped<IMessagingSubscriberFactoryUseCase, MessagingSubscriberFactoryUseCase>();

        // Track
        services
            .AddScoped<ICreateTrackUseCase, CreateTrackUseCase>()
            .AddScoped<IGetAllTracksFromMieTrackingUseCase, GetAllTracksFromMieTrackingUseCase>()
            .AddScoped<IGetValidTrackByDenoAndDirUseCase, GetValidTrackByDenoAndDirUseCase>();

        //GarageLockIn
        services
            .AddScoped<IPurgeGarageLockInAndTrainUseCase, PurgeGarageLockInAndTrainUseCase>()
            .AddScoped<IGetGarageLockInByTecnicalKeyDirUseCase, GetGarageLockInByTecnicalKeyDirUseCase>()
            .AddScoped<ICheckTrainGarageLockInUseCase, CheckTrainGarageLockInUseCase>()
            .AddScoped<IDeleteGarageLockInByTechnicalKeyDirUseCase, DeleteGarageLockInByTechnicalKeyDirUseCase>();


        // Trains
        var trainChannel = Channel.CreateBounded<TrainEntryEventEntity>(
            new BoundedChannelOptions(1024)
            {
                SingleReader = true,
                SingleWriter = false,
                FullMode = BoundedChannelFullMode.DropOldest
            });

        services
            // .AddHostedService<TrainDelayBackgroundService>()
            .AddSingleton(trainChannel)
            .AddSingleton<ChannelReader<TrainEntryEventEntity>>(sp =>
                sp.GetRequiredService<Channel<TrainEntryEventEntity>>().Reader)
            .AddSingleton<ChannelWriter<TrainEntryEventEntity>>(sp =>
                sp.GetRequiredService<Channel<TrainEntryEventEntity>>().Writer)
            // .AddSingleton<IManageDynamicTrainDelayUseCase,  ManageDynamicTrainDelayUseCase2>()
            .AddScoped<IPurgeTrainUseCase, PurgeTrainUseCase>()
            .AddScoped<ICheckIfTrainExistsUseCase, CheckIfTrainExistsUseCase>()
            .AddScoped<ICheckIfTrainHasTravellersUseCase, CheckIfTrainHasTravellersUseCase>()
            .AddScoped<ICheckIfHasTransItTriggersUseCase, CheckIfHasTransItTriggersUseCase>()
            .AddScoped<IGetTrainByTechnicalKeyDirAndExternalJourneyIdUseCase,
                GetTrainByTechnicalKeyDirAndExternalJourneyIdUseCase>()
            .AddScoped<IUpdateTrainTechnicalKeyUseCase, UpdateTrainTechnicalKeyUseCase>()
            .AddScoped<IDeleteMultipleTrainUseCase, DeleteMultipleTrainUseCase>()
            .AddScoped<ICheckIfTrainIsInTheLastControlPointUseCase, CheckIfTrainIsInTheLastControlPointUseCase>()
            .AddScoped<ICheckIfTrainHasTravellersUseCase, CheckIfTrainHasTravellersUseCase>()
            .AddScoped<ICreateTrainUseCase, CreateTrainUseCase>()
            .AddScoped<IUpdateCurrentTrainTrackUseCase, UpdateCurrentTrainTrackUseCase>()
            .AddScoped<IGetTrainByTechnicalKeyAndDirUseCase, GetTrainByTechnicalKeyAndDirUseCase>()
            .AddScoped<IGetByTechnicalKeyAndControlPointNemonicUseCase, GetByTechnicalKeyAndControlPointNemonicUseCase>()
            .AddScoped<IGetListByTechnicalKeyAndControlPointNemonicUseCase, GetListByTechnicalKeyAndControlPointNemonicUseCase>();

        // TempTrain
        services
            .AddScoped<ICreateTempTrainUseCase, CreateTempTrainUseCase>()
            .AddScoped<IDeleteTempTrainUseCase, DeleteTempTrainUseCase>()
            .AddScoped<IGetTmpTrainByTechnicalKeyDirAndExternalJourneyIdUseCase,
                GetTmpTrainByTechnicalKeyDirAndExternalJourneyIdUseCase>()
            .AddScoped<IGetIfGotTmpTrainUseCase, GetIfGotTmpTrainUseCase>();

        // Journey
        services
            .AddScoped<IGetJourneyByLineNemonicUseCase, GetJourneyByLineNemonicUseCase>()
            .AddScoped<IGetRouteByExternalJourneIdDirUseCase, GetRouteByExternalJourneIdDirUseCase>()
            .AddScoped<IGetAllJourneyFromMieTrackingUseCase, GetAllJourneyFromMieTrackingUseCase>()
            .AddScoped<IUpsertMultipleJourneyUseCase, UpsertMultipleJourneyUseCase>();
        // Route

        // Control point
        services
            .AddScoped<IGetControlPointByExternalIdUseCase, GetControlPointByExternalIdUseCase>();

        // TrainRoute
        services
            .AddScoped<IGetAllTrainRouteByTechnicalKeyUseCase, GetAllTrainRouteByTechnicalKeyUseCase>()
            .AddScoped<IGetAllTrainRouteByExternalTrainIdUseCase, GetAllTrainRouteByExternalTrainIdUseCase>()
            .AddScoped<IUpdateTechnicalKeyByExternalTrainIdUseCase, UpdateTechnicalKeyByExternalTrainIdUseCase>()
            .AddScoped<IGetRouteByExternalJourneIdDirUseCase, GetRouteByExternalJourneIdDirUseCase>()
            .AddScoped<IUpsertMultipleTrainRouteUseCase, UpsertMultipleTrainRouteUseCase>()
            .AddScoped<IDeleteMultipleTrainRouteUseCase, DeleteMultipleTrainRouteUseCase>()
            .AddScoped<ICreateTrainRouteUseCase, CreateTrainRouteUseCase>();

        // CtcSeMessage
        services
            .AddScoped<IHandleOlCvMessageUseCase, HandleOlCvMessageUseCase>()
            .AddScoped<IHandleTrainRenameMessageUseCase, HandleTrainRenameMessageUseCase>()
            .AddScoped<IHandleTrainTeardownUseCase, HandleTrainTeardownUseCase>()
            .AddScoped<IHandleEstAgrupListUseCase, HandleEstAgrupListUseCase>();

        // CtcV2Message
        services
            .AddScoped<IHandleSatelliteCreateMessageUseCase, HandleSatelliteCreateMessageUseCase>()
            .AddScoped<IHandleSatelliteChangeMessageUseCase, HandleSatelliteChangeMessageUseCase>()
            .AddScoped<IHandleTimeChangeMessageUseCase, HandleTimeChangeMessageUseCase>()
            .AddScoped<IHandleCvChangeMessageUseCase, HandleCvChangeMessageUseCase>()
            .AddScoped<IHandleCvCreateMessageUseCase, HandleCvCreateMessageUseCase>()
            .AddScoped<IHandleDisplayChangeMessageUseCase, HandleDisplayChangeMessageUseCase>()
            .AddScoped<IHandleDisplayCreateMessageUseCase, HandleDisplayCreateMessageUseCase>()
            .AddScoped<IHandleOtherElementsCreateMessageUseCase, HandleOtherElementsCreateMessageUseCase>()
            .AddScoped<IHandleOtherElementsChangeMessageUseCase, HandleOtherElementsChangeMessageUseCase>()
            .AddScoped<IHandleAtributesChangeMessageUseCase, HandleAtributesChangeMessageUseCase>()
            .AddScoped<IHandleDatabaseInitializationMessageUseCase, HandleDatabaseInitializationMessageUseCase>()
            .AddScoped<IHandleStateChangeMessageUseCase, HandleStateChangeMessageUseCase>()
            .AddScoped<IHandleFrameResponseToCtcMessage, HandleFrameResponseToCtcMessage>();

        // Journey
        services
            .AddScoped<IGetJourneyByExternalIdUseCase, GetJourneyByExternalIdUseCase>();

        // GarageLockIn
        services
            .AddScoped<ICheckTrainGarageLockInUseCase, CheckTrainGarageLockInUseCase>()
            .AddScoped<IGetGarageLockInByTecnicalKeyDirUseCase, GetGarageLockInByTecnicalKeyDirUseCase>()
            .AddScoped<IDeleteGarageLockInByTechnicalKeyDirUseCase, DeleteGarageLockInByTechnicalKeyDirUseCase>();

        //Triggers
        services
            .AddScoped<IApplyTriggersToJourneyUseCase, ApplyTriggersToJourneyUseCase>()
            .AddScoped<IGetTriggersByExternalSystemIdUseCase, GetTriggersByExternalSystemIdUseCase>();

        // CvStep
        services
            .AddScoped<ICreateCvStepEntityUseCase, CreateCvStepEntityUseCase>();

        // ControlPoints
        services
            .AddScoped<IGetControlPointByMieNemonicUseCase, GetControlPointByMieNemonicUseCase>()
            .AddScoped<IGetAllControlPointsFromMieTrackingUseCase, GetAllControlPointsFromMieTrackingUseCase>()
            .AddScoped<IGetControlPointByNemonicUseCase, GetControlPointByNemonicUseCase>();

        // MieMessage
        services
            .AddScoped<ICalculateMieMessageDelayUseCase, CalculateMieMessageDelayUseCase>();

        return services;
    }

    public static IServiceCollection AddAnalyzerApplication(this IServiceCollection services)
    {
        services
            .AddScoped<ICalculateCvRelationsByLineUseCase, CalculateCvRelationsByLineUseCase>()
            .AddScoped<ICreateCvStepEntityUseCase, CreateCvStepEntityUseCase>()
            .AddScoped<ISuscribeToFrameChangeStreamUseCase, SuscribeToFrameChangeStreamUseCase>()
            .AddScoped<IHandleAnalyzerFrameChangeStreamUseCase, HandleAnalyzerFrameChangeStreamUseCase>()
            .AddScoped<IInitAnalyzerUseCase, InitAnalyzerUseCase>();

        services.AddSerializers();

        return services;
    }

    private static void AddSerializers(this IServiceCollection services)
    {
        // Mmad serializer
        services.AddKeyedSingleton(
            "MMAD_CTCSE_SERIALIZER",
            () =>
                new XmlSerializer(typeof(CtcMessageEntity), new XmlRootAttribute("ctc_se")));
    }
}