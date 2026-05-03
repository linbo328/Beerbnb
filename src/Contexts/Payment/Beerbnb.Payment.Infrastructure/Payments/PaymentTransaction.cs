using Beerbnb.Common.Domain;

namespace Beerbnb.Payment.Infrastructure.Payments;

internal sealed class PaymentTransaction : AggregateRoot<Guid>
{
    public Guid ReservationId { get; set; }

    public Guid ListingId { get; set; }

    public Guid GuestId { get; set; }

    public decimal Amount { get; set; }

    public PaymentStatus Status { get; set; }

    public string? FailureReason { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime UpdatedOnUtc { get; set; }

    public static PaymentTransaction CreateFailed(
        Guid reservationId,
        Guid listingId,
        Guid guestId,
        decimal amount,
        string reason)
    {
        var transaction = new PaymentTransaction
        {
            Id = Guid.NewGuid(),
            ReservationId = reservationId,
            ListingId = listingId,
            GuestId = guestId,
            Amount = amount,
            Status = PaymentStatus.Failed,
            FailureReason = reason,
            CreatedOnUtc = DateTime.UtcNow,
            UpdatedOnUtc = DateTime.UtcNow
        };

        transaction.Raise(new PaymentFailedDomainEvent(
            Guid.NewGuid(),
            DateTime.UtcNow,
            transaction.ReservationId,
            reason));

        return transaction;
    }

    public static PaymentTransaction CreateCaptured(
        Guid reservationId,
        Guid listingId,
        Guid guestId,
        decimal amount)
    {
        var transaction = new PaymentTransaction
        {
            Id = Guid.NewGuid(),
            ReservationId = reservationId,
            ListingId = listingId,
            GuestId = guestId,
            Amount = amount,
            Status = PaymentStatus.Captured,
            CreatedOnUtc = DateTime.UtcNow,
            UpdatedOnUtc = DateTime.UtcNow
        };

        transaction.Raise(new PaymentCapturedDomainEvent(
            Guid.NewGuid(),
            DateTime.UtcNow,
            transaction.ReservationId,
            transaction.Id,
            amount));

        return transaction;
    }

    public void Refund(string reason)
    {
        if (Status != PaymentStatus.Captured)
        {
            return;
        }

        Status = PaymentStatus.Refunded;
        UpdatedOnUtc = DateTime.UtcNow;

        Raise(new RefundIssuedDomainEvent(
            Guid.NewGuid(),
            DateTime.UtcNow,
            ReservationId,
            Guid.NewGuid(),
            Amount,
            reason));
    }
}
