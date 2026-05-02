namespace Beerbnb.Payment.Infrastructure.Payments;

internal sealed class PaymentTransaction
{
    public Guid Id { get; set; }

    public Guid ReservationId { get; set; }

    public Guid ListingId { get; set; }

    public Guid GuestId { get; set; }

    public decimal Amount { get; set; }

    public PaymentStatus Status { get; set; }

    public string? FailureReason { get; set; }

    public DateTime CreatedOnUtc { get; set; }

    public DateTime UpdatedOnUtc { get; set; }
}
