using Beerbnb.Brewery.Domain.BrewCapacityHolds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Beerbnb.Brewery.Infrastructure.BrewCapacityHolds;

internal sealed class BrewCapacityHoldConfiguration : IEntityTypeConfiguration<BrewCapacityHold>
{
    public void Configure(EntityTypeBuilder<BrewCapacityHold> builder)
    {
        builder.ToTable("brew_capacity_holds");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.ReservationId).IsUnique();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(x => x.RejectReason).HasMaxLength(128);
        builder.Property(x => x.CreatedOnUtc).IsRequired();
        builder.Property(x => x.UpdatedOnUtc).IsRequired();
    }
}
