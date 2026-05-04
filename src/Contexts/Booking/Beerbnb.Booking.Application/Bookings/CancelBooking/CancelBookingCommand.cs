using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Booking.Application.Bookings.CancelBooking;

public sealed record CancelBookingCommand(Guid BookingId) : ICommand;