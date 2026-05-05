using Beerbnb.Booking.Application.Abstractions.Data;
using Beerbnb.Booking.Domain.Bookings;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using BookingAggregate = Beerbnb.Booking.Domain.Bookings.Booking;

namespace Beerbnb.Booking.Application.Bookings.CompleteBooking;

internal sealed class CompleteBookingCommandHandler(
    IBookingRepository bookingRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CompleteBookingCommand>
{
    public async Task<Result> Handle(CompleteBookingCommand request, CancellationToken cancellationToken)
    {
        BookingAggregate? booking = await bookingRepository.GetByIdAsync(request.BookingId, cancellationToken);

        if (booking is null)
        {
            return Result.Failure(BookingErrors.NotFound(request.BookingId));
        }

        booking.MarkCompleted();

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}