using Application.Categories.Commands;
using Application.Categories.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ISender _sender;

    public CategoriesController(ISender sender)
    {
        _sender = sender ?? throw new ArgumentNullException(nameof(sender));
    }

    /// <summary>Головні розділи для Header: лише ті, де є доступні товари. ?includeEmpty=true діє тільки для Administrator.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAllAsync([FromQuery] bool includeEmpty = false, CancellationToken cancellationToken = default)
    {
        var response = await _sender.Send(new GetCategoriesQuery(includeEmpty && User.IsInRole("Administrator")), cancellationToken);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetByIdAsync([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        var response = await _sender.Send(new GetCategoryByIdQuery(id), cancellationToken);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    [Authorize(Policy = "AdministratorOnly")]
    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateCategoryCommand command, CancellationToken cancellationToken = default)
    {
        var response = await _sender.Send(command, cancellationToken);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    [Authorize(Policy = "AdministratorOnly")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAsync([FromRoute] Guid id, [FromBody] UpdateCategoryCommand command, CancellationToken cancellationToken = default)
    {
        var response = await _sender.Send(command with { Id = id }, cancellationToken);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }

    [Authorize(Policy = "AdministratorOnly")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync([FromRoute] Guid id, CancellationToken cancellationToken = default)
    {
        var response = await _sender.Send(new DeleteCategoryCommand(id), cancellationToken);
        return response.IsSuccess ? Ok(response) : BadRequest(response);
    }
}
