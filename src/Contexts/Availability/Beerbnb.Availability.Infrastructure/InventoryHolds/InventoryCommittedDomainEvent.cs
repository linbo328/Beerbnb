using Beerbnb.Common.Domain;

namespace Beerbnb.Availability.Infrastructure.InventoryHolds;

internal sealed class InventoryCommittedDomainEvent(
    Guid id,
    DateTime occurredOnUtc,
    Guid reservationId,
    Guid holdId) : DomainEvent(id, occurredOnUtc)
{
    public Guid ReservationId { get; } = reservationId;
    public Guid HoldId { get; } = holdId;
}
