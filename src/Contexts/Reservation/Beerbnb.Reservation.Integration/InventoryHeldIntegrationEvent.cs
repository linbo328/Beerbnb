using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.Reservation.Integration;

public sealed class InventoryHeldIntegrationEvent : IntegrationEvent
{
    public InventoryHeldIntegrationEvent(Guid id, DateTime occurredOnUtc, Guid reservationId, Guid holdId)
        : base(id, occurredOnUtc)
    {
        ReservationId = reservationId;
        HoldId = holdId;
    }

    public Guid ReservationId { get; init; }
    public Guid HoldId { get; init; }
}
