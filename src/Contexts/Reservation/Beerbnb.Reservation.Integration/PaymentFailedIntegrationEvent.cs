using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.Reservation.Integration;

public sealed class PaymentFailedIntegrationEvent : IntegrationEvent
{
    public PaymentFailedIntegrationEvent(Guid id, DateTime occurredOnUtc, Guid reservationId, string reason)
        : base(id, occurredOnUtc)
    {
        ReservationId = reservationId;
        Reason = reason;
    }

    public Guid ReservationId { get; init; }
    public string Reason { get; init; }
}
