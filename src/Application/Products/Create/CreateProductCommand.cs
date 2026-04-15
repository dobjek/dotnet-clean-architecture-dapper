using Application.Abstractions.Messaging;

namespace Application.Products.Create;

public sealed record CreateProductCommand(
    string Name,
    string Category,
    decimal Price) : ICommand<ProductResponse>;
