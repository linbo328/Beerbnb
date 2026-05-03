using Beerbnb.Availability.Infrastructure.InventoryHolds;
using Beerbnb.Common.Infrastructure.Inbox;
using Beerbnb.Common.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Availability.Infrastructure.Database;

public sealed class AvailabilityDbContext(DbContextOptions<AvailabilityDbContext> options) : DbContext(options)
{
    internal DbSet<InventoryHold> InventoryHolds { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Availability);
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new InventoryHoldConfiguration());
    }
}
