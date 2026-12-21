namespace Domain.Exceptions;

public sealed class InsufficientStockException(Guid productId, int requested)
    : Exception($"Insufficient stock for product '{productId}' (requested {requested}).");
