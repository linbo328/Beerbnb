using Beerbnb.Booking.Application.Abstractions.Data;
using Beerbnb.Booking.Domain.Bookings;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using BookingAggregate = Beerbnb.Booking.Domain.Bookings.Booking;

namespace Beerbnb.Booking.Application.Bookings.CancelBooking;

internal sealed class CancelBookingCommandHandler(
    IBookingRepository bookingRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CancelBookingCommand>
{
    public async Task<Result> Handle(CancelBookingCommand request, CancellationToken cancellationToken)
    {
        var bookingId = new BookingId(request.BookingId);
        BookingAggregate? booking = await bookingRepository.GetByIdAsync(bookingId, cancellationToken);

        if (booking is null)
        {
            return Result.Failure(BookingErrors.NotFound(request.BookingId));
        }

        booking.Cancel();

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}