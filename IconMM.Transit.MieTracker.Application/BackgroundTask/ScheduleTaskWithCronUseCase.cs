using System.Linq.Expressions;
using IconMM.Transit.MieTracker.Domain.Application.BackgroundTask;
using IconMM.Transit.MieTracker.Domain.BackgroundTask;

namespace IconMM.Transit.MieTracker.Application.BackgroundTask;

public class ScheduleTaskWithCronUseCase : IScheduleTaskWithCronUseCase
{
    private readonly IJobScheduler _jobScheduler;

    public ScheduleTaskWithCronUseCase(IJobScheduler jobScheduler)
    {
        _jobScheduler = jobScheduler;
    }

    public Task Execute<T>(string jobName, Expression<Action<T>> methodCall, string cronExpression) where T : class
    {
        _jobScheduler.AddOrUpdateRecurringJobWithCron(jobName, methodCall, cronExpression);
        return Task.CompletedTask;
    }
}