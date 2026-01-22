using IconMM.Transit.MieTracker.Host.Wrapper.Configuration;

var builder = WebApplication.CreateSlimBuilder(args);

builder.ConfigureBuilder();

var app = builder.Build();
app.AddBackgroundTask();

app.Run();