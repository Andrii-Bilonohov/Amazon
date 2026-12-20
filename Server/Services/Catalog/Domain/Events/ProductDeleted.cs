using SharedKernel.Domain;

namespace Domain.Events;

public record ProductDeleted
(
    Guid ProductId
) : DomainEvent;
