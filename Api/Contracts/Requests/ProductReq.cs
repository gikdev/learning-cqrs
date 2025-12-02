namespace Api.Contracts.Requests;

public record ProductReq {
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required decimal Price { get; init; }
}
