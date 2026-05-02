using Beerbnb.Availability.Infrastructure.InventoryHolds;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Availability.Infrastructure.Database;

public sealed class AvailabilityDbContext(DbContextOptions<AvailabilityDbContext> options) : DbContext(options)
{
    internal DbSet<InventoryHold> InventoryHolds { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Availability);
        modelBuilder.ApplyConfiguration(new InventoryHoldConfiguration());
    }
}
