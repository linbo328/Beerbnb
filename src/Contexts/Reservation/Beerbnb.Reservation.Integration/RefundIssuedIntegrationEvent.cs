using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.Reservation.Integration;

public sealed class RefundIssuedIntegrationEvent : IntegrationEvent
{
    public RefundIssuedIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid reservationId,
        Guid refundId,
        decimal amount,
        string reason)
        : base(id, occurredOnUtc)
    {
        ReservationId = reservationId;
        RefundId = refundId;
        Amount = amount;
        Reason = reason;
    }

    public Guid ReservationId { get; init; }
    public Guid RefundId { get; init; }
    public decimal Amount { get; init; }
    public string Reason { get; init; }
}
