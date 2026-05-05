using Beerbnb.Common.Domain.ValueObjects;
using Beerbnb.PropertyManagement.Domain.Sites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Beerbnb.PropertyManagement.Infrastructure.Sites;

internal sealed class SiteConfiguration : IEntityTypeConfiguration<Site>
{
    public void Configure(EntityTypeBuilder<Site> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name).HasMaxLength(200).IsRequired();

        builder.Property(s => s.Description).HasMaxLength(2000);

        builder.Property(s => s.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.OwnsOne(s => s.Address, address =>
        {
            address.Property(a => a.Street).HasMaxLength(200);
            address.Property(a => a.Suburb).HasMaxLength(100);
            address.Property(a => a.City).HasMaxLength(100);
            address.Property(a => a.State).HasMaxLength(100);
            address.Property(a => a.PostCode).HasMaxLength(20);
            address.Property(a => a.Country).HasMaxLength(100);
        });

        builder.OwnsOne(s => s.ContactDetails, contact =>
        {
            contact.OwnsOne(c => c.PhoneNumber, phone =>
            {
                phone.Property(p => p.Value).HasColumnName("phone_number").HasMaxLength(20);
            });

            contact.OwnsOne(c => c.Email, email =>
            {
                email.Property(e => e.Value).HasColumnName("email").HasMaxLength(300);
            });
        });

        builder.Property(s => s.Images)
            .HasConversion(
                v => string.Join(",", v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList())
            .HasColumnName("images")
            .Metadata.SetValueComparer(new ValueComparer<IReadOnlyCollection<string>>(
                (c1, c2) => c1 != null && c2 != null && c1.SequenceEqual(c2),
                c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                c => c.ToList()));

        builder.Property(s => s.Amenities)
            .HasConversion(
                v => string.Join(",", v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList())
            .HasColumnName("amenities")
            .Metadata.SetValueComparer(new ValueComparer<IReadOnlyCollection<string>>(
                (c1, c2) => c1 != null && c2 != null && c1.SequenceEqual(c2),
                c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                c => c.ToList()));

        builder.HasIndex(s => s.BnbOwnerId);
    }
}
