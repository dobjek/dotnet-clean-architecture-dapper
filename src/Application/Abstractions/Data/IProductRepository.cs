using Domain.Entities;

namespace Application.Abstractions.Data;

public interface IProductRepository
{
    Task<Product?> GetByGuidAsync(Guid productGuid, CancellationToken ct = default);
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default);
    Task<Product> CreateAsync(Product product, CancellationToken ct = default);
}
