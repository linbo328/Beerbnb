using Beerbnb.Common.Domain;

namespace Beerbnb.Payment.Infrastructure.Payments;

internal sealed class RefundIssuedDomainEvent(
    Guid id,
    DateTime occurredOnUtc,
    Guid reservationId,
    Guid refundId,
    decimal amount,
    string reason) : DomainEvent(id, occurredOnUtc)
{
    public Guid ReservationId { get; } = reservationId;
    public Guid RefundId { get; } = refundId;
    public decimal Amount { get; } = amount;
    public string Reason { get; } = reason;
}
