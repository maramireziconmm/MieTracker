using IconMM.Transit.MieTracker.Domain.Application.Init;

namespace IconMM.Transit.MieTracker.Host.Analyzer.Configuration;

public static class BackgroundTaskConfiguration
{
    public static void AddBackgroundTask(this WebApplication app)
    {
        var scope = app.Services.CreateScope();
        var initUseCase = scope.ServiceProvider.GetRequiredService<IInitAnalyzerUseCase>();
        _ = Task.Run(() => initUseCase.ExecuteAsync());
    }
}