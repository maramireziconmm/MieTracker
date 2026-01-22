using System.Linq.Expressions;

namespace IconMM.Transit.MieTracker.Domain.BackgroundTask;

public interface IJobScheduler
{
    /// <summary>
    ///     Enqueue expression with cron
    /// </summary>
    /// <param name="methodCall">Method to call</param>
    /// <typeparam name="T"></typeparam>
    void Enqueue<T>(Expression<Action<T>> methodCall) where T : class;

    /// <summary>
    ///     Add or update recurring job with cron
    /// </summary>
    /// <param name="jobName">Job name</param>
    /// <param name="methodCall">Method to call</param>
    /// <param name="cronExpression">Cron expression</param>
    /// <typeparam name="T"></typeparam>
    void AddOrUpdateRecurringJobWithCron<T>(string jobName, Expression<Action<T>> methodCall, string cronExpression)
        where T : class;
}