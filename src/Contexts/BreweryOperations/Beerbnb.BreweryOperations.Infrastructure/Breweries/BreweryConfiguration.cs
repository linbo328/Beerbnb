using Beerbnb.BreweryOperations.Domain.Breweries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Beerbnb.BreweryOperations.Infrastructure.Breweries;

internal sealed class BreweryConfiguration : IEntityTypeConfiguration<Brewery>
{
    public void Configure(EntityTypeBuilder<Brewery> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.Description)
            .HasMaxLength(2000);

        builder.OwnsOne(b => b.TastingRoomHours, trh =>
        {
            trh.OwnsOne(t => t.OpenTime, time =>
            {
                time.Property(t => t.Hour).HasColumnName("tasting_room_open_hour");
                time.Property(t => t.Minute).HasColumnName("tasting_room_open_minute");
            });

            trh.OwnsOne(t => t.CloseTime, time =>
            {
                time.Property(t => t.Hour).HasColumnName("tasting_room_close_hour");
                time.Property(t => t.Minute).HasColumnName("tasting_room_close_minute");
            });
        });

        builder.HasMany(b => b.BeerOfferings)
            .WithOne()
            .HasForeignKey(o => o.BreweryId);

        builder.Navigation(b => b.BeerOfferings)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(b => b.SiteId);
    }
}