namespace Cart.Application.DTOs;

public sealed record CartItemDto(
    Guid ProductId, string ProductName, decimal UnitPrice, string Currency,
    int Quantity, string? PictureUrl, bool IsAvailable, decimal? PreviousPrice);

public sealed record CartDto(Guid UserId, IReadOnlyList<CartItemDto> Items, decimal TotalPrice);
