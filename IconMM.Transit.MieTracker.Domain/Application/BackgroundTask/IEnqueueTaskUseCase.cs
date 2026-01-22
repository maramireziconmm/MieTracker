using System.Linq.Expressions;

namespace IconMM.Transit.MieTracker.Domain.Application.BackgroundTask;

public interface IEnqueueTaskUseCase
{
    Task Execute<T>(Expression<Action<T>> methodCall) where T : class;
}