using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.SystemConsole.Themes;

namespace IconMM.Transit.MieTracker.Host.MieSimulator.Configurations;

public static class SerilogConfiguration
{
    public static WebApplicationBuilder AddSerilogConfiguration(this WebApplicationBuilder builder)
    {
        var defaultPath = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? "C:/Deneva/resources/Log"
            : "/var/log/applog";

        var pathName = Path.Combine(
            builder.Configuration["SerilogConfiguration:PathLog"] ?? defaultPath,
            "MieSimulator.log"
        );

        var appVersion = "v" + Assembly.GetExecutingAssembly().GetName().Version;

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .Filter.ByExcluding(logEvent =>
                logEvent.MessageTemplate.Text.Contains("Request starting") ||
                logEvent.MessageTemplate.Text.Contains("Request finished"))
            .WriteTo.Console(
                theme: AnsiConsoleTheme.Code,
                outputTemplate:
                "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{AppVersion}] [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .WriteTo.File(
                pathName,
                rollingInterval: RollingInterval.Day,
                flushToDiskInterval: TimeSpan.FromSeconds(1),
                outputTemplate:
                "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{AppVersion}] [{Level:u3}] {Message:lj}{NewLine}{Exception}",
                rollOnFileSizeLimit: true,
                encoding: Encoding.UTF8
            )
            .Enrich.WithProperty("AppVersion", appVersion)
            .CreateLogger();

        builder.Logging.ClearProviders();
        builder.Host.UseSerilog(Log.Logger);

        Log.Information("""

                        ---------------------------------------------------
                        ------------------ MieSimulator -------------------
                        ---------------------------------------------------
                        """);

        return builder;
    }
}