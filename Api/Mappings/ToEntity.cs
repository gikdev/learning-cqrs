using Api.Entities;
using Api.Features.Products;

namespace Api.Mappings;

public static class ToEntity {
    public static Product MapToEntity(this CreateProductCommand item, Guid id) => new() {
        Description = item.Description,
        Id = id,
        Name = item.Name,
        Price = item.Price,
    };
}
