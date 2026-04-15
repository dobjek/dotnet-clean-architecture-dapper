namespace Domain.Entities;

public sealed class Product
{
    public int Id { get; set; }
    public Guid ProductGuid { get; set; }
    public required string Name { get; set; }
    public required string Category { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
