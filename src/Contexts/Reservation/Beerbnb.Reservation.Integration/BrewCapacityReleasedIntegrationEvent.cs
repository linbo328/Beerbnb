using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.Reservation.Integration;

public sealed class BrewCapacityReleasedIntegrationEvent : IntegrationEvent
{
    public BrewCapacityReleasedIntegrationEvent(Guid id, DateTime occurredOnUtc, Guid reservationId, Guid brewHoldId)
        : base(id, occurredOnUtc)
    {
        ReservationId = reservationId;
        BrewHoldId = brewHoldId;
    }

    public Guid ReservationId { get; init; }
    public Guid BrewHoldId { get; init; }
}
