using System.Linq.Expressions;

namespace IconMM.Transit.MieTracker.Domain.Application.BackgroundTask;

public interface IScheduleTaskWithCronUseCase
{
    Task Execute<T>(string jobName, Expression<Action<T>> methodCall, string cronExpression) where T : class;
}