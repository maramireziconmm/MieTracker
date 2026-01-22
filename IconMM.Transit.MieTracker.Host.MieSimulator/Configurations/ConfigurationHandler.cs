namespace IconMM.Transit.MieTracker.Host.MieSimulator.Configurations;

public static class ConfigurationHandler
{
    public static void AddConfigurationHandler(this IConfiguration configuration)
    {
        configuration["SimulatorType"] = (Environment.GetEnvironmentVariable("MIESIMULATOR_SIMULATOR_TYPE")
                                          ?? configuration["SimulatorType"]
                                          ?? "WebSocket").ToLower();

        configuration["FakeDataPath"] = Environment.GetEnvironmentVariable("MIESIMULATOR_FAKE_DATA_PATH")
                                        ?? configuration["FakeDataPath"]
                                        ?? "C:\\Deneva\\resources\\MieSimulatorLogs";

        configuration["TimeBetweenPublishesInSeconds"] = Environment
                                                             .GetEnvironmentVariable(
                                                                 "MIESIMULATOR_TIME_BETWEEN_PUBLISHES_IN_SECONDS")
                                                         ?? configuration["TimeBetweenPublishesInSeconds"]
                                                         ?? "1";

        configuration["WebSocketConfig:Port"] = Environment.GetEnvironmentVariable("MIESIMULATOR_WEBSOCKET_CONFIG_PORT")
                                                ?? configuration["WebSocketConfig:Port"]
                                                ?? "4047";
    }
}