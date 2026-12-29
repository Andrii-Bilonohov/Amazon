using EventBus.Base;

namespace EventBus.OrdersEvents;

public record OrderItemData
(
    Guid ProductId,
    int Quantity
);

/// <summary>
/// Замовлення оформлено. Каталог слухає цю подію і списує залишки.
/// Сервіс Order зараз публікує її сирим JSON у exchange "order.events" (див. Order/RabbitMqEventBus):
/// Каталог читає лише OrderId та Items[ProductId, Quantity], решта полів (CustomerId, TotalAmount, адреса...) ігнорується.
/// </summary>
public record OrderPlacedIntegration
(
    Guid OrderId,
    IReadOnlyList<OrderItemData> Items
) : IntegrationEvent;
