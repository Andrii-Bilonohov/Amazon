using EventBus.Base;

namespace EventBus.ProductsEvents;

public record ProductCreatedIntegration
(
    ProductData Product
) : IntegrationEvent;
