using Beerbnb.BreweryOperations.Domain.Breweries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Beerbnb.BreweryOperations.Infrastructure.Breweries;

internal sealed class BreweryConfiguration : IEntityTypeConfiguration<Brewery>
{
    public void Configure(EntityTypeBuilder<Brewery> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .HasConversion(
                id => id.Value,
                value => new BreweryId(value));

        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.Description)
            .HasMaxLength(2000);

        builder.OwnsOne(b => b.TastingRoomHours, trh =>
        {
            trh.Property(t => t.OpenTime).HasColumnName("TastingRoomStart");
            trh.Property(t => t.CloseTime).HasColumnName("TastingRoomEnd");
        });

        builder.HasMany(b => b.BeerOfferings)
            .WithOne()
            .HasForeignKey(o => o.BreweryId);

        builder.Navigation(b => b.BeerOfferings)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(b => b.SiteId);
    }
}