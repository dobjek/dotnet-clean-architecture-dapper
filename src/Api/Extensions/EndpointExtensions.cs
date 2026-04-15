using System.Reflection;
using Api.Abstractions;

namespace Api.Extensions;

public static class EndpointExtensions
{
    /// <summary>
    /// Discovers all types implementing <see cref="IEndpoint"/> in the calling assembly
    /// and invokes <see cref="IEndpoint.MapEndpoint"/> on each.
    /// </summary>
    public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder app)
    {
        var endpointTypes = Assembly
            .GetCallingAssembly()
            .GetTypes()
            .Where(t => t is { IsAbstract: false, IsInterface: false }
                        && typeof(IEndpoint).IsAssignableFrom(t));

        foreach (var type in endpointTypes)
        {
            var endpoint = (IEndpoint)Activator.CreateInstance(type)!;
            endpoint.MapEndpoint(app);
        }

        return app;
    }
}
