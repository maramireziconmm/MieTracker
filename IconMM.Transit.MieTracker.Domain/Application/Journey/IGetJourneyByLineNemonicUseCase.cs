using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.Journey;

public interface IGetJourneyByLineNemonicUseCase
{
    Task<List<JourneyEntity>?> ExecuteAsync(string lineNemonic, JourneyType journeyType);
}