using Beerbnb.Reviews.Domain.Reviews;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Beerbnb.Reviews.Infrastructure.Reviews;

internal sealed class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.SubjectType)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(r => r.Comment).HasMaxLength(2000);

        builder.OwnsOne(r => r.OverallRating, rating =>
        {
            rating.Property(r => r.Value).HasColumnName("overall_rating");
        });

        builder.OwnsOne(r => r.CleanlinessRating, rating =>
        {
            rating.Property(r => r.Value).HasColumnName("cleanliness_rating");
        });

        builder.OwnsOne(r => r.AccuracyRating, rating =>
        {
            rating.Property(r => r.Value).HasColumnName("accuracy_rating");
        });

        builder.OwnsOne(r => r.CommunicationRating, rating =>
        {
            rating.Property(r => r.Value).HasColumnName("communication_rating");
        });

        builder.OwnsOne(r => r.LocationRating, rating =>
        {
            rating.Property(r => r.Value).HasColumnName("location_rating");
        });

        builder.OwnsOne(r => r.CheckInRating, rating =>
        {
            rating.Property(r => r.Value).HasColumnName("check_in_rating");
        });

        builder.OwnsOne(r => r.ValueRating, rating =>
        {
            rating.Property(r => r.Value).HasColumnName("value_rating");
        });

        builder.OwnsOne(r => r.BeerQualityRating, rating =>
        {
            rating.Property(r => r.Value).HasColumnName("beer_quality_rating");
        });

        builder.OwnsOne(r => r.BeerVarietyRating, rating =>
        {
            rating.Property(r => r.Value).HasColumnName("beer_variety_rating");
        });

        builder.OwnsOne(r => r.BreweryAtmosphereRating, rating =>
        {
            rating.Property(r => r.Value).HasColumnName("brewery_atmosphere_rating");
        });

        builder.HasIndex(r => r.AuthorId);
        builder.HasIndex(r => r.SubjectId);
        builder.HasIndex(r => r.BookingId);
    }
}
