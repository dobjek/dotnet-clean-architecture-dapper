namespace Domain.Entities;

public sealed class Category
{
    public int Id { get; set; }
    public Guid CategoryGuid { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
