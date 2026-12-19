using SharedKernel.Domain;

namespace Persistence;

public interface IIntegrationEventMapper
{
    /// null: подія внутрішня, назовні не публікується.
    object? Map(IDomainEvent domainEvent);
}