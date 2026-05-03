using Beerbnb.Common.Domain;

namespace Beerbnb.Payment.Infrastructure.Payments;

internal sealed class PaymentFailedDomainEvent(
    Guid id,
    DateTime occurredOnUtc,
    Guid reservationId,
    string reason) : DomainEvent(id, occurredOnUtc)
{
    public Guid ReservationId { get; } = reservationId;
    public string Reason { get; } = reason;
}
