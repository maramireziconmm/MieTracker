using HealthChecks.UI.Client;
using IconMM.Transit.MieTracker.Host.Gateway.Configuration;
using IconMM.Transit.MieTracker.Infrastructure.BackgroundTask;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureBuilder();

var app = builder.Build();

app.MapHealthChecks("/_health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
    Predicate = _ => true
});

app.UseHttpsRedirection();

app.MapPrometheusScrapingEndpoint();

app.AddHangfireScheduler();

app.Run();