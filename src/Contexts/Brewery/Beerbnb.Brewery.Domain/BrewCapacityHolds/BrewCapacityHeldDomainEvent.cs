using Beerbnb.Common.Domain;

namespace Beerbnb.Brewery.Domain.BrewCapacityHolds;

public sealed class BrewCapacityHeldDomainEvent(
    Guid id,
    DateTime occurredOnUtc,
    Guid reservationId,
    Guid holdId) : DomainEvent(id, occurredOnUtc)
{
    public Guid ReservationId { get; } = reservationId;
    public Guid HoldId { get; } = holdId;
}
