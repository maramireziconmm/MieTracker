using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace IconMM.Transit.MieTracker.Host.Gateway.Configuration;

public static class OpenTelemetryConfiguration
{
    public static WebApplicationBuilder AddOpenTelemetryConfiguration(this WebApplicationBuilder builder)
    {
        builder.Logging.AddOpenTelemetry(x =>
        {
            x.IncludeScopes = true;
            x.IncludeFormattedMessage = true;
        });

        builder.Services.AddOpenTelemetry()
            .WithMetrics(metrics =>
            {
                metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation()
                    .AddMeter(
                        "Microsoft.AspNetCore.Hosting",
                        "Microsoft.AspNetCore.Server.Kestrel",
                        "Gateway"
                    );
            })
            .WithTracing(tracing =>
                {
                    if (builder.Environment.IsDevelopment()) tracing.SetSampler<AlwaysOnSampler>();

                    tracing
                        .AddHttpClientInstrumentation()
                        .AddAspNetCoreInstrumentation()
                        .AddSource("Gateway");
                }
            );


        builder.AddOpenTelemetryExporter();

        return builder;
    }

    private static void AddOpenTelemetryExporter(this WebApplicationBuilder builder)
    {
        builder.Services.AddOpenTelemetry().WithMetrics(x => x.AddPrometheusExporter());
        builder.Services.AddOpenTelemetry().WithTracing().UseOtlpExporter();
    }
}