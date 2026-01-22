using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Mappers;

public static class TransactTableMapper
{
    public static TableSyncStatusEntity ToDomain(this TransactTableDto dto)
    {
        return new TableSyncStatusEntity
        {
            Id = dto.Id,
            TableName = dto.Tabla,
            LastUpdate = dto.Timestamp
        };
    }
}