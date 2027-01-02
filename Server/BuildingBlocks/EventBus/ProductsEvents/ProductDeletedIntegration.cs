using EventBus.Base;

namespace EventBus.ProductsEvents;

/// <summary>М'яке видалення товару.</summary>
public record ProductDeletedIntegration
(
    Guid ProductId
) : IntegrationEvent;
