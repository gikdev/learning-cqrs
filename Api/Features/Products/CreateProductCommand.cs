using Api.Data;
using Api.Mappings;
using MediatR;

namespace Api.Features.Products;

public record CreateProductCommand(
    string Name,
    string Description,
    decimal Price
) : IRequest<Guid>;

public class CreateProductCommandHandler(DbCtx db)
    : IRequestHandler<CreateProductCommand, Guid> {
    public async Task<Guid> Handle(
      CreateProductCommand req,
      CancellationToken cancellationToken
    ) {
        var product = req.MapToEntity(Guid.NewGuid());

        await db.Products.AddAsync(product, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}
