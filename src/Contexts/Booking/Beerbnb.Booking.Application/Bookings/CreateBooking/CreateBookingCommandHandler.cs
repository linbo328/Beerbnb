using Beerbnb.Booking.Application.Abstractions.Data;
using Beerbnb.Booking.Domain.Bookings;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using BookingAggregate = Beerbnb.Booking.Domain.Bookings.Booking;

namespace Beerbnb.Booking.Application.Bookings.CreateBooking;

internal sealed class CreateBookingCommandHandler(
    IBookingRepository bookingRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateBookingCommand, BookingId>
{
    public async Task<Result<BookingId>> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var booking = BookingAggregate.Create(
            request.CustomerId,
            request.ListingId,
            request.SiteId,
            request.GuestCount,
            request.StayPeriod,
            request.TotalPrice,
            request.SecurityDeposit);

        bookingRepository.Insert(booking);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return booking.Id;
    }
}