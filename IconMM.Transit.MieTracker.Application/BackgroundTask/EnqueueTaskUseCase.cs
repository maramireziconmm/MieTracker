using System.Linq.Expressions;
using IconMM.Transit.MieTracker.Domain.Application.BackgroundTask;
using IconMM.Transit.MieTracker.Domain.BackgroundTask;

namespace IconMM.Transit.MieTracker.Application.BackgroundTask;

public class EnqueueTaskUseCase : IEnqueueTaskUseCase
{
    private readonly IJobScheduler _jobScheduler;

    public EnqueueTaskUseCase(IJobScheduler jobScheduler)
    {
        _jobScheduler = jobScheduler;
    }

    public Task Execute<T>(Expression<Action<T>> methodCall) where T : class
    {
        _jobScheduler.Enqueue(methodCall);
        return Task.CompletedTask;
    }
}