using Beerbnb.Booking.Domain.Bookings;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain.ValueObjects;

namespace Beerbnb.Booking.Application.Bookings.CreateBooking;

public sealed record CreateBookingCommand(
    Guid CustomerId,
    Guid ListingId,
    Guid SiteId,
    int GuestCount,
    DateTimeRange StayPeriod,
    Money TotalPrice,
    Money? SecurityDeposit)
    : ICommand<BookingId>;