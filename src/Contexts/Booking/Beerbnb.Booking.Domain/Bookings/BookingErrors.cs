using Beerbnb.Common.Domain;

namespace Beerbnb.Booking.Domain.Bookings;

public static class BookingErrors
{
    public static Error NotFound(Guid bookingId) =>
        Error.NotFound("Bookings.NotFound", $"The booking with the identifier {bookingId} was not found");
}