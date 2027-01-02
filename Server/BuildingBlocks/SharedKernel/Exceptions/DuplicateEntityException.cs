namespace SharedKernel.Exceptions;

public sealed class DuplicateEntityException(string message, Exception? inner = null) : Exception(message, inner);