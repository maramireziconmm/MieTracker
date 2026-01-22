using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface ICvRelationQueryService
{
    Task<List<CvRelationEntity>> GetByLineDirAndFromCvAsync(string line, Direction dir, string cvFrom);
}