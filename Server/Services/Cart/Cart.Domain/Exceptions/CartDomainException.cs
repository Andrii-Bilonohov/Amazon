namespace Cart.Domain.Exceptions;

public sealed class CartDomainException(string message) : Exception(message);
