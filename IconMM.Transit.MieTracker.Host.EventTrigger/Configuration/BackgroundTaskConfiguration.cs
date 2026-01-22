using IconMM.Transit.MieTracker.Domain.Application.Init;

namespace IconMM.Transit.MieTracker.Host.EventTrigger.Configuration;

public static class BackgroundTaskConfiguration
{
    public static void AddBackgroundTask(this WebApplication app)
    {
        var scope = app.Services.CreateScope();
        var initEventTriggerUseCase = scope.ServiceProvider.GetRequiredService<IInitEventTriggerUseCase>();
        _ = Task.Run(() => initEventTriggerUseCase.ExecuteAsync());
    }
}