using Beerbnb.Reservation.Domain.Reservations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Beerbnb.Reservation.Infrastructure.Reservations;

internal sealed class ReservationConfiguration : IEntityTypeConfiguration<Domain.Reservations.Reservation>
{
    public void Configure(EntityTypeBuilder<Domain.Reservations.Reservation> builder)
    {
        builder.ToTable("reservations");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.ListingId).IsRequired();
        builder.Property(r => r.GuestId).IsRequired();
        builder.Property(r => r.CheckIn).IsRequired();
        builder.Property(r => r.CheckOut).IsRequired();
        builder.Property(r => r.GuestCount).IsRequired();
        builder.Property(r => r.Amount).HasPrecision(18, 2).IsRequired();
        builder.Property(r => r.InventoryHoldId);
        builder.Property(r => r.BrewHoldId);
        builder.Property(r => r.BrewSelectionRequired).IsRequired();
        builder.Property(r => r.RefundedAmount).HasPrecision(18, 2).IsRequired();
        builder.Property(r => r.RefundedOnUtc);
        builder.Property(r => r.CreatedOnUtc).IsRequired();
        builder.Property(r => r.UpdatedOnUtc).IsRequired();
        builder.Property(r => r.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();
    }
}
