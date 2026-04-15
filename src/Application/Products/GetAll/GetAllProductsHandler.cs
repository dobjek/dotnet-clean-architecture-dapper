using Application.Abstractions.Data;
using Application.Common.Errors;
using NanoMediator;

namespace Application.Products.GetAll;

public sealed class GetAllProductsHandler(IProductRepository repository)
    : IRequestHandler<GetAllProductsQuery, Result<IReadOnlyList<ProductResponse>>>
{
    public async Task<Result<IReadOnlyList<ProductResponse>>> Handle(
        GetAllProductsQuery request,
        CancellationToken cancellationToken)
    {
        var products = await repository.GetAllAsync(cancellationToken);

        var response = products
            .Select(p => new ProductResponse(
                p.ProductGuid,
                p.Name,
                p.Category,
                p.Price,
                p.CreatedAtUtc))
            .ToList() as IReadOnlyList<ProductResponse>;

        return Result<IReadOnlyList<ProductResponse>>.Success(response);
    }
}
