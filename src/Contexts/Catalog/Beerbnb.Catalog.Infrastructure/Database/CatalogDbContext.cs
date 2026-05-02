using Beerbnb.Catalog.Infrastructure.Listings;
using Beerbnb.Catalog.Infrastructure.Owners;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Catalog.Infrastructure.Database;

public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    internal DbSet<Listing> Listings { get; set; }
    internal DbSet<Owner> Owners { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Catalog);
        modelBuilder.ApplyConfiguration(new OwnerConfiguration());
        modelBuilder.ApplyConfiguration(new ListingConfiguration());
    }
}
