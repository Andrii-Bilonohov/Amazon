using Domain.Entities;
using SharedKernel.Domain;

namespace Domain.Events;

public record ProductUpdated
(
    Product Product
) : DomainEvent;
