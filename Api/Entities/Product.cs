namespace Api.Entities;

public class Product {
    public required Guid Id { get; set; }
    public required string Name { get; set; } = null!;
    public required string Description { get; set; } = null!;
    public required decimal Price { get; set; }
}
