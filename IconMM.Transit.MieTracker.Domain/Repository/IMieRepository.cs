using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Repository;

public interface IMieRepository
{
    Task<MieEntity> CreateMieEntityAsync(MieEntity mieEntity);

    // Task<List<MieEntity>> CreateMultiple(List<MieEntity> mieEntities);
    // Task<MieEntity> UpdateMieEntityAsync(MieEntity mieEntity);
    Task<List<MieEntity>> UpsertMultiple(List<MieEntity> mieEntities);

    // Task<bool> DeleteMieEntityAsync(MieEntity mieEntity);
    Task<bool> DeleteMultiple(List<MieEntity> mieEntities);
}