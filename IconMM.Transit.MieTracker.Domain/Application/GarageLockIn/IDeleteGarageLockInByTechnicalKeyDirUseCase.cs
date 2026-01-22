namespace IconMM.Transit.MieTracker.Domain.Application.GarageLockIn;

public interface IDeleteGarageLockInByTechnicalKeyDirUseCase
{
    Task<bool> ExecuteAsync(string technicalKey, int direction);
}