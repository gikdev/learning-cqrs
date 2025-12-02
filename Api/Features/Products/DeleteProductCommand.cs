using Api.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.Products;

public record DeleteProductCommand(
    Guid Id
) : IRequest<bool>;

public class DeleteProductCommandHandler(DbCtx db)
    : IRequestHandler<DeleteProductCommand, bool> {
    public async Task<bool> Handle(
      DeleteProductCommand req,
      CancellationToken cancellationToken
    ) {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == req.Id, cancellationToken: cancellationToken);
        if (product is null) return false;
        db.Products.Remove(product);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
