using Application.Abstractions.Data;
using Application.Common.Errors;
using NanoMediator;

namespace Application.Products.GetById;

public sealed class GetProductByIdHandler(IProductRepository repository)
    : IRequestHandler<GetProductByIdQuery, Result<ProductResponse>>
{
    public async Task<Result<ProductResponse>> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        var product = await repository.GetByGuidAsync(request.ProductGuid, cancellationToken);

        if (product is null)
            return ResultFactory.NotFound<ProductResponse>("Product", request.ProductGuid);

        var response = new ProductResponse(
            product.ProductGuid,
            product.Name,
            product.Category,
            product.Price,
            product.CreatedAtUtc);

        return Result<ProductResponse>.Success(response);
    }
}
