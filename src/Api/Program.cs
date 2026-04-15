using Api.Extensions;
using Application;
using Infrastructure;
using Infrastructure.Middleware;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// --- Service Registration ---

builder.Services.AddOpenApi();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// --- Middleware Pipeline ---

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Per-request connection scope with auto-transaction for write methods
app.UseMiddleware<DbScopeMiddleware>();

// Auto-discover and map all IEndpoint implementations
app.MapEndpoints();

app.Run();
