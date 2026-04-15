namespace Application.Products;

public sealed record ProductResponse(
    Guid ProductGuid,
    string Name,
    string Category,
    decimal Price,
    DateTime CreatedAtUtc);
