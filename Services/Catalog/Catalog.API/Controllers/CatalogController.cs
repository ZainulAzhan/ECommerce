using Catalog.Application.Commands;
using Catalog.Application.DTOs;
using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Core.Specifications;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Controllers;

public class CatalogController(IMediator mediator) : BaseApiController
{
    [HttpGet("GetAllProducts")]
    public async Task<ActionResult<IList<ProductDto>>> GetAllProducts([FromQuery] CatalogSpecParams catalogSpecParams)
    {
        var query = new GetAllProductsQuery(catalogSpecParams);
        var result = await mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(string id)
    {
        var query = new GetProductByIdQuery(id);
        var result = await mediator.Send(query);
        return Ok(result.ToDto());
    }

    [HttpGet("productName/{productName}")]
    public async Task<ActionResult<IList<ProductDto>>> GetProductsByName(string productName)
    {
        var query = new GetProductsByNameQuery(productName);
        var result = await mediator.Send(query);
        var list = new List<ProductDto>(); 
        if (result.Count > 0)
        {
            list = result.Select(p => p.ToDto()).ToList();
        }
        return Ok(list);
    }

    [HttpPost]
    public async Task<ActionResult<string>> CreateProduct(CreateProductCommand command)
    {
        var result = await mediator.Send(command);
        return CreatedAtAction(nameof(GetProduct), new { id = result }, null);
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteProduct(string id)
    {
        var command = new DeleteProductCommand(id);
        mediator.Send(command);
        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateProduct(string id, UpdateProductDto updateProductDto)
    {
        var command = updateProductDto.ToCommand(id);
        await mediator.Send(command);
        return NoContent();
    }
}
