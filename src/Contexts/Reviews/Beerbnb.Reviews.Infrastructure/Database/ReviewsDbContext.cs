using Beerbnb.Common.Infrastructure.Inbox;
using Beerbnb.Common.Infrastructure.Outbox;
using Beerbnb.Reviews.Application.Abstractions.Data;
using Beerbnb.Reviews.Domain.Reviews;
using Beerbnb.Reviews.Infrastructure.Reviews;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Reviews.Infrastructure.Database;

internal sealed class ReviewsDbContext(DbContextOptions<ReviewsDbContext> options)
    : DbContext(options), IUnitOfWork
{
    internal DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Reviews);

        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration());
        modelBuilder.ApplyConfiguration(new ReviewConfiguration());
    }
}
