using Beerbnb.Common.Domain.ValueObjects;
using Beerbnb.PropertyManagement.Domain.Listings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Beerbnb.PropertyManagement.Infrastructure.Listings;

internal sealed class BnbListingConfiguration : IEntityTypeConfiguration<BnbListing>
{
    public void Configure(EntityTypeBuilder<BnbListing> builder)
    {
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Name).HasMaxLength(200).IsRequired();

        builder.Property(l => l.Description).HasMaxLength(2000);

        builder.Property(l => l.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(l => l.CancellationPolicy)
            .HasConversion<string>()
            .IsRequired();

        builder.OwnsOne(l => l.BasePricePerNight, price =>
        {
            price.Property(p => p.Amount).HasColumnName("base_price_amount");
            price.Property(p => p.Currency)
                .HasColumnName("base_price_currency")
                .HasConversion(
                    c => c.Code,
                    code => Currency.FromCode(code));
        });

        builder.OwnsOne(l => l.CleaningFee, fee =>
        {
            fee.Property(f => f.Amount).HasColumnName("cleaning_fee_amount");
            fee.Property(f => f.Currency)
                .HasColumnName("cleaning_fee_currency")
                .HasConversion(
                    c => c.Code,
                    code => Currency.FromCode(code));
        });

        builder.OwnsOne(l => l.CheckInTime, time =>
        {
            time.Property(t => t.Hour).HasColumnName("check_in_hour");
            time.Property(t => t.Minute).HasColumnName("check_in_minute");
        });

        builder.OwnsOne(l => l.CheckOutTime, time =>
        {
            time.Property(t => t.Hour).HasColumnName("check_out_hour");
            time.Property(t => t.Minute).HasColumnName("check_out_minute");
        });

        builder.Property(l => l.Amenities)
            .HasConversion(
                v => string.Join(",", v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList())
            .HasColumnName("amenities");

        builder.HasIndex(l => l.SiteId);
    }
}
