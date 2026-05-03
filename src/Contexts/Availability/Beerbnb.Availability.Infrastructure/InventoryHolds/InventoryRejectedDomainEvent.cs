using Beerbnb.Common.Domain;

namespace Beerbnb.Availability.Infrastructure.InventoryHolds;

internal sealed class InventoryRejectedDomainEvent(
    Guid id,
    DateTime occurredOnUtc,
    Guid reservationId,
    string reason) : DomainEvent(id, occurredOnUtc)
{
    public Guid ReservationId { get; } = reservationId;
    public string Reason { get; } = reason;
}
