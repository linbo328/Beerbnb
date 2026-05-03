using Beerbnb.Brewery.Infrastructure.BrewCapacityHolds;
using Beerbnb.Common.Infrastructure.Inbox;
using Beerbnb.Common.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Brewery.Infrastructure.Database;

public sealed class BreweryDbContext(DbContextOptions<BreweryDbContext> options) : DbContext(options)
{
    internal DbSet<BrewCapacityHold> BrewCapacityHolds { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Brewery);
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new BrewCapacityHoldConfiguration());
    }
}
