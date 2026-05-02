namespace Beerbnb.Reservation.Domain.Reservations;

public enum ReservationStatus
{
    Requested = 1,
    Holding = 2,
    PendingPayment = 3,
    Confirmed = 4,
    Cancelled = 5,
    Expired = 6,
    Completed = 7
}
