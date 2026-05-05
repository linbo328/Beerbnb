using Beerbnb.Booking.Domain.Bookings;
using Beerbnb.Common.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BookingEntity = Beerbnb.Booking.Domain.Bookings.Booking;

namespace Beerbnb.Booking.Infrastructure.Bookings;

internal sealed class BookingConfiguration : IEntityTypeConfiguration<BookingEntity>
{
    public void Configure(EntityTypeBuilder<BookingEntity> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.OwnsOne(b => b.StayPeriod, sp =>
        {
            sp.Property(s => s.Start).HasColumnName("stay_period_start");
            sp.Property(s => s.End).HasColumnName("stay_period_end");
        });

        builder.OwnsOne(b => b.TotalPrice, price =>
        {
            price.Property(p => p.Amount).HasColumnName("total_price_amount").HasPrecision(18, 2);
            price.Property(p => p.Currency)
                .HasColumnName("total_price_currency")
                .HasConversion(
                    c => c.Code,
                    code => Currency.FromCode(code));
        });

        builder.OwnsOne(b => b.SecurityDeposit, deposit =>
        {
            deposit.Property(d => d.Amount).HasColumnName("security_deposit_amount").HasPrecision(18, 2);
            deposit.Property(d => d.Currency)
                .HasColumnName("security_deposit_currency")
                .HasConversion(
                    c => c.Code,
                    code => Currency.FromCode(code));
        });

        builder.HasIndex(b => b.CustomerId);
        builder.HasIndex(b => b.ListingId);
        builder.HasIndex(b => b.SiteId);
    }
}
