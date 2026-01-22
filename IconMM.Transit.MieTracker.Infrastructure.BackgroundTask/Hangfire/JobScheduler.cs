using System.Linq.Expressions;
using Hangfire;
using IconMM.Transit.MieTracker.Domain.BackgroundTask;

namespace IconMM.Transit.MieTracker.Infrastructure.BackgroundTask.Hangfire;

public class JobScheduler : IJobScheduler
{
    public void Enqueue<T>(Expression<Action<T>> methodCall) where T : class
    {
        BackgroundJob.Enqueue(methodCall);
    }

    public void AddOrUpdateRecurringJobWithCron<T>(string jobName, Expression<Action<T>> methodCall,
        string cronExpression) where T : class
    {
        RecurringJob.AddOrUpdate(jobName, methodCall, cronExpression);
    }
}