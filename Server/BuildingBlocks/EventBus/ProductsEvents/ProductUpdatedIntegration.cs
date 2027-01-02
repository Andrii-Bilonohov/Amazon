using EventBus.Base;

namespace EventBus.ProductsEvents;

/// <summary>Редагування товару, зміна залишку, списання залишку за замовленням.</summary>
public record ProductUpdatedIntegration
(
    ProductData Product
) : IntegrationEvent;
