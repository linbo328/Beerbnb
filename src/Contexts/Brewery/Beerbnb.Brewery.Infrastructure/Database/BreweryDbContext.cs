using Beerbnb.Brewery.Infrastructure.BrewCapacityHolds;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Brewery.Infrastructure.Database;

public sealed class BreweryDbContext(DbContextOptions<BreweryDbContext> options) : DbContext(options)
{
    internal DbSet<BrewCapacityHold> BrewCapacityHolds { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Brewery);
        modelBuilder.ApplyConfiguration(new BrewCapacityHoldConfiguration());
    }
}
