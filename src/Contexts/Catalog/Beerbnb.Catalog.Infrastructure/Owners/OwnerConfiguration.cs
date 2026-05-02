using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Beerbnb.Catalog.Infrastructure.Owners;

internal sealed class OwnerConfiguration : IEntityTypeConfiguration<Owner>
{
    public void Configure(EntityTypeBuilder<Owner> builder)
    {
        builder.ToTable("owners");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DisplayName).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(200).IsRequired();
        builder.Property(x => x.CreatedOnUtc).IsRequired();
        builder.Property(x => x.UpdatedOnUtc).IsRequired();

        builder.HasIndex(x => x.IdentityUserId).IsUnique();
        builder.HasIndex(x => x.Email).IsUnique();

        DateTime seedTime = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new Owner
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                IdentityUserId = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000001"),
                DisplayName = "Hearthline Host Team",
                Email = "hosts+hearthline@beerbnb.local",
                IsActive = true,
                CreatedOnUtc = seedTime,
                UpdatedOnUtc = seedTime
            },
            new Owner
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                IdentityUserId = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000001"),
                DisplayName = "Blue Ridge Barrelhouse Hosts",
                Email = "hosts+blueridge@beerbnb.local",
                IsActive = true,
                CreatedOnUtc = seedTime,
                UpdatedOnUtc = seedTime
            },
            new Owner
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                IdentityUserId = Guid.Parse("cccccccc-0000-0000-0000-000000000001"),
                DisplayName = "Cascade Maltworks Hosts",
                Email = "hosts+cascade@beerbnb.local",
                IsActive = true,
                CreatedOnUtc = seedTime,
                UpdatedOnUtc = seedTime
            });
    }
}
