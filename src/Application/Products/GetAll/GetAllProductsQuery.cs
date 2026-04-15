using Application.Abstractions.Messaging;

namespace Application.Products.GetAll;

public sealed record GetAllProductsQuery : IQuery<IReadOnlyList<ProductResponse>>;
