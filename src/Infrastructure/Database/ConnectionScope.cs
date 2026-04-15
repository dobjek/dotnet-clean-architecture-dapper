using Npgsql;

namespace Infrastructure.Database;

/// <summary>
/// Per-request connection scope that manages a single NpgsqlConnection and optional NpgsqlTransaction.
/// If a transaction is started, it will be committed on Complete() and rolled back on DisposeAsync()
/// if Complete() was not called.
/// </summary>
public sealed class ConnectionScope : IAsyncDisposable
{
    public NpgsqlConnection Connection { get; }
    public NpgsqlTransaction? Transaction { get; private set; }

    private bool _completed;

    private ConnectionScope(NpgsqlConnection connection, NpgsqlTransaction? transaction)
    {
        Connection = connection;
        Transaction = transaction;
    }

    /// <summary>
    /// Creates a new connection scope. If <paramref name="useTransaction"/> is true,
    /// a transaction is started on the connection.
    /// </summary>
    public static async Task<ConnectionScope> BeginAsync(
        NpgsqlDataSource dataSource,
        bool useTransaction,
        CancellationToken ct = default)
    {
        var connection = await dataSource.OpenConnectionAsync(ct);

        NpgsqlTransaction? transaction = null;
        if (useTransaction)
        {
            transaction = await connection.BeginTransactionAsync(ct);
        }

        return new ConnectionScope(connection, transaction);
    }

    /// <summary>
    /// Marks the scope as completed. If a transaction is active, it will be committed.
    /// </summary>
    public async Task CompleteAsync(CancellationToken ct = default)
    {
        if (_completed) return;

        _completed = true;

        if (Transaction is not null)
        {
            await Transaction.CommitAsync(ct);
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (Transaction is not null && !_completed)
        {
            try
            {
                await Transaction.RollbackAsync();
            }
            catch
            {
                // Best-effort rollback; connection may already be broken
            }
        }

        if (Transaction is not null)
        {
            await Transaction.DisposeAsync();
        }

        await Connection.DisposeAsync();
    }
}
