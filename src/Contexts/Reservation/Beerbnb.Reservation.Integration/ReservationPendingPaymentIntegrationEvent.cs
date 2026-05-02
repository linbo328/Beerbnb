using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.Reservation.Integration;

public sealed class ReservationPendingPaymentIntegrationEvent : IntegrationEvent
{
    public ReservationPendingPaymentIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid reservationId,
        Guid listingId,
        Guid guestId,
        decimal amount)
        : base(id, occurredOnUtc)
    {
        ReservationId = reservationId;
        ListingId = listingId;
        GuestId = guestId;
        Amount = amount;
    }

    public Guid ReservationId { get; init; }
    public Guid ListingId { get; init; }
    public Guid GuestId { get; init; }
    public decimal Amount { get; init; }
}
