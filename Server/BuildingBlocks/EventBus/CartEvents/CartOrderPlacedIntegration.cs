using EventBus.Base;

namespace EventBus.CartEvents;

/// Поля з події Order (сирий JSON у exchange "order.events"), які потрібні Cart.
/// Окремий record, щоб не змінювати OrderPlacedIntegration, яким користується Catalog.
public record CartOrderPlacedIntegration(Guid OrderId, Guid CustomerId) : IntegrationEvent;
