using Application.Products.Commands;
using Application.Products.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly ISender _sender;

    public ProductsController(ISender sender)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
    }

    /// <summary>Загальний пошук (текст + категорія) із пагінацією. Лише доступні товари.</summary>
    [HttpGet]
    public async Task<IActionResult> SearchAsync([FromQuery] SearchProductsQuery query, CancellationToken cancellationToken = default)
    {
        var response = await _sender.Send(query, cancellationToken);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    /// <summary>Популярні товари для Home.</summary>
    [HttpGet("popular")]
    public async Task<IActionResult> GetPopularAsync([FromQuery] int take = 12, [FromQuery] Guid? categoryId = null, CancellationToken cancellationToken = default)
    {
        var response = await _sender.Send(new GetPopularProductsQuery(take, categoryId), cancellationToken);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    /// <summary>Актуальні дані по списку id (для SubCatalog/BFF): ?ids=..&amp;ids=..</summary>
    [HttpGet("by-ids")]
    public async Task<IActionResult> GetByIdsAsync([FromQuery] Guid[] ids, CancellationToken cancellationToken = default)
    {
        var response = await _sender.Send(new GetProductsByIdsQuery(ids), cancellationToken);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetByIdAsync([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        var response = await _sender.Send(new GetProductByIdQuery(id, User.IsInRole("Administrator")), cancellationToken);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    [Authorize(Policy = "AdministratorOnly")]
    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateProductCommand command, CancellationToken cancellationToken = default)
    {
        var response = await _sender.Send(command, cancellationToken);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    [Authorize(Policy = "AdministratorOnly")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAsync([FromRoute] Guid id, [FromBody] UpdateProductCommand command, CancellationToken cancellationToken = default)
    {
        var response = await _sender.Send(command with { Id = id }, cancellationToken);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    [Authorize(Policy = "AdministratorOnly")]
    [HttpPatch("{id:guid}/stock")]
    public async Task<IActionResult> UpdateStockAsync([FromRoute] Guid id, [FromBody] UpdateProductStockCommand command, CancellationToken cancellationToken = default)
    {
        var response = await _sender.Send(command with { Id = id }, cancellationToken);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    [Authorize(Policy = "AdministratorOnly")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        var response = await _sender.Send(new DeleteProductCommand(id), cancellationToken);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }
}
