namespace Beerbnb.Booking.Domain.Bookings;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(BookingId id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Booking>> GetByListingAndPeriodAsync(
        Guid listingId, DateTime start, DateTime end, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Booking>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
    void Insert(Booking booking);
}