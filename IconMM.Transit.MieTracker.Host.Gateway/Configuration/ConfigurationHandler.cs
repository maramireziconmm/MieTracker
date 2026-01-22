using System.Runtime.InteropServices;
using IconMM.Transit.MieTracker.Domain.Configuration;

namespace IconMM.Transit.MieTracker.Host.Gateway.Configuration;

public static class ConfigurationHandler
{
    public static void AddConfigurationHandler(this IConfiguration configuration)
    {
        var defaultPath = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? DomainConfiguration.SerilogConfiguration.WindowsPathLog
            : DomainConfiguration.SerilogConfiguration.LinuxPathLog;

        configuration["SerilogConfiguration:PathLog"] =
            Environment.GetEnvironmentVariable("GATEWAY_SETTINGS_SERILOG_PATHLOG")
            ?? configuration["SerilogConfiguration:PathLog"]
            ?? defaultPath;

        configuration["SynchronizeData"] = Environment.GetEnvironmentVariable("GATEWAY_SETTINGS_SYNCHRONIZEDATA")
                                           ?? configuration["SynchronizeData"]
                                           ?? DomainConfiguration.CronExpressions.SynchronizeData;
        // Mongo settings
        configuration["MongoSettings:UserName"] =
            Environment.GetEnvironmentVariable("GATEWAY_SETTINGS_MONGOSETTINGS_USERNAME")
            ?? configuration["MongoSettings:UserName"]
            ?? DomainConfiguration.MongoDb.UserName;

        configuration["MongoSettings:Password"] =
            Environment.GetEnvironmentVariable("GATEWAY_SETTINGS_MONGOSETTINGS_PASSWORD")
            ?? configuration["MongoSettings:Password"]
            ?? DomainConfiguration.MongoDb.Password;

        configuration["ConnectionStrings:Mongo"] =
            Environment.GetEnvironmentVariable("GATEWAY_SETTINGS_CONNECTIONSTRINGS_MONGO")
            ?? configuration.GetConnectionString("Mongo")
            ?? DomainConfiguration.MongoDb.ConnectionString;

        configuration["MongoSettings:DatabaseName"] =
            Environment.GetEnvironmentVariable("GATEWAY_SETTINGS_MONGOSETTINGS_DATABASENAME")
            ?? configuration["MongoSettings:DatabaseName"]
            ?? DomainConfiguration.MongoDb.DatabaseName;

        // TransIT config
        configuration["MySqlSettings:UserName"] =
            Environment.GetEnvironmentVariable("GATEWAY_SETTINGS_TRANSITSETTINGS_USERNAME")
            ?? configuration["MySqlSettings:UserName"]
            ?? DomainConfiguration.MySql.UserName;

        configuration["MySqlSettings:Password"] =
            Environment.GetEnvironmentVariable("GATEWAY_SETTINGS_TRANSITSETTINGS_PASSWORD")
            ?? configuration["MySqlSettings:Password"]
            ?? DomainConfiguration.MySql.Password;

        configuration["ConnectionStrings:TransIt"] =
            Environment.GetEnvironmentVariable("GATEWAY_SETTINGS_CONNECTIONSTRINGS_TRANSIT")
            ?? configuration.GetConnectionString("TransIt")
            ?? DomainConfiguration.MySql.ConnectionString;
        
        // Domain configuration
        configuration["DomainConfiguration:StreamDataBatchSize:TrainRoutesFromMieTracking"] =
            Environment.GetEnvironmentVariable("GATEWAY_SETTINGS_DOMAINCONFIGURATION_STREAMDATABATCHSIZE_TRAINROUTESFROMMIETRACKING")
            ?? configuration["DomainConfiguration:StreamDataBatchSize:TrainRoutesFromMieTracking"]
            ?? DomainConfiguration.StreamDataBatchSize.TrainRoutesFromMieTracking;
        
        // Domain configuration
        configuration["DomainConfiguration:StreamDataBatchSize:TrainRoutesFromTransIT"] =
            Environment.GetEnvironmentVariable("GATEWAY_SETTINGS_DOMAINCONFIGURATION_STREAMDATABATCHSIZE_TRAINROUTESFROMTRANSIT")
            ?? configuration["DomainConfiguration:StreamDataBatchSize:TrainRoutesFromTransIT"]
            ?? DomainConfiguration.StreamDataBatchSize.TrainRoutesFromTransIt;
    }
}