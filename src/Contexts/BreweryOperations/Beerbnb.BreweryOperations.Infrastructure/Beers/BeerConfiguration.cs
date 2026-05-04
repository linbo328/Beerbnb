using Beerbnb.BreweryOperations.Domain.Beers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Beerbnb.BreweryOperations.Infrastructure.Beers;

internal sealed class BeerConfiguration : IEntityTypeConfiguration<Beer>
{
    public void Configure(EntityTypeBuilder<Beer> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .HasConversion(
                id => id.Value,
                value => new BeerId(value));

        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.Style)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(b => b.Origin)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(b => b.Brewery)
            .HasMaxLength(200);

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .IsRequired();
    }
}