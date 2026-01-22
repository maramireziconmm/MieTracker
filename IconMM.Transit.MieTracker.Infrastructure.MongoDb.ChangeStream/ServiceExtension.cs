using IconMM.Transit.MieTracker.Domain.ChangeStream;
using IconMM.Transit.MieTracker.Infrastructure.ChangeSteam.Frame;
using Microsoft.Extensions.DependencyInjection;

namespace IconMM.Transit.MieTracker.Infrastructure.ChangeSteam;

public static class ServiceExtension
{
    public static IServiceCollection AddChangeStream(this IServiceCollection services)
    {
        services
            .AddSingleton<IFrameChangeStream, FrameChangeStream>();

        return services;
    }
}