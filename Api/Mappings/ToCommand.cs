using Api.Contracts.Requests;
using Api.Features.Products;

namespace Api.Mappings;

public static class ToCommand {
    public static CreateProductCommand MapToCreateCommand(this ProductReq item) => new(
        item.Name,
        item.Description,
        item.Price
    );

    public static UpdateProductCommand MapToUpdateCommand(this ProductReq item, Guid id) => new(
        id,
        item.Name,
        item.Description,
        item.Price
    );
}
