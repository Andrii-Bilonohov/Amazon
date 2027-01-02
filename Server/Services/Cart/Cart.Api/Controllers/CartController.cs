using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Cart.Application.Commands;
using Cart.Application.DTOs;
using Cart.Application.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Responses;

namespace Cart.Api.Controllers;

public sealed record AddCartItemRequest(Guid ProductId, [Range(1, 1000)] int Quantity);
public sealed record UpdateCartItemRequest([Range(1, 1000)] int Quantity);

[ApiController]
[Authorize]
[Route("api/cart")]
public sealed class CartController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAsync([FromServices] GetCartHandler handler, CancellationToken ct) =>
        TryGetUserId(out var userId)
            ? Respond(await handler.HandleAsync(new GetCartQuery(userId), ct))
            : Unauthorized();

    [HttpPost("items")]
    public async Task<IActionResult> AddAsync(
        AddCartItemRequest request, [FromServices] AddCartItemHandler handler, CancellationToken ct) =>
        TryGetUserId(out var userId)
            ? Respond(await handler.HandleAsync(new AddCartItemCommand(userId, request.ProductId, request.Quantity), ct))
            : Unauthorized();

    /// id - це ProductId.
    [HttpPut("items/{id:guid}")]
    public async Task<IActionResult> UpdateAsync(
        Guid id, UpdateCartItemRequest request, [FromServices] UpdateCartItemHandler handler, CancellationToken ct) =>
        TryGetUserId(out var userId)
            ? Respond(await handler.HandleAsync(new UpdateCartItemCommand(userId, id, request.Quantity), ct))
            : Unauthorized();

    /// id - це ProductId.
    [HttpDelete("items/{id:guid}")]
    public async Task<IActionResult> RemoveAsync(
        Guid id, [FromServices] RemoveCartItemHandler handler, CancellationToken ct) =>
        TryGetUserId(out var userId)
            ? Respond(await handler.HandleAsync(new RemoveCartItemCommand(userId, id), ct))
            : Unauthorized();

    private bool TryGetUserId(out Guid userId) => Guid.TryParse(User.FindFirstValue("sub"), out userId);

    private IActionResult Respond(ItemResponse<CartDto> response) =>
        response.IsSuccess ? Ok(response) : BadRequest(response);
}
