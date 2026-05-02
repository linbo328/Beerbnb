using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.Reservation.Integration;

public sealed class PaymentCapturedIntegrationEvent : IntegrationEvent
{
    public PaymentCapturedIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid reservationId,
        Guid paymentId,
        decimal capturedAmount)
        : base(id, occurredOnUtc)
    {
        ReservationId = reservationId;
        PaymentId = paymentId;
        CapturedAmount = capturedAmount;
    }

    public Guid ReservationId { get; init; }
    public Guid PaymentId { get; init; }
    public decimal CapturedAmount { get; init; }
}
