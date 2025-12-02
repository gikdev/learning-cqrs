using Api.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.Products;

public record UpdateProductCommand(
    Guid Id,
    string Name,
    string Description,
    decimal Price
) : IRequest<bool>;

public class UpdateProductCommandHandler(DbCtx db)
    : IRequestHandler<UpdateProductCommand, bool> {
    public async Task<bool> Handle(
        UpdateProductCommand req,
        CancellationToken cancellationToken
    ) {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == req.Id, cancellationToken: cancellationToken);
        if (product is null) return false;

        product.Name = req.Name;
        product.Description = req.Description;
        product.Price = req.Price;

        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
