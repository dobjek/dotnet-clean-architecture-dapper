using Application.Abstractions.Data;
using Infrastructure.Database;
using Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException(
                "Connection string 'Database' is not configured. " +
                "Set ConnectionStrings__Database or ConnectionStrings:Database.");

        // Register NpgsqlDataSource as a singleton (pooled, thread-safe)
        services.AddSingleton(_ =>
        {
            var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
            return dataSourceBuilder.Build();
        });

        // Register the connection factory
        services.AddSingleton<IDbConnectionFactory, NpgsqlConnectionFactory>();

        // Register repositories
        services.AddScoped<IProductRepository, ProductRepository>();

        return services;
    }
}
