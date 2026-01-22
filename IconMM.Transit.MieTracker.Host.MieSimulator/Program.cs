using HealthChecks.UI.Client;
using IconMM.Transit.MieTracker.Host.MieSimulator.Configurations;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureBuilder();

var app = builder.Build();

app.MapHealthChecks("/_health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
    Predicate = _ => true
});

app.MapPrometheusScrapingEndpoint();

app.AddBackgroundTask();

app.Run();