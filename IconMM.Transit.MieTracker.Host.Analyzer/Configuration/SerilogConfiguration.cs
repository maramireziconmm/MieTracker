using System.Reflection;
using System.Text;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.OpenTelemetry;
using Serilog.Sinks.SystemConsole.Themes;

namespace IconMM.Transit.MieTracker.Host.Analyzer.Configuration;

public static class SerilogConfiguration
{
    public static WebApplicationBuilder AddSerilogConfiguration(this WebApplicationBuilder builder)
    {
        var mainPath = Path.Combine(
            builder.Configuration["SerilogConfiguration:PathLog"]!,
            "Analyzer.log"
        );

        var auditPath = Path.Combine(
            builder.Configuration["SerilogConfiguration:PathLog"]!,
            "Analyzer_Audit.log"
        );

        var appVersion = "v" + Assembly.GetExecutingAssembly().GetName().Version;

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .Filter.ByExcluding(logEvent =>
                logEvent.MessageTemplate.Text.Contains("Request starting") ||
                logEvent.MessageTemplate.Text.Contains("Request finished"))
            .WriteTo.OpenTelemetry(opt =>
            {
                opt.Endpoint = "http://localhost:4317";
                opt.Protocol = OtlpProtocol.Grpc;
                opt.ResourceAttributes = new Dictionary<string, object>
                {
                    ["service.name"] = "mie-Analyzer"
                };
            })
            .WriteTo.Logger(lc => lc
                .Filter.ByExcluding(e =>
                    e.Properties.TryGetValue("SourceContext", out var sc) &&
                    sc.ToString().Trim('"') == "Audit")
                .WriteTo.Console(
                    theme: AnsiConsoleTheme.Code,
                    outputTemplate:
                    "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{AppVersion}] [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            )
            .WriteTo.Logger(lc => lc
                .Filter.ByExcluding(e =>
                    e.Properties.TryGetValue("SourceContext", out var sc) &&
                    sc.ToString().Trim('"') == "Audit")
                .WriteTo.File(
                    mainPath,
                    rollingInterval: RollingInterval.Day,
                    rollOnFileSizeLimit: true,
                    flushToDiskInterval: TimeSpan.FromSeconds(1),
                    encoding: Encoding.UTF8,
                    outputTemplate:
                    "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{AppVersion}] [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            )
            .WriteTo.Logger(lc => lc
                .Filter.ByIncludingOnly(e =>
                    e.Properties.TryGetValue("SourceContext", out var sc) &&
                    sc.ToString().Trim('"') == "Audit")
                .WriteTo.File(
                    auditPath,
                    rollingInterval: RollingInterval.Day,
                    rollOnFileSizeLimit: true,
                    flushToDiskInterval: TimeSpan.FromSeconds(1),
                    encoding: Encoding.UTF8,
                    outputTemplate:
                    "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{AppVersion}] [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            )
            .Enrich.WithProperty("AppVersion", appVersion)
            .CreateLogger();

        builder.Logging.ClearProviders();
        builder.Host.UseSerilog(Log.Logger);

        Log.Information("""

                        ------------------------------------------------
                        ------------------ Analyzer -------------------
                        ------------------------------------------------
                        """);

        return builder;
    }
}