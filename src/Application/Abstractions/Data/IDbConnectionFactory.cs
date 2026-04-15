using Npgsql;

namespace Application.Abstractions.Data;

public interface IDbConnectionFactory
{
    Task<NpgsqlConnection> CreateConnectionAsync(CancellationToken ct = default);
}
