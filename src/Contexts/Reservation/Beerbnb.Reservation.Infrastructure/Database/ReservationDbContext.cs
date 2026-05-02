using Beerbnb.Common.Infrastructure.Inbox;
using Beerbnb.Common.Infrastructure.Outbox;
using Beerbnb.Reservation.Application.Abstractions.Data;
using Beerbnb.Reservation.Domain.Reservations;
using Beerbnb.Reservation.Infrastructure.Guests;
using Beerbnb.Reservation.Infrastructure.Reservations;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Reservation.Infrastructure.Database;

public sealed class ReservationDbContext(DbContextOptions<ReservationDbContext> options)
    : DbContext(options), IUnitOfWork
{
    internal DbSet<Domain.Reservations.Reservation> Reservations { get; set; }
    internal DbSet<Guest> Guests { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Reservations);

        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new ReservationConfiguration());
        modelBuilder.ApplyConfiguration(new GuestConfiguration());
    }
}
