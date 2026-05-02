using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.Reservation.Integration;

public sealed class ReservationConfirmedIntegrationEvent : IntegrationEvent
{
    public ReservationConfirmedIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid reservationId,
        Guid listingId,
        Guid guestId,
        Guid paymentId,
        decimal capturedAmount)
        : base(id, occurredOnUtc)
    {
        ReservationId = reservationId;
        ListingId = listingId;
        GuestId = guestId;
        PaymentId = paymentId;
        CapturedAmount = capturedAmount;
    }

    public Guid ReservationId { get; init; }
    public Guid ListingId { get; init; }
    public Guid GuestId { get; init; }
    public Guid PaymentId { get; init; }
    public decimal CapturedAmount { get; init; }
}
