using System.Runtime.InteropServices;

namespace IconMM.Transit.MieTracker.Host.Analyzer.Configuration;

public static class ConfigurationHandler
{
    public static void AddConfigurationHandler(this IConfiguration configuration)
    {
        var defaultPath = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? "C:/Deneva/resources/Log"
            : "/var/log/applog";

        configuration["SerilogConfiguration:PathLog"] =
            Environment.GetEnvironmentVariable("ANALYZER_SETTINGS_SERILOG_PATHLOG")
            ?? configuration["SerilogConfiguration:PathLog"]
            ?? defaultPath;

        configuration["MongoSettings:UserName"] =
            Environment.GetEnvironmentVariable("GATEWAY_SETTINGS_MONGOSETTINGS_USERNAME")
            ?? configuration["MongoSettings:UserName"]
            ?? "LnWEcT1Cf1DPacy4e1gmSg==";

        configuration["MongoSettings:Password"] =
            Environment.GetEnvironmentVariable("GATEWAY_SETTINGS_MONGOSETTINGS_PASSWORD")
            ?? configuration["MongoSettings:Password"]
            ?? "jzhNbS9XXgZ30sRkD4030g==";

        configuration["ConnectionStrings:Mongo"] =
            Environment.GetEnvironmentVariable("GATEWAY_SETTINGS_CONNECTIONSTRINGS_MONGO")
            ?? configuration.GetConnectionString("Mongo")
            ?? "mongodb://{UserName}:{Password}@192.168.60.159:27017,192.168.60.159:27018,192.168.60.159:27019";

        configuration["MongoSettings:DatabaseName"] =
            Environment.GetEnvironmentVariable("GATEWAY_SETTINGS_MONGOSETTINGS_DATABASENAME")
            ?? configuration["MongoSettings:DatabaseName"]
            ?? "mie-tracking";
    }
}