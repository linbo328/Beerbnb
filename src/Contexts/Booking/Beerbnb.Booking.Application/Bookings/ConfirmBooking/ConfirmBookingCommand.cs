using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Booking.Application.Bookings.ConfirmBooking;

public sealed record ConfirmBookingCommand(Guid BookingId) : ICommand;