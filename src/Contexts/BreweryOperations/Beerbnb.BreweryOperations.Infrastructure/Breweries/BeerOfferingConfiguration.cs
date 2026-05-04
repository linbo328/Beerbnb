using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.Common.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Beerbnb.BreweryOperations.Infrastructure.Breweries;

internal sealed class BeerOfferingConfiguration : IEntityTypeConfiguration<BeerOffering>
{
    public void Configure(EntityTypeBuilder<BeerOffering> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.BreweryId)
            .HasConversion(
                id => id.Value,
                value => new BreweryId(value));

        builder.Property(o => o.BeerId)
            .HasConversion(
                id => id.Value,
                value => new BeerId(value));

        builder.Property(o => o.PourSize)
            .HasConversion<string>()
            .IsRequired();

        builder.OwnsOne(o => o.PourPrice, pp =>
        {
            pp.Property(p => p.Amount).HasColumnName("PourPrice_Amount");
            pp.Property(p => p.Currency)
                .HasColumnName("PourPrice_Currency")
                .HasConversion(
                    c => c.Code,
                    code => Currency.FromCode(code));
        });

        builder.HasOne<Beer>()
            .WithMany()
            .HasForeignKey(o => o.BeerId);
    }
}
