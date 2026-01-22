using IconMM.Artifact.CoreDomainComponents.Utils;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.PuntoControl;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.Servicios;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.ServiciosRecorrido;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.SistemaExterno;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.SistemasExternosElementos;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.SistemasExternosPuntosControlNemonicos;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.TransactTable;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.Trayecto;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.TrayectoRecorrido;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.Trigger;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService;

public static class ServiceExtension
{
    public static IServiceCollection AddMySqlQueryService(this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("TransIt")!;

        var userName = Crypto.DecipherIcon(configuration["MySqlSettings:UserName"]!);
        var password = Crypto.DecipherIcon(configuration["MySqlSettings:Password"]!);

        connectionString = connectionString
            .Replace("{UserName}", userName)
            .Replace("{Password}", password);

        services
            .AddHealthChecks()
            .AddMySql(
                connectionString,
                name: "mysql-transit",
                failureStatus: HealthStatus.Unhealthy,
                tags: ["db", "mysql"]
            );

        services
            .AddScoped<IActionsExternalSystemService, ActionsExternalSystemService>()
            .AddScoped<IPuntoControlQueryService, PuntoControlQueryService>()
            .AddScoped<ITrayectoQueryService, TrayectoQueryService>()
            .AddScoped<ISistemaExternoQueryService, SistemaExternoQueryService>()
            .AddScoped<ITransactTableQueryService, TransactTableQueryService>()
            .AddScoped<IPuntoControlQueryService, PuntoControlQueryService>()
            .AddScoped<ITrayectoRecorridoQueryService, TrayectoRecorridoQueryService>()
            .AddScoped<IServiciosQueryService, ServiciosQueryService>()
            .AddScoped<IServiciosRecorridoQueryService, ServiciosRecorridoQueryService>()
            .AddScoped<ISistemasExternosElementosQueryService, SistemasExternosElementosQueryService>()
            .AddScoped<ISistemasExternosPuntosControlNemonicosQueryService,
                SistemasExternosPuntosControlNemonicosQueryService>();

        return services;
    }
}