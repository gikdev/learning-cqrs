namespace Api.Contracts.Responses;

public record ProductsRes {
    public required IEnumerable<ProductRes> Items { get; init; }
}

public record ProductRes {
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required decimal Price { get; init; }
}
