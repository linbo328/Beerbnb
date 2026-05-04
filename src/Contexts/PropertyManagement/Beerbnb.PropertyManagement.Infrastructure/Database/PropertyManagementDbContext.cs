using Beerbnb.Common.Infrastructure.Inbox;
using Beerbnb.Common.Infrastructure.Outbox;
using Beerbnb.PropertyManagement.Application.Abstractions.Data;
using Beerbnb.PropertyManagement.Domain.BnbOwners;
using Beerbnb.PropertyManagement.Domain.Listings;
using Beerbnb.PropertyManagement.Domain.Sites;
using Beerbnb.PropertyManagement.Infrastructure.BnbOwners;
using Beerbnb.PropertyManagement.Infrastructure.Listings;
using Beerbnb.PropertyManagement.Infrastructure.Sites;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.PropertyManagement.Infrastructure.Database;

internal sealed class PropertyManagementDbContext(DbContextOptions<PropertyManagementDbContext> options)
    : DbContext(options), IUnitOfWork
{
    internal DbSet<BnbListing> Listings => Set<BnbListing>();
    internal DbSet<Site> Sites => Set<Site>();
    internal DbSet<BnbOwner> BnbOwners => Set<BnbOwner>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.PropertyManagement);

        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new BnbListingConfiguration());
        modelBuilder.ApplyConfiguration(new SiteConfiguration());
        modelBuilder.ApplyConfiguration(new BnbOwnerConfiguration());
    }
}
