using System.Data.Common;
using IconMM.Artifact.CoreDomainComponents.Utils;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService;

public class BaseQueryService
{
    private readonly string _connectionString;

    protected BaseQueryService(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("TransIt") ??
                               "User ID={UserName};Password={Password};Host=localhost;Port=3307;Database=transit_mmad;Protocol=TCP;Compress=false;Pooling=true;Min Pool Size=5;Max Pool Size=200;TreatTinyAsBoolean=false;SSL Mode=None;AllowPublicKeyRetrieval=True;AllowLoadLocalInfile=true;Connection Lifetime=1800;Connection Timeout=10;ConnectionReset=True";

        var userName = Crypto.DecipherIcon(configuration["MySqlSettings:UserName"] ?? "3hq+9YgectJeAGd/1ltADA==");
        var password = Crypto.DecipherIcon(configuration["MySqlSettings:Password"] ?? "X2ZVy1YSWWoESmM0chZl3w==");

        _connectionString = connectionString
            .Replace("{UserName}", userName)
            .Replace("{Password}", password);
    }

    protected DbConnection Connection => GetConnection();

    private DbConnection GetConnection()
    {
        return new MySqlConnection(_connectionString);
    }
}