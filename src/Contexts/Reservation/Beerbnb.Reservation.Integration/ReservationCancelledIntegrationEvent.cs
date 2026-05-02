using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.Reservation.Integration;

public sealed class ReservationCancelledIntegrationEvent : IntegrationEvent
{
    public ReservationCancelledIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid reservationId,
        Guid listingId,
        Guid guestId,
        string reason)
        : base(id, occurredOnUtc)
    {
        ReservationId = reservationId;
        ListingId = listingId;
        GuestId = guestId;
        Reason = reason;
    }

    public Guid ReservationId { get; init; }
    public Guid ListingId { get; init; }
    public Guid GuestId { get; init; }
    public string Reason { get; init; }
}
