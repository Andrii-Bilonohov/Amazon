using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Order_main.Order.Application;
using Order_main.Order.Domain;
using OrderAggregate = Order_main.Order.Domain.Order;
using SharedKernel.Responses;

namespace Order_main.Order.Api;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var orders = endpoints.MapGroup("/api/orders").WithTags("Orders").RequireAuthorization();

        orders.MapPost("", async (
            CreateOrderRequest request,
            ClaimsPrincipal user,
            OrderService service,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetCustomerId(user, out var authenticatedCustomerId)
                || request.CustomerId != authenticatedCustomerId)
            {
                return Results.Forbid();
            }

            var command = new CreateOrderCommand(
                request.CustomerId,
                request.City,
                request.Street,
                request.PostOffice,
                request.Items?.Select(item => new CreateOrderItem(
                    item.ProductId,
                    item.ProductName,
                    item.Quantity,
                    item.UnitPrice)).ToArray() ?? []);

            try
            {
                var order = await service.CreateAsync(command, cancellationToken);
                return Results.Created(
                    $"/api/orders/{order.Id}",
                    ItemResponse<OrderResponse>.Success(OrderResponse.From(order)));
            }
            catch (FluentValidation.ValidationException exception)
            {
                var errors = exception.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray());
                return Results.ValidationProblem(errors);
            }
        })
        .WithName("CreateOrder");

        endpoints.MapGet("/api/customers/{customerId:guid}/orders", async (
            Guid customerId,
            ClaimsPrincipal user,
            OrderService service,
            CancellationToken cancellationToken) =>
        {
            if (!TryGetCustomerId(user, out var authenticatedCustomerId)
                || customerId != authenticatedCustomerId)
            {
                return Results.Forbid();
            }

            var customerOrders = await service.GetCustomerHistoryAsync(customerId, cancellationToken);
            return Results.Ok(ListResponse<OrderResponse>.Success(
                customerOrders.Select(OrderResponse.From).ToList()));
        })
        .RequireAuthorization()
        .WithTags("Orders")
        .WithName("GetCustomerOrderHistory");

        endpoints.MapPut("/api/admin/orders/{orderId:guid}/status", [Authorize(Roles = "amazon-admin")] async (
            Guid orderId,
            ChangeOrderStatusRequest request,
            OrderService service,
            CancellationToken cancellationToken) =>
        {
            if (!Enum.IsDefined(request.Status))
            {
                return Results.BadRequest(InfoResponse.Failure("Unknown order status."));
            }

            try
            {
                var order = await service.ChangeStatusAsync(orderId, request.Status, cancellationToken);
                return Results.Ok(ItemResponse<OrderResponse>.Success(OrderResponse.From(order)));
            }
            catch (KeyNotFoundException exception)
            {
                return Results.NotFound(ItemResponse<OrderResponse>.Failure(exception.Message));
            }
            catch (InvalidOperationException exception)
            {
                return Results.Conflict(InfoResponse.Failure(exception.Message));
            }
        })
        .WithTags("Admin")
        .WithName("ChangeOrderStatus");

        return endpoints;
    }

    private static bool TryGetCustomerId(ClaimsPrincipal user, out Guid customerId)
    {
        var claim = user.FindFirst("sub") ?? user.FindFirst(ClaimTypes.NameIdentifier);
        return Guid.TryParse(claim?.Value, out customerId);
    }
}

public sealed record CreateOrderRequest(
    Guid CustomerId,
    string City,
    string Street,
    string PostOffice,
    IReadOnlyCollection<CreateOrderItemRequest>? Items);

public sealed record CreateOrderItemRequest(Guid ProductId, string ProductName, int Quantity, decimal UnitPrice);
public sealed record ChangeOrderStatusRequest(OrderStatus Status);

public sealed record OrderResponse(
    Guid Id,
    Guid CustomerId,
    DateTimeOffset CreatedAt,
    OrderStatus Status,
    decimal TotalAmount,
    string City,
    string Street,
    string PostOffice,
    IReadOnlyCollection<OrderItemResponse> Items)
{
    public static OrderResponse From(OrderAggregate order) => new(
        order.Id,
        order.CustomerId,
        order.CreatedAt,
        order.Status,
        order.TotalAmount,
        order.ShippingAddress.City,
        order.ShippingAddress.Street,
        order.ShippingAddress.PostOffice,
        order.Items.Select(item => new OrderItemResponse(
            item.ProductId,
            item.ProductName,
            item.Quantity,
            item.UnitPrice)).ToArray());
}

public sealed record OrderItemResponse(Guid ProductId, string ProductName, int Quantity, decimal UnitPrice);
