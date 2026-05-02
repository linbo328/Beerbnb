using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.Reservation.Integration;

public sealed class InventoryCommittedIntegrationEvent : IntegrationEvent
{
    public InventoryCommittedIntegrationEvent(Guid id, DateTime occurredOnUtc, Guid reservationId, Guid holdId)
        : base(id, occurredOnUtc)
    {
        ReservationId = reservationId;
        HoldId = holdId;
    }

    public Guid ReservationId { get; init; }
    public Guid HoldId { get; init; }
}
