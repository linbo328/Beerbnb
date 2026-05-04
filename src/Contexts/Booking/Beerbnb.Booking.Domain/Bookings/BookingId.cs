using Beerbnb.Common.Domain;

namespace Beerbnb.Booking.Domain.Bookings;

public sealed record BookingId : TypedId
{
    public BookingId(Guid value) : base(value)
    {
    }
}