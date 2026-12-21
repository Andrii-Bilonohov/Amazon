using Domain.Entities;
using Domain.Events;
using EventBus.Base;
using EventBus.ProductsEvents;
using Persistence;
using SharedKernel.Domain;

namespace Infrastructure.Messaging;

/// <summary>
/// Доменна подія → інтеграційна (для інших сервісів). Викликається з EventPublishingDbContext.
/// Повертає null для внутрішніх подій, які назовні не публікуються.
/// </summary>
public class IntegrationEventMapper : IIntegrationEventMapper
{
    public object? Map(IDomainEvent domainEvent) => domainEvent switch
    {
        ProductCreated e => new ProductCreatedIntegration(ToData(e.Product))
            { EventId = e.EventId, OccurredOn = e.OccurredOn },

        ProductUpdated e => new ProductUpdatedIntegration(ToData(e.Product))
            { EventId = e.EventId, OccurredOn = e.OccurredOn },

        ProductDeleted e => new ProductDeletedIntegration(e.ProductId)
            { EventId = e.EventId, OccurredOn = e.OccurredOn },

        _ => null
    };

    // знімок береться на момент збереження, тож містить актуальний стан товару
    private static ProductData ToData(Product p) => new(
        p.Id, p.Name, p.Slug, p.Description, p.Keywords, p.Price, p.Currency, p.Stock,
        p.IsActive, p.CategoryId, p.SubcategoryId, p.ImageUrls.ToList());
}
