using Api.Abstractions;
using Api.Extensions;
using Application.Products.Create;
using Application.Products.GetAll;
using Application.Products.GetById;
using NanoMediator;

namespace Api.Endpoints;

public sealed class ProductEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products");

        group.MapGet("/", GetAll)
            .WithName("GetAllProducts")
            .WithDescription("Returns all products ordered by creation date descending.")
            .Produces(200);

        group.MapGet("/{productGuid:guid}", GetById)
            .WithName("GetProductById")
            .WithDescription("Returns a single product by its public GUID.")
            .Produces(200)
            .Produces(404);

        group.MapPost("/", Create)
            .WithName("CreateProduct")
            .WithDescription("Creates a new product.")
            .Produces(201)
            .Produces(400);
    }

    private static async Task<IResult> GetAll(IMediator mediator, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllProductsQuery(), ct);
        return result.ToApiResult();
    }

    private static async Task<IResult> GetById(
        Guid productGuid, IMediator mediator, CancellationToken ct)
    {
        var result = await mediator.Send(new GetProductByIdQuery(productGuid), ct);
        return result.ToApiResult();
    }

    private static async Task<IResult> Create(
        CreateProductCommand command, IMediator mediator, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return result.IsSuccess
            ? result.ToCreatedResult($"/api/products/{result.Value.ProductGuid}")
            : result.ToApiResult();
    }
}
