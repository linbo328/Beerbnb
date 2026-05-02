using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Reservation.Application.Reservations.RequestReservation;

public sealed record RequestReservationCommand(
    Guid ListingId,
    Guid GuestId,
    DateOnly CheckIn,
    DateOnly CheckOut,
    int GuestCount,
    decimal Amount,
    bool BrewSelectionRequired) : ICommand<Guid>;
