using Api.Data;
using Api.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.Products;

public record GetProductQuery(Guid Id) : IRequest<Product?>;

public class GetProductQueryHandler(DbCtx db)
    : IRequestHandler<GetProductQuery, Product?> {
    public async Task<Product?> Handle(
        GetProductQuery req,
        CancellationToken cancellationToken
    ) {
        var products = await db.Products.FirstOrDefaultAsync(p => p.Id == req.Id, cancellationToken);
        return products;
    }
}
