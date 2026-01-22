using IconMM.Transit.MieTracker.Domain.Application.Init;

namespace IconMM.Transit.MieTracker.Host.Wrapper.Configuration;

public static class BackgroundTaskConfiguration
{
    public static void AddBackgroundTask(this WebApplication app)
    {
        var scope = app.Services.CreateScope();
        var initWrapperUseCase = scope.ServiceProvider.GetRequiredService<IInitWrapperUseCase>();
        _ = Task.Run(() => initWrapperUseCase.ExecuteAsync());
    }
}