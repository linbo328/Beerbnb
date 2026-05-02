using Beerbnb.Common.Domain;

namespace Beerbnb.Reservation.Domain.Reservations;

public static class ReservationErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Reservation.NotFound",
        "Reservation was not found.");

    public static readonly Error InvalidStayDates = Error.Failure(
        "Reservation.InvalidStayDates",
        "Check-out must be after check-in.");

    public static readonly Error InvalidGuestCount = Error.Failure(
        "Reservation.InvalidGuestCount",
        "Guest count must be greater than zero.");

    public static readonly Error InvalidAmount = Error.Failure(
        "Reservation.InvalidAmount",
        "Amount must be greater than zero.");

    public static readonly Error GuestAccessDenied = Error.Conflict(
        "Reservation.GuestAccessDenied",
        "Guest is not allowed to mutate this reservation.");
}
