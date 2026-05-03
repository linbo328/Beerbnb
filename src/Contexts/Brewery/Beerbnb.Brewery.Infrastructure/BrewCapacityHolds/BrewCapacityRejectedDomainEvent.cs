using Beerbnb.Common.Domain;

namespace Beerbnb.Brewery.Infrastructure.BrewCapacityHolds;

internal sealed class BrewCapacityRejectedDomainEvent(
    Guid id,
    DateTime occurredOnUtc,
    Guid reservationId,
    string reason) : DomainEvent(id, occurredOnUtc)
{
    public Guid ReservationId { get; } = reservationId;
    public string Reason { get; } = reason;
}
