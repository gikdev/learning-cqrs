using Api.Data;
using Api.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.Products;

public record ListProductsQuery : IRequest<IEnumerable<Product>>;

public class ListProductsQueryHandler(DbCtx db)
    : IRequestHandler<ListProductsQuery, IEnumerable<Product>> {
    public async Task<IEnumerable<Product>> Handle(
        ListProductsQuery req,
        CancellationToken cancellationToken
    ) {
        var products = await db.Products.ToListAsync(cancellationToken);
        return products;
    }
}
