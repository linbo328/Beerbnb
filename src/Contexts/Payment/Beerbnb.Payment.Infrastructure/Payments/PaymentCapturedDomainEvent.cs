using Beerbnb.Common.Domain;

namespace Beerbnb.Payment.Infrastructure.Payments;

internal sealed class PaymentCapturedDomainEvent(
    Guid id,
    DateTime occurredOnUtc,
    Guid reservationId,
    Guid paymentTransactionId,
    decimal capturedAmount) : DomainEvent(id, occurredOnUtc)
{
    public Guid ReservationId { get; } = reservationId;
    public Guid PaymentTransactionId { get; } = paymentTransactionId;
    public decimal CapturedAmount { get; } = capturedAmount;
}
