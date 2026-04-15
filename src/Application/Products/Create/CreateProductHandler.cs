using Application.Abstractions.Data;
using Application.Common.Errors;
using Domain.Entities;
using NanoMediator;

namespace Application.Products.Create;

public sealed class CreateProductHandler(IProductRepository repository)
    : IRequestHandler<CreateProductCommand, Result<ProductResponse>>
{
    public async Task<Result<ProductResponse>> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = new Product
        {
            ProductGuid = Guid.NewGuid(),
            Name = request.Name,
            Category = request.Category,
            Price = request.Price,
            CreatedAtUtc = DateTime.UtcNow
        };

        var created = await repository.CreateAsync(product, cancellationToken);

        var response = new ProductResponse(
            created.ProductGuid,
            created.Name,
            created.Category,
            created.Price,
            created.CreatedAtUtc);

        return Result<ProductResponse>.Success(response);
    }
}
