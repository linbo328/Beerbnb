using Beerbnb.Booking.Domain.Bookings;
using Beerbnb.Booking.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using BookingEntity = Beerbnb.Booking.Domain.Bookings.Booking;

namespace Beerbnb.Booking.Infrastructure.Bookings;

internal sealed class BookingRepository(BookingDbContext context) : IBookingRepository
{
    public async Task<BookingEntity?> GetByIdAsync(BookingId id, CancellationToken cancellationToken = default)
    {
        return await context.Bookings.SingleOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<BookingEntity>> GetByListingAndPeriodAsync(
        Guid listingId, DateTime start, DateTime end, CancellationToken cancellationToken = default)
    {
        return await context.Bookings
            .Where(b => b.ListingId == listingId
                        && b.StayPeriod.Start < end
                        && b.StayPeriod.End > start)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<BookingEntity>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await context.Bookings
            .Where(b => b.CustomerId == customerId)
            .ToListAsync(cancellationToken);
    }

    public void Insert(BookingEntity booking)
    {
        context.Bookings.Add(booking);
    }
}
