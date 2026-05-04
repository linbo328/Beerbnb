using Beerbnb.Booking.Application.Abstractions.Data;
using Beerbnb.Booking.Domain.Bookings;
using Beerbnb.Booking.Infrastructure.Bookings;
using Microsoft.EntityFrameworkCore;
using BookingEntity = Beerbnb.Booking.Domain.Bookings.Booking;

namespace Beerbnb.Booking.Infrastructure.Database;

internal sealed class BookingDbContext(DbContextOptions<BookingDbContext> options) : DbContext(options), IUnitOfWork
{
    internal DbSet<BookingEntity> Bookings => Set<BookingEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Bookings);

        modelBuilder.ApplyConfiguration(new BookingConfiguration());
    }
}