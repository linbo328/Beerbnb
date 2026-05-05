using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Booking.Application.Bookings.CompleteBooking;

public sealed record CompleteBookingCommand(Guid BookingId) : ICommand;