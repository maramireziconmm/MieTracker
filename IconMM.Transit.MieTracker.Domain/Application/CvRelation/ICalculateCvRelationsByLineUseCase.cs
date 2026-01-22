using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.CvRelation;

public interface ICalculateCvRelationsByLineUseCase
{
    Task<List<CvRelationEntity>> ExecuteAsync(string line, Direction direction, string cvStart, string cvEnd);
}