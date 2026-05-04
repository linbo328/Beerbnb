using Beerbnb.PropertyManagement.Domain.BnbOwners;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Beerbnb.PropertyManagement.Infrastructure.BnbOwners;

internal sealed class BnbOwnerConfiguration : IEntityTypeConfiguration<BnbOwner>
{
    public void Configure(EntityTypeBuilder<BnbOwner> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Email).HasMaxLength(300).IsRequired();

        builder.Property(o => o.FirstName).HasMaxLength(200).IsRequired();

        builder.Property(o => o.LastName).HasMaxLength(200).IsRequired();

        builder.HasIndex(o => o.UserId).IsUnique();
    }
}
