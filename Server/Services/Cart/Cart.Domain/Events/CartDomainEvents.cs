using SharedKernel.Domain;

namespace Cart.Domain.Events;

public sealed record CartItemAdded(Guid UserId, Guid ProductId, int Quantity) : DomainEvent;
public sealed record CartItemUpdated(Guid UserId, Guid ProductId, int Quantity) : DomainEvent;
public sealed record CartItemRemoved(Guid UserId, Guid ProductId) : DomainEvent;
public sealed record CartCleared(Guid UserId) : DomainEvent;
