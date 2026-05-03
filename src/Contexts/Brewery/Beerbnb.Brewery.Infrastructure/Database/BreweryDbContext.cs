using System.Data.Common;
using Beerbnb.Brewery.Application.Abstraction.Data;
using Beerbnb.Brewery.Domain.BrewCapacityHolds;
using Beerbnb.Brewery.Infrastructure.BrewCapacityHolds;
using Beerbnb.Common.Infrastructure.Inbox;
using Beerbnb.Common.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Beerbnb.Brewery.Infrastructure.Database;

public sealed class BreweryDbContext(DbContextOptions<BreweryDbContext> options) : DbContext(options), IUnitOfWork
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
    
    public async Task<DbTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (Database.CurrentTransaction is not null)
        {
            await Database.CurrentTransaction.DisposeAsync();
        }

        return (await Database.BeginTransactionAsync(cancellationToken)).GetDbTransaction();
    }
}
