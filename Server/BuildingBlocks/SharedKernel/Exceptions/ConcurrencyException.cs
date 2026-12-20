namespace SharedKernel.Exceptions;

public sealed class ConcurrencyException(string message, Exception? inner = null)
    : Exception(message, inner);