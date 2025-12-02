using Api.Contracts.Responses;
using Api.Entities;

namespace Api.Mappings;

public static class ToRes {
    public static ProductRes MapToRes(this Product item) => new() {
        Description = item.Description,
        Id = item.Id,
        Name = item.Name,
        Price = item.Price,
    };

    public static ProductsRes MapToRes(this IEnumerable<Product> items) => new() {
        Items = items.Select(i => i.MapToRes()),
    };
}
