using Infrastructure.Database;
using Microsoft.AspNetCore.Http;
using Npgsql;

namespace Infrastructure.Middleware;

/// <summary>
/// ASP.NET middleware that creates a per-request <see cref="ConnectionScope"/>.
/// Write methods (POST, PUT, PATCH, DELETE) get an automatic transaction.
/// On success, the transaction is committed. On failure, it rolls back on dispose.
/// The scope is stored in HttpContext.Items for repositories to access.
/// </summary>
public sealed class DbScopeMiddleware(RequestDelegate next)
{
    public const string ScopeKey = "DbConnectionScope";

    private static readonly HashSet<string> WriteMethods =
    [
        HttpMethods.Post,
        HttpMethods.Put,
        HttpMethods.Patch,
        HttpMethods.Delete
    ];

    public async Task InvokeAsync(HttpContext context, NpgsqlDataSource dataSource)
    {
        var isWrite = WriteMethods.Contains(context.Request.Method);

        await using var scope = await ConnectionScope.BeginAsync(dataSource, useTransaction: isWrite);

        context.Items[ScopeKey] = scope;

        await next(context);

        // If we get here without an exception, commit the transaction
        await scope.CompleteAsync();
    }
}
