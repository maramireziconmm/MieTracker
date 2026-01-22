namespace IconMM.Transit.MieTracker.Host.Connector.Configuration;

public static class AppsettingsConfiguration
{
    public static IConfigurationManager AddAppsettingsConfiguration(this IConfigurationManager config)
    {
        var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
                          ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        var defaultAppSettings = AppContext.BaseDirectory +
                                 $"appsettings{(string.Equals(environment, "Development", StringComparison.OrdinalIgnoreCase) ? ".Development" : "")}.json";
        var configurationFile = new ConfigurationBuilder().AddJsonFile(defaultAppSettings, false).Build();

        config.AddConfiguration(configurationFile);

        return config;
    }
}