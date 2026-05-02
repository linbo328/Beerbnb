using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.Reservation.Integration;

public sealed class ReservationRequestedIntegrationEvent : IntegrationEvent
{
    public ReservationRequestedIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid reservationId,
        Guid listingId,
        Guid guestId,
        DateOnly checkIn,
        DateOnly checkOut,
        int guestCount,
        decimal amount,
        bool brewSelectionRequired)
        : base(id, occurredOnUtc)
    {
        ReservationId = reservationId;
        ListingId = listingId;
        GuestId = guestId;
        CheckIn = checkIn;
        CheckOut = checkOut;
        GuestCount = guestCount;
        Amount = amount;
        BrewSelectionRequired = brewSelectionRequired;
    }

    public Guid ReservationId { get; init; }
    public Guid ListingId { get; init; }
    public Guid GuestId { get; init; }
    public DateOnly CheckIn { get; init; }
    public DateOnly CheckOut { get; init; }
    public int GuestCount { get; init; }
    public decimal Amount { get; init; }
    public bool BrewSelectionRequired { get; init; }
}
