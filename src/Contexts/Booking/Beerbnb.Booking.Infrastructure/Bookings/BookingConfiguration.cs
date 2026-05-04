using Beerbnb.Booking.Domain.Bookings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BookingEntity = Beerbnb.Booking.Domain.Bookings.Booking;

namespace Beerbnb.Booking.Infrastructure.Bookings;

internal sealed class BookingConfiguration : IEntityTypeConfiguration<BookingEntity>
{
    public void Configure(EntityTypeBuilder<BookingEntity> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .HasConversion(
                id => id.Value,
                value => new BookingId(value));

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.HasIndex(b => b.CustomerId);
    }
}