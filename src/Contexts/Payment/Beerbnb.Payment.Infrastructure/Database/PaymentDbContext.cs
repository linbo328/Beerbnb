using Beerbnb.Payment.Infrastructure.Payments;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Payment.Infrastructure.Database;

public sealed class PaymentDbContext(DbContextOptions<PaymentDbContext> options) : DbContext(options)
{
    internal DbSet<PaymentTransaction> PaymentTransactions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Payment);
        modelBuilder.ApplyConfiguration(new PaymentTransactionConfiguration());
    }
}
