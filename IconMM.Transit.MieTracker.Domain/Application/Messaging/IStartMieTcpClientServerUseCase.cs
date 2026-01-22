namespace IconMM.Transit.MieTracker.Domain.Application.Messaging;

public interface IStartMieTcpClientServerUseCase
{
    Task ExecuteAsync();
}