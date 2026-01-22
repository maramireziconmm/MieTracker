using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var mieSimulator = builder.AddProject<IconMM_Transit_MieTracker_Host_MieSimulator>("mie-simulator")
    .WithEnvironment("FAKE_DATA_PATH",
        builder.Configuration["MieSimulator:FakeDataPath"] ??
        "C:\\\\Users\\\\jmbeltran\\\\OneDrive - ICON MULTIMEDIA SL\\\\Escritorio\\\\Linea 3\\\\Pruebas")
    .WithEnvironment("TIME_BETWEEN_PUBLISHES_IN_SECONDS",
        builder.Configuration["MieSimulator:TimeBetweenPublishesInSeconds"] ?? "0.5")
    .WithEnvironment("WEBSOCKET_CONFIG_PORT",
        builder.Configuration["MieSimulator:WebSocketConfig:Port"] ?? "4047")
    .WithEnvironment("SIMULATOR_TYPE",
        (builder.Configuration["MieSimulator:SimulatorType"] ?? "WebSocket").ToLower())
    .WithHttpHealthCheck("http://192.168.30.53:5196/api/v1/_health")
    .WithOtlpExporter();

builder.AddProject<IconMM_Transit_MieTracker_Host_Connector>("mie-connector-1")
    .WithHttpHealthCheck("/api/v1/_health")
    .WithEnvironment("SIMULATOR_TYPE",
        (builder.Configuration["MieConnector:MieName"] ?? "mie007").ToLower())
    .WaitFor(mieSimulator)
    .WithOtlpExporter();

builder.AddProject<IconMM_Transit_MieTracker_Host_Connector>("mie-connector-2")
    .WithHttpHealthCheck("/api/v1/_health")
    .WithEnvironment("SIMULATOR_TYPE",
        (builder.Configuration["MieConnector:MieName"] ?? "mie007").ToLower())
    .WaitFor(mieSimulator)
    .WithOtlpExporter();


builder.AddProject<IconMM_Transit_MieTracker_Host_Wrapper>("mie-wrapper")
    .WithHttpHealthCheck("/api/v1/_health")
    .WithEnvironment("SIMULATOR_TYPE",
        (builder.Configuration["MieConnector:MieName2"] ?? "mie007").ToLower())
    .WithOtlpExporter();
// Añadir Prometheus
var prometheus = builder.AddContainer("prometheus", "prom/prometheus:latest")
    .WithContainerName("prometheus-mie-tracking")
    .WithBindMount(@"C:\Deneva\resources\DockerVolumes\IconMM.Transit.MieTracker\Prometheus", "/prometheus")
    .WithBindMount("./Configurations/Prometheus/prometheus.yml", "/etc/prometheus/prometheus.yml")
    .WithEndpoint(9090, 9090)
    .WithHttpEndpoint(9091, 9090);

// Añadir Grafana
builder.AddContainer("grafana", "grafana/grafana-oss:latest")
    .WithContainerName("grafana-mie-tracking")
    .WithEndpoint(3000, 3000)
    .WithHttpEndpoint(3001, 3000)
    .WithBindMount(@"C:\Deneva\resources\DockerVolumes\IconMM.Transit.MieTracker\Grafana", "/var/lib/grafana")
    .WithBindMount("./Grafana/Provisioning/Datasources", "/etc/grafana/provisioning/datasources")
    .WithEnvironment("GF_SECURITY_ADMIN_USER", builder.Configuration["GrafanaSettings:Username"] ?? "admin")
    .WithEnvironment("GF_SECURITY_ADMIN_PASSWORD", builder.Configuration["GrafanaSettings:Password"] ?? "Iconmm2k8")
    .WaitFor(prometheus);

builder.Build().Run();