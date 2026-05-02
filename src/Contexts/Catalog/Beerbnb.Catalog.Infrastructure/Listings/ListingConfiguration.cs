using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Beerbnb.Catalog.Infrastructure.Listings;

internal sealed class ListingConfiguration : IEntityTypeConfiguration<Listing>
{
    public void Configure(EntityTypeBuilder<Listing> builder)
    {
        builder.ToTable("listings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.City).HasMaxLength(80).IsRequired();
        builder.Property(x => x.Country).HasMaxLength(80).IsRequired();
        builder.Property(x => x.BreweryName).HasMaxLength(120).IsRequired();
        builder.Property(x => x.NightlyRate).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.CreatedOnUtc).IsRequired();
        builder.Property(x => x.UpdatedOnUtc).IsRequired();

        builder.HasIndex(x => new { x.City, x.IsActive });
        builder.HasOne<Owners.Owner>()
            .WithMany()
            .HasForeignKey(x => x.HostId)
            .OnDelete(DeleteBehavior.Restrict);

        DateTime seedTime = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new Listing
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                HostId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                Name = "Hops & Hearth Lodge",
                City = "Portland",
                Country = "USA",
                BreweryName = "Hearthline Brewing",
                MaxGuests = 4,
                NightlyRate = 185.00m,
                IsActive = true,
                CreatedOnUtc = seedTime,
                UpdatedOnUtc = seedTime
            },
            new Listing
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                HostId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                Name = "Barrelhouse Barn Stay",
                City = "Asheville",
                Country = "USA",
                BreweryName = "Blue Ridge Barrelhouse",
                MaxGuests = 6,
                NightlyRate = 240.00m,
                IsActive = true,
                CreatedOnUtc = seedTime,
                UpdatedOnUtc = seedTime
            },
            new Listing
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                HostId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                Name = "Malt Meadow Retreat",
                City = "Bend",
                Country = "USA",
                BreweryName = "Cascade Maltworks",
                MaxGuests = 2,
                NightlyRate = 155.00m,
                IsActive = true,
                CreatedOnUtc = seedTime,
                UpdatedOnUtc = seedTime
            });
    }
}
