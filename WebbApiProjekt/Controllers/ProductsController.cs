using MediatR;
using Microsoft.AspNetCore.Mvc;
using application.Products.Queries;
using application.Products.Commands;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")] // Detta gör att adressen blir api/products
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    // Vi injicerar MediatR här
    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET: api/products
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllProductsQuery());
        return Ok(result);
    }

    // POST: api/products
    [HttpPost]
    public async Task<IActionResult> Create(CreateProductCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    // DELETE: api/products/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteProductCommand(id));
        if (!result) return NotFound();
        
        return NoContent();
    }
}