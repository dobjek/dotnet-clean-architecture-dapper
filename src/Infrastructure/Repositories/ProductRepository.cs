using Application.Abstractions.Data;
using Dapper;
using Domain.Entities;

namespace Infrastructure.Repositories;

public sealed class ProductRepository(IDbConnectionFactory connectionFactory) : IProductRepository
{
    public async Task<Product?> GetByGuidAsync(Guid productGuid, CancellationToken ct = default)
    {
        const string sql = """
            SELECT id, product_guid AS ProductGuid, name, category, price, created_at_utc AS CreatedAtUtc
            FROM products
            WHERE product_guid = @ProductGuid
            """;

        using var connection = await connectionFactory.CreateConnectionAsync(ct);
        return await connection.QuerySingleOrDefaultAsync<Product>(
            new CommandDefinition(sql, new { ProductGuid = productGuid }, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = """
            SELECT id, product_guid AS ProductGuid, name, category, price, created_at_utc AS CreatedAtUtc
            FROM products
            ORDER BY created_at_utc DESC
            """;

        using var connection = await connectionFactory.CreateConnectionAsync(ct);
        var results = await connection.QueryAsync<Product>(
            new CommandDefinition(sql, cancellationToken: ct));
        return results.ToList();
    }

    public async Task<Product> CreateAsync(Product product, CancellationToken ct = default)
    {
        const string sql = """
            INSERT INTO products (product_guid, name, category, price, created_at_utc)
            VALUES (@ProductGuid, @Name, @Category, @Price, @CreatedAtUtc)
            RETURNING id AS Id, product_guid AS ProductGuid, name, category, price, created_at_utc AS CreatedAtUtc
            """;

        using var connection = await connectionFactory.CreateConnectionAsync(ct);
        return await connection.QuerySingleAsync<Product>(
            new CommandDefinition(sql, product, cancellationToken: ct));
    }
}
