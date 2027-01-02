namespace Infrastructure.Persistence;

/// <summary>Журнал оброблених замовлень: гарантує, що повторна доставка OrderPlacedIntegration не спише залишок двічі.</summary>
public class ProcessedOrder
{
    public Guid OrderId { get; set; }
    public DateTime ProcessedAt { get; set; }
}
