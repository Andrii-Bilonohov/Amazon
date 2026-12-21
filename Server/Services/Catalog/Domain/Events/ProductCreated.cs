using Domain.Entities;
using SharedKernel.Domain;

namespace Domain.Events;

public record ProductCreated
(
    Product Product
) : DomainEvent;
