using IconMM.Transit.MieTracker.Domain.Application.GarageLockIn;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.Repository;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.GarageLockIn;

public class DeleteGarageLockInByTechnicalKeyDirUseCase : IDeleteGarageLockInByTechnicalKeyDirUseCase
{
    private readonly IGarageLockInRepository _garageLockInRepository;
    private readonly ILogger<DeleteGarageLockInByTechnicalKeyDirUseCase> _logger;

    public DeleteGarageLockInByTechnicalKeyDirUseCase(IGarageLockInRepository garageLockInRepository,
        ILogger<DeleteGarageLockInByTechnicalKeyDirUseCase> logger)
    {
        _garageLockInRepository = garageLockInRepository;
        _logger = logger;
    }

    public async Task<bool> ExecuteAsync(string technicalKey, int direction)
    {
        try
        {
            await _garageLockInRepository.DeleteByTecnicalKeyDirectionAsync(technicalKey, (Direction)direction);
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error deleting garage lock in");
            return false;
        }
    }
}