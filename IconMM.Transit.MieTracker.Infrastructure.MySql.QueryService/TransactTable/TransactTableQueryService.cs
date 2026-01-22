using Dapper;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Mappers;
using Microsoft.Extensions.Configuration;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.TransactTable;

public class TransactTableQueryService : BaseQueryService, ITransactTableQueryService
{
    public TransactTableQueryService(IConfiguration configuration) : base(configuration)
    {
    }

    public async Task<List<TableSyncStatusEntity>> GetAllAsync()
    {
        const string sql = """
                           SELECT idTransact_tables AS `Id`, Tabla, Timestamp FROM transact_tables
                           """;

        return (await Connection.QueryAsync<TransactTableDto>(sql)).Select(x => x.ToDomain()).ToList();
    }
}