namespace Subcatalog.Application.Common.Exceptions;

/// <summary>Запитаний ресурс не існує (Api перетворить на 404).</summary>
public sealed class NotFoundException(string entityName, object key)
    : Exception($"{entityName} '{key}' was not found.");
