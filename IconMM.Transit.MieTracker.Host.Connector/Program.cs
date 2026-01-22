using HealthChecks.UI.Client;
using IconMM.Transit.MieTracker.Host.Connector.Configuration;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureBuilder();

var app = builder.Build();

app.MapHealthChecks("/_health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
    Predicate = _ => true
});

app.AddBackgroundTask();

app.MapPrometheusScrapingEndpoint();

// app.Urls.Add("http://0.0.0.0:5197");

app.Run();