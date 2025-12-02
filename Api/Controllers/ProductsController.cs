using Api.Contracts.Requests;
using Api.Contracts.Responses;
using Api.Features.Products;
using Api.Mappings;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("products")]
public class ProductsController(ISender mediatr) : ControllerBase {
    [
        HttpGet,
        EndpointSummary("Get all products"),
        ProducesResponseType(typeof(ProductsRes), StatusCodes.Status200OK),
    ]
    public async Task<ActionResult<ProductsRes>> List() {
        var cmd = new ListProductsQuery();
        var products = await mediatr.Send(cmd);
        var res = products.MapToRes();
        return Ok(res);
    }

    [
        HttpGet("{id:guid}"),
        EndpointSummary("Get a product by ID"),
        ProducesResponseType(typeof(ProductRes), StatusCodes.Status200OK),
        ProducesResponseType(StatusCodes.Status404NotFound),
    ]
    public async Task<ActionResult<ProductRes>> GetOne([FromRoute] Guid id) {
        var cmd = new GetProductQuery(id);
        var product = await mediatr.Send(cmd);
        if (product is null) return NotFound();
        var res = product.MapToRes();
        return Ok(res);
    }

    [
        HttpPost,
        EndpointSummary("Create a new product"),
        ProducesResponseType(typeof(IdRes), StatusCodes.Status201Created),
        ProducesResponseType(StatusCodes.Status400BadRequest),
    ]
    public async Task<ActionResult<IdRes>> Create([FromBody] ProductReq req) {
        var cmd = req.MapToCreateCommand();
        var productId = await mediatr.Send(cmd);
        if (Guid.Empty == productId) return BadRequest();
        var res = new IdRes { Id = productId };
        return Created(nameof(GetOne), res);
    }

    [
        HttpPut("{id:guid}"),
        EndpointSummary("Update an existing product"),
        ProducesResponseType(StatusCodes.Status204NoContent),
        ProducesResponseType(StatusCodes.Status404NotFound),
    ]
    public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] ProductReq req) {
        var cmd = req.MapToUpdateCommand(id);
        var ok = await mediatr.Send(cmd);
        if (!ok) return NotFound();
        return NoContent();
    }

    [
        HttpDelete("{id:guid}"),
        EndpointSummary("Delete a product"),
        ProducesResponseType(StatusCodes.Status204NoContent),
        ProducesResponseType(StatusCodes.Status404NotFound),
    ]
    public async Task<IActionResult> Delete([FromRoute] Guid id) {
        var cmd = new DeleteProductCommand(id);
        var ok = await mediatr.Send(cmd);
        if (!ok) return NotFound();
        return NoContent();
    }
}
