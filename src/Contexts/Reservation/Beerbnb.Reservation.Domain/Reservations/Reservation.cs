using Beerbnb.Common.Domain;

namespace Beerbnb.Reservation.Domain.Reservations;

public sealed class Reservation : AggregateRoot<Guid>
{
    private Reservation()
    {
    }

    public Guid ListingId { get; private set; }

    public Guid GuestId { get; private set; }

    public DateOnly CheckIn { get; private set; }

    public DateOnly CheckOut { get; private set; }

    public int GuestCount { get; private set; }

    public decimal Amount { get; private set; }

    public ReservationStatus Status { get; private set; }

    public static Result<Reservation> Create(
        Guid listingId,
        Guid guestId,
        DateOnly checkIn,
        DateOnly checkOut,
        int guestCount,
        decimal amount)
    {
        if (checkOut <= checkIn)
        {
            return Result.Failure<Reservation>(ReservationErrors.InvalidStayDates);
        }

        if (guestCount <= 0)
        {
            return Result.Failure<Reservation>(ReservationErrors.InvalidGuestCount);
        }

        if (amount <= 0)
        {
            return Result.Failure<Reservation>(ReservationErrors.InvalidAmount);
        }

        var reservation = new Reservation
        {
            Id = Guid.NewGuid(),
            ListingId = listingId,
            GuestId = guestId,
            CheckIn = checkIn,
            CheckOut = checkOut,
            GuestCount = guestCount,
            Amount = amount,
            Status = ReservationStatus.Requested
        };

        reservation.Raise(new ReservationRequestedDomainEvent(
            reservation.Id,
            reservation.ListingId,
            reservation.GuestId,
            reservation.CheckIn,
            reservation.CheckOut,
            reservation.GuestCount,
            reservation.Amount));

        return reservation;
    }
}
