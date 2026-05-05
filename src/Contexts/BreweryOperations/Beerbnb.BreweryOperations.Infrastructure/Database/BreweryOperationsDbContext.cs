using Beerbnb.BreweryOperations.Application.Abstractions.Data;
using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.BreweryOperations.Infrastructure.Beers;
using Beerbnb.BreweryOperations.Infrastructure.Breweries;
using Beerbnb.Common.Infrastructure.Inbox;
using Beerbnb.Common.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.BreweryOperations.Infrastructure.Database;

public sealed class BreweryOperationsDbContext(DbContextOptions<BreweryOperationsDbContext> options)
    : DbContext(options), IUnitOfWork
{
    internal DbSet<Beer> Beers => Set<Beer>();

    internal DbSet<Brewery> Breweries => Set<Brewery>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.BreweryOperations);

        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new BeerConfiguration());
        modelBuilder.ApplyConfiguration(new BreweryConfiguration());
        modelBuilder.ApplyConfiguration(new BeerOfferingConfiguration());
    }
}