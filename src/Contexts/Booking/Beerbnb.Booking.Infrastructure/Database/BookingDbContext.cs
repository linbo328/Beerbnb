using Beerbnb.Booking.Application.Abstractions.Data;
using Beerbnb.Booking.Infrastructure.Bookings;
using Beerbnb.Common.Infrastructure.Inbox;
using Beerbnb.Common.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using BookingEntity = Beerbnb.Booking.Domain.Bookings.Booking;

namespace Beerbnb.Booking.Infrastructure.Database;

public sealed class BookingDbContext(DbContextOptions<BookingDbContext> options) : DbContext(options), IUnitOfWork
{
    internal DbSet<BookingEntity> Bookings => Set<BookingEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Bookings);

        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new BookingConfiguration());
    }
}