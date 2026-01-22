using System.Runtime.InteropServices;
using IconMM.Transit.MieTracker.Domain.Configuration;

namespace IconMM.Transit.MieTracker.Host.EventTrigger.Configuration;

public static class ConfigurationHandler
{
    public static void AddConfigurationHandler(this IConfiguration configuration)
    {
        var defaultPath = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? DomainConfiguration.SerilogConfiguration.WindowsPathLog
            : DomainConfiguration.SerilogConfiguration.LinuxPathLog;

        configuration["SerilogConfiguration:PathLog"] =
            Environment.GetEnvironmentVariable("EVENTTRIGGER_SETTINGS_SERILOG_PATHLOG")
            ?? configuration["SerilogConfiguration:PathLog"]
            ?? defaultPath;

        configuration["MongoSettings:UserName"] =
            Environment.GetEnvironmentVariable("EVENTTRIGGER_SETTINGS_MONGOSETTINGS_USERNAME")
            ?? configuration["MongoSettings:UserName"]
            ?? DomainConfiguration.MongoDb.UserName;

        configuration["MongoSettings:Password"] =
            Environment.GetEnvironmentVariable("EVENTTRIGGER_SETTINGS_MONGOSETTINGS_PASSWORD")
            ?? configuration["MongoSettings:Password"]
            ?? DomainConfiguration.MongoDb.Password;

        configuration["ConnectionStrings:Mongo"] =
            Environment.GetEnvironmentVariable("EVENTTRIGGER_SETTINGS_CONNECTIONSTRINGS_MONGO")
            ?? configuration.GetConnectionString("Mongo")
            ?? DomainConfiguration.MongoDb.ConnectionString;

        configuration["MongoSettings:DatabaseName"] =
            Environment.GetEnvironmentVariable("EVENTTRIGGER_SETTINGS_MONGOSETTINGS_DATABASENAME")
            ?? configuration["MongoSettings:DatabaseName"]
            ?? DomainConfiguration.MongoDb.DatabaseName;
    }
}